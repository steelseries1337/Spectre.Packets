using System.Buffers;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Spectre.Packets.Internal;

namespace Spectre.Packets;

/// <summary>Maps packet ids to types and turns packets into frames and back. Safe to call from any thread.</summary>
public static class PacketRegistry
{
    private static readonly string? ProxyNamespace = typeof(Proxy.ProxyControlPacket).Namespace;

    private static readonly object ScanLock = new();
    private static readonly HashSet<Assembly> ScannedAssemblies = [];

    // Readers take no lock, so a published table is never changed: every scan publishes a new one.
    private static volatile Registration?[] Registrations = new Registration?[256];
    private static volatile bool IsInitialized;

    public static IReadOnlyCollection<byte> RegisteredIds
    {
        get
        {
            Registration?[] registrations = GetRegistrations();
            return [.. Enumerable.Range(0, 256).Where(id => registrations[id] is not null).Select(id => (byte)id)];
        }
    }

    /// <summary>
    /// Registers the packets of this library and of the given assemblies.
    /// The library is registered on first use anyway, so only your own packets need this call.
    /// </summary>
    public static void Initialize(params Assembly[] assemblies)
        => Scan(typeFilter: null, [typeof(IPacket).Assembly, .. assemblies ?? []]);

    /// <summary>
    /// Registers what the filter accepts in the given assemblies and removes what it rejects.
    /// Call it at startup: packets handed out earlier stay as they are.
    /// </summary>
    public static void InitializeFiltered(Func<Type, bool> typeFilter, params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(typeFilter);
        Scan(typeFilter, assemblies is null or { Length: 0 } ? [typeof(IPacket).Assembly] : assemblies);
    }

    /// <summary>Filter for a server: keeps what clients send on ids 67 and 250 from being read as proxy commands.</summary>
    public static bool ExcludeProxyPackets(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return type.Namespace != ProxyNamespace;
    }

    public static bool IsRegistered(byte id) => GetRegistrations()[id] is not null;

    /// <summary>True when packets with this id are reused, see <see cref="IPacket.Reset"/>.</summary>
    public static bool IsPooled(byte id) => GetRegistrations()[id]?.Pool is not null;

    public static bool TryGetDirection(byte id, out PacketDirection direction)
    {
        Registration? registration = GetRegistrations()[id];
        direction = registration?.Direction ?? default;
        return registration is not null;
    }

    /// <summary>Returns null when no type is registered for the id.</summary>
    public static IPacket? Create(byte id)
    {
        Registration? registration = GetRegistrations()[id];
        return registration?.Pool?.Rent() ?? registration?.Factory();
    }

    /// <summary>Gives a packet back for reuse. Call it once and do not touch the packet afterwards.</summary>
    public static void Return(IPacket? packet)
    {
        if (packet is null)
            return;

        Registration? registration = GetRegistrations()[packet.Id];
        if (registration?.Type == packet.GetType())
            registration.Pool?.Return(packet);
    }

    /// <summary>Returns null when no type is registered for the id.</summary>
    public static IPacket? Read(byte id, BinaryReader br)
    {
        ArgumentNullException.ThrowIfNull(br);

        IPacket? packet = Create(id);
        packet?.Deserialize(br);
        return packet;
    }

    /// <summary>
    /// Returns false for an unknown id and for a payload that does not parse, and never throws.
    /// Bytes left over after the packet are ignored.
    /// </summary>
    public static bool TryRead(byte id, ReadOnlySpan<byte> payload, out IPacket? packet)
    {
        packet = Create(id);
        if (packet is null)
            return false;

        try
        {
            Deserialize(packet, payload, strict: false);
            return true;
        }
        catch
        {
            Return(packet);
            packet = null;
            return false;
        }
    }

    /// <summary>Throws for an unknown id and when bytes are left over after the packet.</summary>
    public static IPacket ParseStrict(byte id, ReadOnlySpan<byte> payload)
    {
        IPacket packet = Create(id) ?? throw new InvalidDataException($"Unknown packet id {id}.");
        Deserialize(packet, payload, strict: true);
        return packet;
    }

    /// <summary>Returns the whole frame: length, id and payload.</summary>
    public static byte[] Write(IPacket packet)
    {
        ArgumentNullException.ThrowIfNull(packet);

        using var buffer = new PooledByteBufferWriter();
        WriteFrame(packet, buffer);
        return buffer.WrittenSpan.ToArray();
    }

    public static void Write(IPacket packet, IBufferWriter<byte> writer)
    {
        ArgumentNullException.ThrowIfNull(packet);
        ArgumentNullException.ThrowIfNull(writer);

        using var buffer = new PooledByteBufferWriter();
        WriteFrame(packet, buffer);
        writer.Write(buffer.WrittenSpan);
    }

