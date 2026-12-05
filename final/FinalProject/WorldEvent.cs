public abstract class WorldEvent
{
    protected string _name;
    protected string _description;


    protected WorldEvent(string name, string description)
    {
        _name = name;
        _description = description;
    }


    public string GetName()
    {
        return _name;
    }


    public string GetDescription()
    {
        return _description;
    }


    public abstract void Apply(World world);
}