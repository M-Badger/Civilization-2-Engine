namespace Civilization.Core.World;

public sealed class MapTile
{
    public MapPosition Position { get; }

    public int X =>
        MapCoordinates.ToStoragePosition(Position).Column;

    public int Y =>
        MapCoordinates.ToStoragePosition(Position).Row;

    public TerrainType Terrain { get; set; }

    public MapTile(
        int x,
        int y,
        TerrainType terrain)
    {
        Position = MapCoordinates.FromStorage(x, y);
        Terrain = terrain;
    }
}