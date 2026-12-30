using System.Reflection;
using Spectre.Packets.Modules;
using Spectre.Packets.Types;

namespace Spectre.Packets.Tests;

/// <summary>Sets every property of a packet, nested data included, to something other than its default.</summary>
internal static class PacketFiller
{
    public static T Fill<T>(T target) where T : notnull
    {
        Fill(target, Activator.CreateInstance(target.GetType())!);
        return target;
    }

    private static void Fill(object target, object defaults)
    {
        foreach (PropertyInfo property in target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.GetIndexParameters().Length > 0)
                continue;

            object? defaultValue = property.GetValue(defaults);
            if (property.SetMethod is { IsPublic: true })
                property.SetValue(target, OtherThan(defaultValue, property.PropertyType));
            else if (defaultValue is not null && IsLibraryClass(property.PropertyType))
                Fill(property.GetValue(target)!, defaultValue);
        }
    }

    private static object OtherThan(object? value, Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        if (type == typeof(bool))
            return !(value as bool? ?? false);
        if (type == typeof(string))
            return "filled";
        if (type == typeof(Guid))
            return new Guid("11112222-3333-4444-5555-666677778888");
        if (type.IsEnum)
            return Enum.GetValues(type).Cast<object>().FirstOrDefault(other => !other.Equals(value)) ?? Enum.ToObject(type, 42);
        if (type.IsPrimitive)
            return Convert.ChangeType(42, type);
        if (type.IsArray)
            return ArrayOtherThan((Array?)value, type.GetElementType()!);
        if (type == typeof(ProjectileKey))
            return new ProjectileKey(spawner: 3, index: 7, generation: 11);
        if (type == typeof(NetworkText))
            return NetworkText.FromLiteral("filled");
        if (type == typeof(TileEntityNetworkData))
            return Fill(new TrainingDummyTileEntityData());
        if (type == typeof(TileEntitySectionData))
            return Fill(new TrainingDummyTileEntitySectionData());
        if (type == typeof(INetModulePayload))
            return Fill(new NetPingModulePayload());
        if (type.IsValueType)
            return FillFields(type);
        if (IsLibraryClass(type) && !type.IsAbstract)
            return Fill(Activator.CreateInstance(type)!);

        throw new NotSupportedException($"No sample value for {type.Name}.");
    }

    // Arrays with a fixed length keep it, the others start out empty.
    private static Array ArrayOtherThan(Array? value, Type elementType)
    {
        int length = value is { Length: > 0 } ? value.Length : 2;
        var result = Array.CreateInstance(elementType, length);
        for (int i = 0; i < length; i++)
            result.SetValue(OtherThan(null, elementType), i);

        return result;
    }

    private static object FillFields(Type type)
    {
        object value = Activator.CreateInstance(type)!;
        foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
            field.SetValue(value, OtherThan(null, field.FieldType));

        return value;
    }

    private static bool IsLibraryClass(Type type) => type.IsClass && type.Assembly == typeof(IPacket).Assembly;
}
