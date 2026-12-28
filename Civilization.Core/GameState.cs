using Civilization.Core.Units;
using Civilization.Core.World;
using Civilization.Core.Cities;
using Civilization.Core.Cities.Production;

namespace Civilization.Core;

public sealed class GameState
{
    private readonly List<Unit> _units = new();

    private readonly IReadOnlyList<Unit> _readOnlyUnits;

    private int _nextUnitId = 1;

    private readonly List<City> _cities = new();

    private readonly IReadOnlyList<City> _readOnlyCities;

    private int _nextCityId = 1;

    public IReadOnlyList<City> Cities => _readOnlyCities;

    public WorldMap World { get; }

    public IReadOnlyList<Unit> Units => _readOnlyUnits;

    public int TurnNumber { get; private set; } = 1;

    public GameState(WorldMap world)
    {
        World = world ??
            throw new ArgumentNullException(nameof(world));

        _readOnlyUnits = _units.AsReadOnly();
        _readOnlyCities = _cities.AsReadOnly();
    }

    public Unit PlaceUnit(
        UnitType type,
        int x,
        int y)
    {
        if (!World.IsValidCoordinate(x, y))
        {
            throw new ArgumentOutOfRangeException(
                nameof(x),
                $"Position ({x}, {y}) is outside the world map."
            );
        }

        // Validate the unit type before assigning an ID.
        UnitDefinitions.Get(type);

        Unit unit = new(
            id: _nextUnitId,
            type: type,
            x: x,
            y: y
        );

        _units.Add(unit);

        _nextUnitId++;

        return unit;
    }

    public Unit PlaceUnit(
        UnitType type,
        MapPosition position)
    {
        if (!World.Topology.IsValidPosition(position))
        {
            throw new ArgumentOutOfRangeException(
                nameof(position),
                $"Position {position} is outside the world map."
            );
        }

        StoragePosition storage =
            MapCoordinates.ToStoragePosition(position);

        return PlaceUnit(
            type,
            storage.Column,
            storage.Row
        );
    }

    public Unit PlaceUnit(
        UnitType type,
        StoragePosition position)
    {
        return PlaceUnit(
            type,
            position.Column,
            position.Row
        );
    }

    public bool TryMoveUnit(
        int unitId,
        int destinationX,
        int destinationY)
    {
        if (!World.IsValidCoordinate(
            destinationX,
            destinationY))
        {
            return false;
        }

        MapPosition destination =
            MapCoordinates.FromStorage(
                destinationX,
                destinationY
            );

        return TryMoveUnit(unitId, destination);
    }

    public bool TryMoveUnit(
        int unitId,
        MapPosition destination)
    {
        Unit? unit = _units.Find(u => u.Id == unitId);

        if (unit is null)
            return false;

        // No movement allowance remaining.
        if (unit.MovementPointsRemaining < 1)
            return false;

        // Destination must be a valid logical map position.
        if (!World.Topology.IsValidPosition(destination))
            return false;

        // Apply topology-aware adjacency.
        if (!World.Topology.AreAdjacent(
            unit.Position,
            destination))
        {
            return false;
        }

        MapTile destinationTile = World.GetTile(destination);

        // Land units cannot enter ocean tiles.
        if (destinationTile.Terrain == TerrainType.Ocean)
            return false;

        const int movementCost = 1;

        if (unit.MovementPointsRemaining < movementCost)
            return false;

        unit.MoveTo(destination, movementCost);

        return true;
    }

    public bool TryMoveUnit(
        int unitId,
        StoragePosition destination)
    {
        return TryMoveUnit(
            unitId,
            destination.Column,
            destination.Row
        );
    }

    public bool TryFoundCity(int settlerId, string cityName)
    {
        // Find the unit attempting to found the city.
        Unit? settler = _units.Find(
            unit => unit.Id == settlerId
        );

        if (settler is null)
            return false;

        // Only Settlers can found cities.
        if (settler.Type != UnitType.Settler)
            return false;

        // Validate the city name.
        if (string.IsNullOrWhiteSpace(cityName))
            return false;

        // Validate the Settler's location.
        if (!World.Topology.IsValidPosition(settler.Position))
            return false;

        MapTile tile = World.GetTile(settler.Position);

        // Check whether the terrain permits founding.
        if (!CityRules.CanFoundOn(tile.Terrain))
            return false;

        // Prevent two cities occupying the same tile.
        if (_cities.Any(city =>
            city.Position == settler.Position))
        {
            return false;
        }

        // Avoid overflowing the city ID counter.
        if (_nextCityId == int.MaxValue)
            return false;

        // All validation has succeeded.
        City city = new(
            id: _nextCityId,
            name: cityName,
            position: settler.Position
        );

        // Commit the founding operation.
        _cities.Add(city);
        _units.Remove(settler);

        _nextCityId++;

        return true;
    }

    public void EndTurn()
    {
        const int shieldsPerTurn = 4;

        // PHASE 1: VALIDATION
        // Nothing in GameState is modified during this phase.

        if (TurnNumber == int.MaxValue)
        {
            throw new InvalidOperationException(
                "Maximum turn number reached."
            );
        }

        List<City> completingCities = new();

        foreach (City city in _cities)
        {
            var production = city.Production;

            // Validate the production target.
            if (production.Target != ProductionType.Settler)
            {
                throw new InvalidOperationException(
                    $"Unsupported production target: {production.Target}"
                );
            }

            // Calculate production progress without modifying it.
            long projectedShields = production.AccumulatedShields;

            if (!production.IsComplete)
            {
                projectedShields += shieldsPerTurn;
            }

            if (projectedShields > int.MaxValue)
            {
                throw new InvalidOperationException(
                    "Production shield capacity exceeded."
                );
            }

            if (projectedShields >= production.RequiredShields)
            {
                completingCities.Add(city);

                // Validate the location where the unit will appear.
                if (!World.Topology.IsValidPosition(city.Position))
                {
                    throw new InvalidOperationException(
                        "City has an invalid production location."
                    );
                }
            }
        }

        // Verify that all new units can receive valid IDs.
        // The current PlaceUnit implementation increments the ID
        // after creating each unit, so reserve room for that increment.

        if ((long)_nextUnitId + completingCities.Count > int.MaxValue)
        {
            throw new InvalidOperationException(
                "Insufficient unit IDs to complete production."
            );
        }

        // PHASE 2: EXECUTION
        // All expected validation failures have been checked.

        foreach (Unit unit in _units)
        {
            unit.ResetMovementPoints();
        }

        foreach (City city in _cities)
        {
            var production = city.Production;

            if (!production.IsComplete)
            {
                production.AddShields(shieldsPerTurn);
            }

            if (!production.IsComplete)
                continue;

            PlaceUnit(
                UnitType.Settler,
                city.Position
            );

            production.CompleteProduction();
        }

        TurnNumber++;
    }

    internal void SetNextUnitIdForTesting(int nextUnitId)
    {
        if (nextUnitId < 1)
            throw new ArgumentOutOfRangeException(nameof(nextUnitId));

        if (nextUnitId < _nextUnitId)
            throw new ArgumentOutOfRangeException(
                nameof(nextUnitId),
                "The next unit ID cannot move backwards."
            );

        _nextUnitId = nextUnitId;
    }
}