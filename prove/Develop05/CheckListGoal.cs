class CheckListGoal : BaseGoal
{
    private int _numberOfCompletions;
    private int _maxGoals;
    private int _bonusPoints;

    // Loading from a file
    public CheckListGoal(string name, string description, int points, bool complete, int completions, int max, int bonus)
        : base(name, description, points, complete, "CheckListGoal")
    {
        _numberOfCompletions = completions;
        _maxGoals = max;
        _bonusPoints = bonus;
    }

    
    public CheckListGoal() : base("CheckListGoal")
    {
        _numberOfCompletions = 0;
        ObtainMaxGoal();
        ObtainBonusPoints();
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _numberOfCompletions++;
        int earned = GetPoints();

        if (_numberOfCompletions >= _maxGoals)
        {
            MarkComplete();
            earned += _bonusPoints;
            Console.WriteLine($"Checklist finished! Bonus of {_bonusPoints} points!");
        }

        return earned;
    }

    public override string GetConsoleString()
    {
        return base.GetConsoleString() + $" | Completed {_numberOfCompletions}/{_maxGoals} times (bonus: {_bonusPoints})";
    }

    public override string GetFileSystemString()
    {
        return base.GetFileSystemString() + $"|{_numberOfCompletions}|{_maxGoals}|{_bonusPoints}";
    }

    private void ObtainMaxGoal()
    {
        _maxGoals = ReadInt("How many times must this goal be completed? ");
    }

    private void ObtainBonusPoints()
    {
        _bonusPoints = ReadInt("How many bonus points for finishing the checklist? ");
    }
}