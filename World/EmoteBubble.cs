using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Shows, moves or removes an emote bubble.</summary>
[Packet((byte)PacketTypes.EmoteBubble, PacketDirection.ServerToClient)]
public sealed class EmoteBubble : PacketBase
{
    private const byte RemoveMarker = byte.MaxValue;

    public override byte Id => (byte)PacketTypes.EmoteBubble;

    public int BubbleId { get; set; }
    public bool IsRemoval { get; set; }
    public EmoteBubbleAnchorType AnchorType { get; set; }

    /// <summary>
    /// The NPC or player index, or a <see cref="ProjectileKey"/>. Until protocol 326 always a ushort.
    /// </summary>
    public int AnchorMeta { get; set; }

    public ushort LifeTime { get; set; }
    public byte EmoteId { get; set; }

    /// <summary>Until protocol 326, after a negative emote id. The game has no such emote.</summary>
    public bool HasMetadata { get; set; }
    public short Metadata { get; set; }

    /// <summary>Picks the layout: from <see cref="ProtocolVersions.V146"/> up the newer one. Set by reading.</summary>
    public int Protocol { get; set; } = ProtocolVersions.Current;

    private bool Is146 => Protocol >= ProtocolVersions.V146;

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(BubbleId);
        if (IsRemoval)
        {
            writer.WriteByte(RemoveMarker);
            return;
        }

        writer.WriteByte((byte)AnchorType);
        if (Is146)
        {
            switch (AnchorType)
            {
                case EmoteBubbleAnchorType.Npc:
                    writer.WriteUInt16((ushort)AnchorMeta);
                    break;

                case EmoteBubbleAnchorType.Player:
                    writer.WriteByte((byte)AnchorMeta);
                    break;

                case EmoteBubbleAnchorType.Projectile:
                    writer.WriteInt32(AnchorMeta);
                    break;
            }

            writer.WriteUInt16(LifeTime);
            writer.WriteByte(EmoteId);
            return;
        }

        writer.WriteUInt16((ushort)AnchorMeta);
        writer.WriteUInt16(LifeTime);
        writer.WriteByte(EmoteId);
        if (HasMetadata)
            writer.WriteInt16(Metadata);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        BubbleId = reader.ReadInt32();
        byte marker = reader.ReadByte();
        if (marker == RemoveMarker)
        {
            SetRemoval();
            return;
        }

        IsRemoval = false;
        AnchorType = (EmoteBubbleAnchorType)marker;
        HasMetadata = false;
        Metadata = 0;

        if (IsLayout146(AnchorType, reader.RemainingCount))
        {
            Protocol = ProtocolVersions.V146;
            AnchorMeta = AnchorType switch
            {
                EmoteBubbleAnchorType.Npc => reader.ReadUInt16(),
                EmoteBubbleAnchorType.Player => reader.ReadByte(),
                EmoteBubbleAnchorType.Projectile => reader.ReadInt32(),
                _ => 0,
            };
            LifeTime = reader.ReadUInt16();
            EmoteId = reader.ReadByte();
            return;
        }

        Protocol = ProtocolVersions.V1458;
        AnchorMeta = reader.ReadUInt16();
        LifeTime = reader.ReadUInt16();
        EmoteId = reader.ReadByte();
        HasMetadata = reader.RemainingCount >= 2;
        Metadata = HasMetadata ? reader.ReadInt16() : (short)0;
    }

    public override void Reset()
    {
        BubbleId = 0;
        IsRemoval = false;
        AnchorType = default;
        AnchorMeta = 0;
        LifeTime = 0;
        EmoteId = 0;
        HasMetadata = false;
        Metadata = 0;
        Protocol = ProtocolVersions.Current;
    }

    // The older layout has 5 bytes left, or 7 with the metadata. An NPC anchor looks the same in both.
    // A projectile anchor with 7 bytes is read as the newer layout.
    private static bool IsLayout146(EmoteBubbleAnchorType kind, int remaining) => kind switch
    {
        EmoteBubbleAnchorType.Npc => false,
        EmoteBubbleAnchorType.Player => remaining == 4,
        EmoteBubbleAnchorType.Projectile => remaining == 7,
        _ => remaining == 3,
    };

    private void SetRemoval()
    {
        IsRemoval = true;
        AnchorType = default;
        AnchorMeta = 0;
        LifeTime = 0;
        EmoteId = 0;
        HasMetadata = false;
        Metadata = 0;
    }
}
