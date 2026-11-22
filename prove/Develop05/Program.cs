class Program
{
    static void Main(string[] args)
    {
        Goals goals = new Goals();
        Menu menu = new Menu();
        int choice = 0;

        Console.WriteLine("Welcome to Eternal Quest!");

        while (choice != 6)
        {
            Console.WriteLine();
            goals.DisplayScore();
            choice = menu.DisplayMenu();

            switch (choice)
            {
                case 1:
                    CreateGoal(goals, menu);
                    break;
                case 2:
                    goals.DisplayGoals();
                    break;
                case 3:
                    goals.SaveGoals();
                    break;
                case 4:
                    goals.LoadGoals();
                    break;
                case 5:
                    goals.RecordEvent();
                    break;
                case 6:
                    Console.WriteLine("Goodbye, and keep questing!");
                    break;
            }
        }
    }

    static void CreateGoal(Goals goals, Menu menu)
    {
        int type = menu.DisplayCreateGoalMenu();

        switch (type)
        {
            case 1:
                goals.AddGoal(new SimpleGoal());
                break;
            case 2:
                goals.AddGoal(new EternalGoal());
                break;
            case 3:
                goals.AddGoal(new CheckListGoal());
                break;
            case 4:
                goals.AddGoal(new NegativeGoal());
                break;
        }
    }
}