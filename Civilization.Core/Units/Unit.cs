using Civilization.Core.World;

namespace Civilization.Core.Units;

public sealed class Unit
{
    public int Id { get; }

    public UnitType Type { get; }

    public MapPosition Position { get; private set; }

    public int X =>
        MapCoordinates.ToStoragePosition(Position).Column;

    public int Y =>
        MapCoordinates.ToStoragePosition(Position).Row;

    public int MovementPointsRemaining { get; private set; }

    internal Unit(
        int id,
        UnitType type,
        int x,
        int y)
    {
        if (id < 1)
            throw new ArgumentOutOfRangeException(nameof(id));

        UnitDefinition definition = UnitDefinitions.Get(type);

        Id = id;
        Type = type;
        Position = MapCoordinates.FromStorage(x, y);

        MovementPointsRemaining = definition.MovementPoints;
    }

    internal void MoveTo(
        MapPosition destination,
        int movementCost)
    {
        if (movementCost <= 0 ||
            movementCost > MovementPointsRemaining)
        {
            throw new ArgumentOutOfRangeException(
                nameof(movementCost)
            );
        }

        Position = destination;
        MovementPointsRemaining -= movementCost;
    }

    internal void ResetMovementPoints()
    {
        MovementPointsRemaining =
            UnitDefinitions.Get(Type).MovementPoints;
    }
}