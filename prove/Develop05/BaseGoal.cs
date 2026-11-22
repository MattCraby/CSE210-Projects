using System;

abstract class BaseGoal
{
    private string _name;
    private string _description;
    private int _points;
    private bool _complete;
    private string _goaltype;

    
    public BaseGoal(string name, string description, int points, bool complete, string goalType)
    {
        _name = name;
        _description = description;
        _points = points;
        _complete = complete;
        _goaltype = goalType;
    }

    
    public BaseGoal(string goalType)
    {
        SetGoalName();
        SetGoalDescription();
        SetGoalPoints();
        _complete = false;
        _goaltype = goalType;
    }

    private void SetGoalName()
    {
        Console.Write("Please enter the name of your goal: ");
        _name = Console.ReadLine() ?? "";
    }

    private void SetGoalDescription()
    {
        Console.Write("Please enter the description of your goal: ");
        _description = Console.ReadLine() ?? "";
    }

    private void SetGoalPoints()
    {
        _points = ReadInt($"Please enter the number of points for your {_name} goal: ");
    }

    
    protected static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a whole number (0 or more).");
        }
    }

    
    protected int GetPoints()
    {
        return _points;
    }

    protected bool IsComplete()
    {
        return _complete;
    }

    protected int MarkComplete()
    {
        _complete = true;
        return _points;
    }

    public virtual string GetConsoleString()
    {
        string completeString = " ";
        if (_complete)
        {
            completeString = "X";
        }
        return $"{_goaltype} Goal name: [{completeString}] {_name} Goal description: {_description} Points: {_points}";
    }

    
    public virtual string GetFileSystemString()
    {
        return $"{_goaltype}|{_name}|{_description}|{_points}|{_complete}";
    }

    public abstract int RecordEvent();
}