    /// <summary>
    /// Writes the frame into an array from <see cref="ArrayPool{T}.Shared"/>, which the caller has to return.
    /// The array is usually longer than the frame.
    /// </summary>
    public static byte[] WriteToRentedBuffer(IPacket packet, out int length)
    {
        ArgumentNullException.ThrowIfNull(packet);

        using var buffer = new PooledByteBufferWriter();
        WriteFrame(packet, buffer);

        length = buffer.WrittenCount;
        byte[] frame = ArrayPool<byte>.Shared.Rent(length);
        buffer.WrittenSpan.CopyTo(frame);
        return frame;
    }

    internal static void WriteFrame(IPacket packet, PooledByteBufferWriter buffer)
    {
        var writer = new PacketWriter(buffer);
        writer.WriteUInt16(0);
        writer.WriteByte(packet.Id);

        if (packet is ISpanPacket spanPacket)
        {
            spanPacket.Serialize(ref writer);
        }
        else
        {
            using var binaryWriter = new BinaryWriter(new BufferWriterStream(buffer));
            packet.Serialize(binaryWriter);
        }

        int length = buffer.WrittenCount;
        if (length > ushort.MaxValue)
            throw new InvalidOperationException($"Packet {packet.GetType().Name} is too large: {length} bytes.");

        buffer.SetUInt16LittleEndian(0, (ushort)length);
    }

    internal static void Deserialize(IPacket packet, ReadOnlySpan<byte> payload, bool strict)
    {
        int consumed;
        if (packet is ISpanPacket spanPacket)
        {
            var reader = new PacketReader(payload);
            spanPacket.Deserialize(ref reader);
            consumed = reader.ConsumedCount;
        }
        else
        {
            using var stream = new MemoryStream(payload.ToArray(), writable: false);
            using var reader = new BinaryReader(stream, Encoding.UTF8);
            packet.Deserialize(reader);
            consumed = (int)stream.Position;
        }

        if (strict && consumed != payload.Length)
        {
            throw new InvalidDataException(
                $"Packet {packet.Id} was not fully consumed during deserialization. " +
                $"Read {consumed} of {payload.Length} bytes.");
        }
    }

    private static Registration?[] GetRegistrations()
    {
        if (!IsInitialized)
            Initialize();

        return Registrations;
    }

    private static void Scan(Func<Type, bool>? typeFilter, Assembly[] assemblies)
    {
        lock (ScanLock)
        {
            var registrations = (Registration?[])Registrations.Clone();
            foreach (Assembly assembly in assemblies.Distinct())
            {
                if (typeFilter is null && ScannedAssemblies.Contains(assembly))
                    continue;

                foreach (Type type in GetPacketTypes(assembly))
                    Register(registrations, type, typeFilter);
            }

            // Marked only now: a scan that threw half way must run again in full.
            ScannedAssemblies.UnionWith(assemblies);
            Registrations = registrations;
            IsInitialized = true;
        }
    }

    private static void Register(Registration?[] registrations, Type type, Func<Type, bool>? typeFilter)
    {
        Func<IPacket> factory = CreateFactory(type);
        PacketAttribute? attribute = type.GetCustomAttribute<PacketAttribute>();
        byte id = attribute?.Id ?? factory().Id;
        Registration? existing = registrations[id];

        if (typeFilter is not null && !typeFilter(type))
        {
            if (existing?.Type == type)
                registrations[id] = null;

            return;
        }

        if (existing is not null && existing.Type != type)
        {
            throw new InvalidOperationException(
                $"Duplicate packet ID {id} detected. " +
                $"Existing: {existing.Type.FullName}, New: {type.FullName}");
        }

        registrations[id] = new Registration(
            type,
            factory,
            attribute?.Direction ?? PacketDirection.Both,
            HasOwnReset(type) ? new PacketPool(factory) : null);
    }

    private static IEnumerable<Type> GetPacketTypes(Assembly assembly)
    {
        Type?[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            types = exception.Types;
        }

        return types
            .OfType<Type>()
            .Where(type => type is { IsAbstract: false, IsInterface: false }
                && type.IsAssignableTo(typeof(IPacket))
                && type.GetConstructor(Type.EmptyTypes) is not null);
    }

    private static Func<IPacket> CreateFactory(Type type)
        => Expression.Lambda<Func<IPacket>>(Expression.Convert(Expression.New(type), typeof(IPacket))).Compile();

    // A type without its own Reset would carry values of one packet into the next, so it is never pooled.
    private static bool HasOwnReset(Type type)
    {
        Type? declaring = type.GetMethod(nameof(IPacket.Reset), Type.EmptyTypes)?.DeclaringType;
        return declaring is not null && declaring != typeof(PacketBase);
    }

    private sealed record Registration(Type Type, Func<IPacket> Factory, PacketDirection Direction, PacketPool? Pool);
}
