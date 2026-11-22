class NegativeGoal : BaseGoal
{
    private int _numberOfSlips;

    
    public NegativeGoal(string name, string description, int points, bool complete, int slips)
        : base(name, description, points, complete, "NegativeGoal")
    {
        _numberOfSlips = slips;
    }

    
    public NegativeGoal() : base("NegativeGoal")
    {
        _numberOfSlips = 0;
    }

    public override int RecordEvent()
    {
        
        _numberOfSlips++;
        return -GetPoints();
    }

    public override string GetConsoleString()
    {
        return base.GetConsoleString() + $" | Penalty: -{GetPoints()} each slip (slipped {_numberOfSlips} times)";
    }

    public override string GetFileSystemString()
    {
        return base.GetFileSystemString() + $"|{_numberOfSlips}";
    }
}