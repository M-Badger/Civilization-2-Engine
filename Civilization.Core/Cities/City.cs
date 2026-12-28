using Civilization.Core.Cities.Production;
using Civilization.Core.World;

namespace Civilization.Core.Cities;

public sealed class City
{
    public int Id { get; }

    public string Name { get; }

    public MapPosition Position { get; }

    public int X =>
        MapCoordinates.ToStoragePosition(Position).Column;

    public int Y =>
        MapCoordinates.ToStoragePosition(Position).Row;

    public int Population { get; private set; }

    public CityProduction Production { get; }

    internal City(
        int id,
        string name,
        MapPosition position)
    {
        if (id < 1)
            throw new ArgumentOutOfRangeException(nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "City name cannot be empty.",
                nameof(name)
            );

        Id = id;
        Name = name.Trim();
        Position = position;

        Population = 1;
        Production = new CityProduction(ProductionType.Settler);
    }

    internal City(
        int id,
        string name,
        int x,
        int y)
        : this(
            id,
            name,
            MapCoordinates.FromStorage(x, y))
    {
    }
}