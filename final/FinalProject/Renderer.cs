
public class Renderer
{
    public void DrawWorld(World world)
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        for (int h = 0; h < world.GetHeight(); h++)
        {
            for (int w = 0; w < world.GetWidth(); w++)
            {
                Organism organism = world.GetOrganismAt(w, h);
                if (organism == null)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write('.');
                }
                else
                {
                    Console.ForegroundColor = GetColor(organism);
                    Console.Write(organism.GetSymbol());
                }
                Console.Write(' ');
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        Console.ResetColor();
        Console.WriteLine($"Turn: {world.GetTurn()}  Count: {world.GetOrganismCount()}");
    }


    public void DrawStats(Statistics stats)
    {
        Console.WriteLine($"Plants: {stats.GetPlantCount()}  Herbivores: {stats.GetHerbivoreCount()}  Predators: {stats.GetPredatorCount()}");
        Console.WriteLine("Legend: P = plant, h = herbivore, X = predator");
    }


    public void DrawMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1) Advance 1 turn");
        Console.WriteLine("2) Advance 10 turns");
        Console.WriteLine("3) Add a creature");
        Console.WriteLine("4) Trigger an event");
        Console.WriteLine("5) Inspect a tile");
        Console.WriteLine("Q) Quit");
        Console.Write("> ");
    }


    public void DrawInspect(Organism organism)
    {
        Console.WriteLine();
        Console.WriteLine($"{organism.GetName()} at ({organism.GetX()}, {organism.GetY()})");
        Console.WriteLine($"Energy: {organism.GetEnergy()}  Age: {organism.GetAge()}");
        Console.WriteLine("Press Enter to continue.");
    }


    public void ShowMessage(string message)
    {
        if (message != "")
        {
            Console.WriteLine(message);
        }
    }


    private ConsoleColor GetColor(Organism organism)
    {
        if (organism.GetName() == "Plant")
        {
            return ConsoleColor.Green;
        }
        else if (organism.GetName() == "Herbivore")
        {
            return ConsoleColor.Yellow;
        }
        else
        {
            return ConsoleColor.Red;
        }
    }
}