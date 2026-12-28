using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests.Units;

public class UnitTests
{
    [Fact]
    public void PlaceUnit_CreatesSettler()
    {
        WorldMap world = new(80, 50);
        GameState game = new(world);

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.Equal(1, settler.Id);
        Assert.Equal(UnitType.Settler, settler.Type);
        Assert.Equal(10, settler.X);
        Assert.Equal(15, settler.Y);
    }

    [Fact]
    public void PlaceUnit_RejectsUnknownUnitType()
    {
        GameState game = new(new WorldMap(80, 50));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => game.PlaceUnit(
                (UnitType)999,
                10,
                15
            )
        );
    }

    [Fact]
    public void Unit_PositionUsesLogicalCoordinates()
    {
        GameState game = new(new WorldMap(20, 20));

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            3,
            2
        );

        Assert.Equal(
            new MapPosition(6, 2),
            settler.Position
        );

        Assert.Equal(3, settler.X);
        Assert.Equal(2, settler.Y);
    }

    [Fact]
    public void Unit_MovementUpdatesLogicalPosition()
    {
        WorldMap world = new(20, 20);

        world.GetTile(3, 3).Terrain =
            TerrainType.Grassland;

        GameState game = new(world);

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            3,
            2
        );

        Assert.True(
            game.TryMoveUnit(settler.Id, 3, 3)
        );

        Assert.Equal(
            new MapPosition(7, 3),
            settler.Position
        );

        Assert.Equal(3, settler.X);
        Assert.Equal(3, settler.Y);
    }

    [Fact]
    public void PlaceUnit_AcceptsLogicalPosition()
    {
        GameState game = new(new WorldMap(20, 20));

        Unit unit = game.PlaceUnit(
            UnitType.Settler,
            new MapPosition(6, 2)
        );

        Assert.Equal(new MapPosition(6, 2), unit.Position);
        Assert.Equal(3, unit.X);
        Assert.Equal(2, unit.Y);
    }

    [Fact]
    public void PlaceUnit_AcceptsStoragePosition()
    {
        GameState game = new(new WorldMap(20, 20));

        Unit unit = game.PlaceUnit(
            UnitType.Settler,
            new StoragePosition(3, 2)
        );

        Assert.Equal(new MapPosition(6, 2), unit.Position);
        Assert.Equal(3, unit.X);
        Assert.Equal(2, unit.Y);
    }

    [Fact]
    public void PlaceUnit_RejectsInvalidLogicalPosition()
    {
        GameState game = new(new WorldMap(20, 20));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => game.PlaceUnit(
                UnitType.Settler,
                new MapPosition(4, 3)
            )
        );

        Assert.Empty(game.Units);
    }
}