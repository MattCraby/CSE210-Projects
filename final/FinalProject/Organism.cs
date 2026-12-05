public abstract class Organism
{
    protected string _name;
    protected char _symbol;
    protected int _energy;
    protected int _age;
    protected int _x;
    protected int _y;
    protected int _maxEnergy;


    public Organism(string name, char symbol, int energy, int x, int y, int maxEnergy)
    {
        _name = name;
        _symbol = symbol;
        _energy = energy;
        _age = 0;
        _x = x;
        _y = y;
        _maxEnergy = maxEnergy;
    }


    protected void AgeUp()
    {
        _age++;
    }


    public string GetName()
    {
        return _name;
    }


    public char GetSymbol()
    {
        return _symbol;
    }


    public int GetEnergy()
    {
        return _energy;
    }


    public int GetAge()
    {
        return _age;
    }


    public int GetX()
    {
        return _x;
    }


    public int GetY()
    {
        return _y;
    }


    public bool IsAlive()
    {
        if (_energy > 0)
        return true;
        else
        return false;
    }


    public void GainEnergy(int amount)
    {
        _energy += amount;
        if (_energy > _maxEnergy)
        _energy = _maxEnergy;
    }


    public void LoseEnergy(int amount)
    {
        _energy -= amount;
    }


    public void Kill()
    {
        _energy = 0;
    }


    public void SetPosition(int x, int y)
    {
        _x = x;
        _y = y;
    }


    public abstract void Act(World world);


}