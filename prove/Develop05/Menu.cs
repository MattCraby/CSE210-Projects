class Menu
{
    public int DisplayMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Menu Options:");
        Console.WriteLine("  1. Create New Goal");
        Console.WriteLine("  2. List Goals");
        Console.WriteLine("  3. Save Goals");
        Console.WriteLine("  4. Load Goals");
        Console.WriteLine("  5. Record Event");
        Console.WriteLine("  6. Quit");
        return ReadChoice("Select a choice from the menu: ", 6);
    }

    public int DisplayCreateGoalMenu()
    {
        Console.WriteLine();
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit: lose points each slip)");
        return ReadChoice("Which type of goal would you like to create? ", 4);
    }

    
    private int ReadChoice(string prompt, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= max)
            {
                return choice;
            }
            Console.WriteLine($"Please enter a number from 1 to {max}.");
        }
    }
}