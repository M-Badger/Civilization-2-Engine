using Civilization.Core.World;

namespace Civilization.Tests.World;

public class WorldMapTests
{
    [Fact]
    public void Constructor_CreatesCorrectDimensions()
    {
        WorldMap world = new(80, 50);

        Assert.Equal(80, world.Width);
        Assert.Equal(50, world.Height);
    }

    [Fact]
    public void Constructor_RejectsInvalidDimensions()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new WorldMap(0, 50)
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new WorldMap(80, -1)
        );
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(79, 49, true)]
    [InlineData(80, 49, false)]
    [InlineData(-1, 0, false)]
    [InlineData(0, 50, false)]
    public void IsValidCoordinate_ReturnsExpectedResult(
        int x,
        int y,
        bool expected)
    {
        WorldMap world = new(80, 50);

        Assert.Equal(
            expected,
            world.IsValidCoordinate(x, y)
        );
    }

    [Fact]
    public void GetTile_ReturnsCorrectTile()
    {
        WorldMap world = new(80, 50);

        MapTile tile = world.GetTile(25, 17);

        Assert.Equal(25, tile.X);
        Assert.Equal(17, tile.Y);
        Assert.Equal(TerrainType.Ocean, tile.Terrain);
    }

    [Fact]
    public void GetTile_ReturnsSameInstance()
    {
        WorldMap world = new(80, 50);

        MapTile first = world.GetTile(10, 10);
        MapTile second = world.GetTile(10, 10);

        Assert.Same(first, second);
    }

    [Fact]
    public void TryGetTile_ReturnsFalseOutsideMap()
    {
        WorldMap world = new(80, 50);

        bool found = world.TryGetTile(
            100,
            100,
            out MapTile? tile
        );

        Assert.False(found);
        Assert.Null(tile);
    }

    [Fact]
    public void GetTile_LogicalPositionMatchesStoragePosition()
    {
        WorldMap world = new(20, 20);

        MapTile storageTile = world.GetTile(3, 2);

        MapTile logicalTile = world.GetTile(
            new MapPosition(6, 2)
        );

        Assert.Same(storageTile, logicalTile);
    }

    [Fact]
    public void NewWorld_IsFlatByDefault()
    {
        WorldMap world = new(20, 20);

        Assert.False(world.Topology.WrapHorizontally);
    }

    [Fact]
    public void NewWorld_CanUseCylindricalTopology()
    {
        WorldMap world = new(
            20,
            20,
            wrapHorizontally: true
        );

        Assert.True(world.Topology.WrapHorizontally);
    }

    [Fact]
    public void CylindricalWorld_PreservesTileStorage()
    {
        WorldMap world = new(
            20,
            20,
            wrapHorizontally: true
        );

        Assert.Equal(20, world.Width);
        Assert.Equal(20, world.Height);

        Assert.True(world.IsValidCoordinate(0, 10));
        Assert.True(world.IsValidCoordinate(19, 10));

        Assert.False(world.IsValidCoordinate(-1, 10));
        Assert.False(world.IsValidCoordinate(20, 10));

        Assert.NotNull(world.GetTile(0, 10));
        Assert.NotNull(world.GetTile(19, 10));
    }

    [Fact]
    public void GetTile_StoragePositionMatchesIntegerCoordinates()
    {
        WorldMap world = new(20, 20);

        MapTile fromIntegers = world.GetTile(3, 2);

        MapTile fromPosition = world.GetTile(
            new StoragePosition(3, 2)
        );

        Assert.Same(fromIntegers, fromPosition);
    }

    [Fact]
    public void GetTile_MapPositionMatchesStoragePosition()
    {
        WorldMap world = new(20, 20);

        StoragePosition storage = new(3, 3);

        MapPosition logical =
            MapCoordinates.FromStorage(storage);

        Assert.Same(
            world.GetTile(storage),
            world.GetTile(logical)
        );
    }

    [Fact]
    public void IsValidCoordinate_StoragePositionValidatesBounds()
    {
        WorldMap world = new(20, 20);

        Assert.True(
            world.IsValidCoordinate(new StoragePosition(0, 0))
        );

        Assert.False(
            world.IsValidCoordinate(new StoragePosition(-1, 0))
        );

        Assert.False(
            world.IsValidCoordinate(new StoragePosition(20, 0))
        );
    }

    [Fact]
    public void TryGetTile_StoragePositionHandlesInvalidCoordinates()
    {
        WorldMap world = new(20, 20);

        bool found = world.TryGetTile(
            new StoragePosition(-1, 0),
            out MapTile? tile
        );

        Assert.False(found);
        Assert.Null(tile);
    }

    [Fact]
    public void TryGetTile_MapPositionHandlesValidCoordinates()
    {
        WorldMap world = new(20, 20);

        MapPosition position =
            MapCoordinates.FromStorage(3, 2);

        bool found = world.TryGetTile(
            position,
            out MapTile? tile
        );

        Assert.True(found);
        Assert.NotNull(tile);

        Assert.Same(
            world.GetTile(3, 2),
            tile
        );
    }

    [Fact]
    public void TryGetTile_MapPositionRejectsInvalidParity()
    {
        WorldMap world = new(20, 20);

        bool found = world.TryGetTile(
            new MapPosition(4, 3),
            out MapTile? tile
        );

        Assert.False(found);
        Assert.Null(tile);
    }

    [Fact]
    public void MapTile_EvenRowUsesLogicalPosition()
    {
        WorldMap world = new(20, 20);

        MapTile tile = world.GetTile(3, 2);

        Assert.Equal(
            new MapPosition(6, 2),
            tile.Position
        );

        Assert.Equal(3, tile.X);
        Assert.Equal(2, tile.Y);
    }

    [Fact]
    public void MapTile_OddRowUsesLogicalPosition()
    {
        WorldMap world = new(20, 20);

        MapTile tile = world.GetTile(3, 3);

        Assert.Equal(
            new MapPosition(7, 3),
            tile.Position
        );

        Assert.Equal(3, tile.X);
        Assert.Equal(3, tile.Y);
    }
}