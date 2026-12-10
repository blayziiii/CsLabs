using System.IO;
public class World
{
    private readonly char[,] _map;
    private readonly GameObject?[,] _objects;
    public int Width { get; }
    public int Height { get; }
    public Player Player { get; } = new Player();
    private World(int width, int height)
    {
        Width = width;
        Height = height;
        _map = new char[height, width];
        _objects = new GameObject?[height, width];
    }
    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);
        World world = new World(width, height);
        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];
                world._map[y, x] = symbol;
                switch (symbol)
                {
                    case 'M':
                        world._objects[y, x] = new Monster(x, y);
                        break;
                    case 'F':
                        world._objects[y, x] = new Fire(x, y);
                        break;
                    case 'C':
                        world._objects[y, x] = new Chest(x, y);
                        break;
                }
            }
        }

        return world;
    }
    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return null;

        return _objects[y, x];
    }
    public string[] GetMapRows()
    {
        string[] rows = new string[Height];

        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];

            for (int x = 0; x < Width; x++)
                row[x] = _objects[y, x]?.MapSymbol ?? _map[y, x];

            rows[y] = new string(row);
        }
        return rows;
    }
}
