using System.Runtime.CompilerServices;

public class World
{
    private int _width; 
    private int _height;
    private int _turn;
    private List<Organism> _organisms;
    private Random _random;
    private int totalOrganisms;

    public World(int width, int height)
    {
        _width = width;
    _height = height;
    _turn = 0;
    _organisms = new List<Organism>();
    _random = new Random();
    }


    public int GetWidth()
    {
        return _width;
    }


    public int GetOrganismCount()
    {
        return _organisms.Count;
    }


    public int GetHeight()
    {
        return _height;
    }


    public int GetTurn()
    {
        return _turn;
    }


    public Random GetRandom()
    {
        return _random;
    }


    public bool IsInBounds(int x, int y)
    {
        if(x >= 0 && y >= 0 && x < _width && y < _height)
        return true;
        else
        return false;
    }


    public Organism GetOrganismAt(int x, int y)
    {
        foreach (Organism organism in _organisms)
        {
            if(organism.GetX() == x && organism.GetY() == y)
            {
                return organism;
            }
        }
        return null;
    }


    public bool IsTileEmpty(int x, int y)
    {    
        return IsInBounds(x, y) && GetOrganismAt(x, y) == null;
    }


    public bool AddOrganism(Organism organism)
    {
        if (!IsTileEmpty(organism.GetX(), organism.GetY()))
        return false;
        else
        {
            _organisms.Add(organism);
            return true;
        }
    }


    public List<Organism> GetOrganisms()
    {
        return new List<Organism>(_organisms);
    }


    public bool TryGetEmptyNeighbor(int x, int y, out int newX, out int newY)
    {
         int[] dx = { 0, 0, -1, 1 };
        int[] dy = { -1, 1, 0, 0 };

        int start = _random.Next(4);
        for (int i = 0; i < 4; i++)
        {
            int direction = (start + i) % 4;
            int checkX = x + dx[direction];
            int checkY = y + dy[direction];

            if (IsTileEmpty(checkX, checkY))
            {
                newX = checkX;
                newY = checkY;
                return true;
            }
        }

        newX = x;
        newY = y;
        return false;
    }


    public void RemoveDead()
    {
        for (int i = _organisms.Count - 1; i >= 0; i--)
        {
            if (!_organisms[i].IsAlive())
            {
                _organisms.RemoveAt(i);
            }
        }
    }


    public void Tick()
    {
        _turn++;
        foreach (Organism organism in GetOrganisms())
            {
                if (organism.IsAlive())
                {
                    organism.Act(this);
                }
            }
        RemoveDead();
    }
}