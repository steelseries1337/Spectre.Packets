using Spectre.Packets.Connection;
using Spectre.Packets.Player;
using Spectre.Packets.Types;
using Spectre.Packets.World;
using Xunit;

namespace Spectre.Packets.Tests;

/// <summary>Bytes of packets that a write and a read alone would not prove right.</summary>
public sealed class PacketLayoutTests
{
    [Fact]
    public void PlayerHurt_DodgeableIsTheThirdFlag()
    {
        byte[] payload = Wire.Write(new PlayerHurtV2 { PlayerSlot = 1, Damage = 10, HitDirection = 1, IsDodgeable = true });

        // The flags stand before the last byte.
        Assert.Equal(0b100, payload[^2]);

        PlayerHurtV2 parsed = Wire.Read<PlayerHurtV2>(payload);
        Assert.True(parsed.IsDodgeable);
        Assert.False(parsed.IsCritical);
        Assert.False(parsed.IsPvp);
    }

    [Fact]
    public void PlayerAnimation_KeepsTheLengthOfItsProtocol()
    {
        var packet = new PlayerAnimation { PlayerSlot = 3, ItemRotation = 1.5f, ItemAnimation = 20, ItemAnimationMax = 25 };
        byte[] since329 = Wire.Write(packet);
        byte[] until326 = since329[..^2];

        Assert.Equal((short)25, Wire.Read<PlayerAnimation>(since329).ItemAnimationMax);

        PlayerAnimation parsed = Wire.Read<PlayerAnimation>(until326);
        Assert.Null(parsed.ItemAnimationMax);
        Assert.Equal(until326, Wire.Write(parsed));
    }

    [Fact]
    public void TweakItem_StripSizeFields_RemovesOnlyWidthAndHeight()
    {
        var packet = new TweakItem
        {
            ItemIndex = 5,
            HasWidth = true,
            Width = 20,
            HasHeight = true,
            Height = 30,
            HasScale = true,
            Scale = 2f
        };

        Assert.True(packet.StripSizeFields());
        Assert.False(packet.StripSizeFields());

        // Index, first flags with only "more flags follow", second flags with only the scale, scale.
        Assert.Equal([5, 0, 0x80, 0x04, .. BitConverter.GetBytes(2f)], Wire.Write(packet));
    }

    [Fact]
    public void CustomServerAck_IsASevenBitInteger()
    {
        byte[] payload = [0xAC, 0x02];

        CustomServerAck parsed = Wire.Read<CustomServerAck>(payload);

        Assert.Equal(300, parsed.Value);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void DisplayedItems_HaveTheStackBeforeThePrefix()
    {
        byte[] item = [0x2A, 0x01, 3, 0, 82];
        byte[] onADoll = [1, 7, 0, 0, 0, 4, (byte)DisplayDollItemSyncCommand.Equipment, .. item];
        byte[] onARack = [1, 7, 0, 0, 0, 1, .. item];

        var doll = Wire.Read<TileEntityDisplayDollItemSync>(onADoll);
        var rack = Wire.Read<TileEntityHatRackItemSync>(onARack);

        Assert.All([doll.Item, rack.Item], read => Assert.Equal((298, 3, 82), (read.ItemType, read.Stack, read.Prefix)));
        Assert.Equal(onADoll, Wire.Write(doll));
        Assert.Equal(onARack, Wire.Write(rack));
    }

    [Fact]
    public void ProjectileTrackers_AreAKeyAndAType()
    {
        var key = new ProjectileKey(spawner: 6, index: 123, generation: 45);
        byte[] payload = [6, .. BitConverter.GetBytes(key.Value), 0x0D, 0x02, 0, 0, 0, 0, 0, 0];

        var packet = Wire.Read<SyncProjectileTrackers>(payload);

        Assert.Equal(key, packet.PiggyBankProjectile.Key);
        Assert.Equal(525, packet.PiggyBankProjectile.ProjectileType);
        Assert.True(packet.PiggyBankProjectile.IsTrackingSomething);
        Assert.False(packet.VoidLensChestProjectile.IsTrackingSomething);
        Assert.Equal(payload, Wire.Write(packet));
    }

    [Theory]
    [InlineData("Ore", 0, new byte[] { 3, 3, (byte)'O', (byte)'r', (byte)'e' })]
    [InlineData("", 0, new byte[] { 0 })]
    [InlineData("", 255, new byte[] { 255 })]
    [InlineData("a name of 21 letters.", 21, new byte[] { 0 })]
    public void ChestName_StartsWithItsLength(string name, byte nameLength, byte[] expected)
    {
        byte[] payload = Wire.Write(new ChestName { ChestIndex = 1, NameLength = nameLength, Name = name });

        Assert.Equal(expected, payload[6..]);
        Assert.Equal(payload, Wire.Write(Wire.Read<ChestName>(payload)));
    }
}
