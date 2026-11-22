class Goals
{
    private List<BaseGoal> _goals;
    private string _fileName;
    private int _totalScore;

    public Goals()
    {
        _goals = new List<BaseGoal>();
        _fileName = "";
        _totalScore = 0;
    }

    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayScore()
    {
        Console.WriteLine($"You have {_totalScore} points.");
    }

    public void DisplayGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("Your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            
            Console.WriteLine($"{i + 1}. {_goals[i].GetConsoleString()}");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals to record yet.");
            return;
        }

        DisplayGoals();
        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("That isn't one of your goals.");
            return;
        }

        
        int points = _goals[choice - 1].RecordEvent();

        if (points == 0)
        {
            Console.WriteLine("No points earned (that goal is already complete).");
        }
        else if (points < 0)
        {
            _totalScore += points;
            Console.WriteLine($"Oh no! You lost {-points} points. Tomorrow is a new day!");
        }
        else
        {
            _totalScore += points;
            Console.WriteLine($"Congratulations! You earned {points} points!");
        }
    }

    public void SaveGoals()
    {
        _fileName = ObtainFileName("What is the filename to save to? ");

        try
        {
            using (StreamWriter writer = new StreamWriter(_fileName))
            {
                writer.WriteLine(_totalScore);
                foreach (BaseGoal goal in _goals)
                {
                    writer.WriteLine(goal.GetFileSystemString());
                }
            }
            Console.WriteLine($"Saved {_goals.Count} goals to {_fileName}.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Could not save: {e.Message}");
        }
    }

    public void LoadGoals()
    {
        _fileName = ObtainFileName("What is the filename to load from? ");

        if (!File.Exists(_fileName))
        {
            Console.WriteLine("That file doesn't exist.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(_fileName);

            
            int score = int.Parse(lines[0]);
            List<BaseGoal> loaded = new List<BaseGoal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "")
                {
                    continue;
                }

                string[] parts = lines[i].Split('|');
                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                bool complete = bool.Parse(parts[4]);

                if (type == "SimpleGoal")
                {
                    loaded.Add(new SimpleGoal(name, description, points, complete));
                }
                else if (type == "EternalGoal")
                {
                    loaded.Add(new EternalGoal(name, description, points, complete, int.Parse(parts[5])));
                }
                else if (type == "NegativeGoal")
                {
                    loaded.Add(new NegativeGoal(name, description, points, complete, int.Parse(parts[5])));
                }
                else if (type == "CheckListGoal")
                {
                    loaded.Add(new CheckListGoal(name, description, points, complete,
                        int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7])));
                }
                else
                {
                    throw new FormatException($"Unknown goal type '{type}' on line {i + 1}.");
                }
            }

            _totalScore = score;
            _goals = loaded;
            Console.WriteLine($"Loaded {_goals.Count} goals.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Could not load that file: {e.Message}");
        }
    }

    private string ObtainFileName(string prompt)
    {
        string name = "";
        while (name.Trim() == "")
        {
            Console.Write(prompt);
            name = Console.ReadLine() ?? "";
        }
        return name.Trim();
    }
}
