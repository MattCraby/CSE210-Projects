class SimpleGoal : BaseGoal
{
    
    public SimpleGoal(string name, string description, int points, bool complete)
        : base(name, description, points, complete, "SimpleGoal")
    {
    }

    // Creating a new goal
    public SimpleGoal() : base("SimpleGoal")
    {
    }

    public override int RecordEvent()
    {
        
        if (IsComplete())
        {
            return 0;
        }
        return MarkComplete();
    }
}