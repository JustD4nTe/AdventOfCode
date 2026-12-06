using AoC.Shared.Helpers;
using AoC.Shared.ValueObjects;

namespace AoC.Shared.Types;

public class Grid2D<T> where T : IComparable<T>
{
    private readonly T[][] _grid;

    public readonly int Height;
    public readonly int Length;

    public Grid2D(int length, int height)
    {
        _grid = ArrayHelper.InitMap<T>(length, height);
    }

    public Grid2D(T[][] input)
    {
        Height = input.Length;
        Length = input[0].Length;

        _grid = new T[Height][];

        for (var y = 0; y < Height; y++)
        {
            _grid[y] = new T[Length];

            for (var x = 0; x < Length; x++)
                _grid[y][x] = input[y][x];
        }
    }

    public T this[Position2D p]
    {
        get => _grid[p.Y][p.X];
        set => _grid[p.Y][p.X] = value;
    }

    public T this[int y, int x]
    {
        get => _grid[y][x];
        set => _grid[y][x] = value;
    }

    public bool IsValid(Position2D p)
        => p.Y >= 0 && p.Y < Height && p.X >= 0 && p.X < Length;

    public IEnumerable<Position2D> GoThroughGrid()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Length; x++)
            {
                yield return new Position2D(x, y);
            }
        }
    }

    public Grid2D<T> Rotate()
    {
        if (_grid is null || _grid.Length == 0)
            throw new ArgumentNullException("Grid cannot be empty");

        var res = new T[Height][];

        for (int y = 0; y < Height; ++y)
        {
            res[y] = new T[Length];

            for (int x = 0; x < Length; ++x)
                res[y][x] = _grid[Length - x - 1][y];
        }

        return new(res);
    }

    public Grid2D<T> Flip()
    {
        if (_grid is null || _grid.Length == 0)
            throw new ArgumentNullException("Grid cannot be empty");

        var res = new T[Height][];

        for (var y = 0; y < Height; y++)
        {
            res[y] = new T[Length];

            for (var x = 0; x < Length; x++)
                res[y][x] = _grid[Length - y - 1][x];
        }

        return new(res);
    }

    public Grid2D<T> Transpose()
    {
        if (_grid is null || _grid.Length == 0)
            throw new ArgumentNullException("Grid cannot be empty");

        var res = new T[Length][];

        for (var y = 0; y < Length; y++)
        {
            res[y] = new T[Length];

            for (var x = 0; x < Length; x++)
                res[y][x] = _grid[x][y];
        }

        return new(res);
    }

    public Position2D? IndexOf(T v)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Length; x++)
            {
                if (_grid[y][x].CompareTo(v) == 0)
                {
                    return new Position2D(x, y);
                }
            }
        }

        return null;
    }
}