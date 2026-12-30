using Spectre.Packets.Internal;

namespace Spectre.Packets.Modules;

[Packet((byte)PacketTypes.LoadNetModule, PacketDirection.Both)]
public sealed class LoadNetModulePacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.LoadNetModule;

    /// <summary>Only used when <see cref="Module"/> is null: a module knows its own id.</summary>
    public ushort ModuleId { get; set; }

    public INetModulePayload? Module { get; set; }

    /// <summary>The body of a module this library has no type for. Not written when <see cref="Module"/> is set.</summary>
    public byte[] RawPayload { get; set; } = [];

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(Module?.ModuleId ?? ModuleId);

        if (Module is null)
        {
            writer.WriteBytes(RawPayload);
        }
        else if (Module is ISpanNetModulePayload module)
        {
            module.Serialize(ref writer);
        }
        else
        {
            using var buffer = new PooledByteBufferWriter();
            using var binaryWriter = new BinaryWriter(new BufferWriterStream(buffer));
            Module.Serialize(binaryWriter);
            writer.WriteBytes(buffer.WrittenSpan);
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ModuleId = reader.ReadUInt16();

        NetModulePayloadBase? module = CreateModule((NetModuleIds)ModuleId, reader.RemainingCount);
        Module = module;
        RawPayload = module is null ? reader.ReadRemainingBytes() : [];
        module?.Deserialize(ref reader);
    }

    public T? GetModule<T>() where T : class, INetModulePayload => Module as T;

    public override void Reset()
    {
        ModuleId = 0;
        Module = null;
        RawPayload = [];
    }

    public override string ToString()
        => Module is null
            ? $"LoadNetModule(ModuleId={ModuleId}, RawBytes={RawPayload.Length})"
            : $"LoadNetModule(ModuleId={ModuleId}, Payload={Module})";

    private static NetModulePayloadBase? CreateModule(NetModuleIds id, int length) => id switch
    {
        NetModuleIds.Liquid => new NetLiquidModulePayload(),
        NetModuleIds.Text => new NetTextModulePayload(),
        NetModuleIds.Ping => new NetPingModulePayload(),
        NetModuleIds.Ambience => new NetAmbienceModulePayload(),
        NetModuleIds.Bestiary => new NetBestiaryModulePayload(),

        // Until protocol 324 this is the id of the journey powers, which never take 4 bytes. They are left raw.
        NetModuleIds.CreativeUnlocks when length == NetCreativeUnlocksModulePayload.Size => new NetCreativeUnlocksModulePayload(),

        NetModuleIds.CreativePowers => new NetCreativePowersModulePayload(),
        NetModuleIds.CreativeUnlocksPlayerReport => new NetCreativeUnlocksPlayerReportModulePayload(),
        NetModuleIds.TeleportPylon => new NetTeleportPylonModulePayload(),
        NetModuleIds.Particles => new NetParticlesModulePayload(),
        NetModuleIds.CreativePowerPermissions => new NetCreativePowerPermissionsModulePayload(),
        NetModuleIds.Banners => new NetBannersModulePayload(),
        NetModuleIds.CraftingRequests => new NetCraftingRequestsModulePayload(),
        NetModuleIds.LeashedEntity => new NetLeashedEntityModulePayload(),
        NetModuleIds.UnbreakableWallScan => new NetUnbreakableWallScanModulePayload(),
        _ => null
    };
}
