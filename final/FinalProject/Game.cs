public class Game
{
    private World _world;
    private Renderer _renderer;
    private Statistics _stats;
    private List<WorldEvent> _events;
    private bool _isRunning;
    private int _targetTurns;
    private string _lastMessage;


    public Game()
    {
        _world = new World(30, 15);
        _renderer = new Renderer();
        _stats = new Statistics();
        _events = new List<WorldEvent>();
        _events.Add(new Drought());
        _events.Add(new Plague());
        _events.Add(new Bloom());
        _isRunning = true;
        _targetTurns = 100;
        _lastMessage = $"Goal: keep plants, herbivores and predators all alive for {_targetTurns} turns.";

        SetupWorld();
        _stats.Record(_world);
    }


    public void Run()
    {
        while (_isRunning)
        {
            _renderer.DrawWorld(_world);
            _renderer.DrawStats(_stats);
            _renderer.ShowMessage(_lastMessage);
            _renderer.DrawMenu();

            string choice = ReadInput();
            _lastMessage = "";
            HandleChoice(choice);
        }
    }


    private void SetupWorld()
    {
        SpawnRandom("plant", 50);
        SpawnRandom("herbivore", 15);
        SpawnRandom("predator", 3);
    }


    private void SpawnRandom(string type, int count)
    {
        int added = 0;
        int attempts = 0;

        while (added < count && attempts < count * 20)
        {
            attempts++;
            int x = _world.GetRandom().Next(_world.GetWidth());
            int y = _world.GetRandom().Next(_world.GetHeight());

            if (_world.AddOrganism(CreateOrganism(type, x, y)))
            {
                added++;
            }
        }
    }


    private Organism CreateOrganism(string type, int x, int y)
    {
        if (type == "plant")
        {
            return new Plant(x, y);
        }
        else if (type == "herbivore")
        {
            return new Herbivore(x, y);
        }
        else
        {
            return new Predator(x, y);
        }
    }


    private void HandleChoice(string choice)
    {
        switch (choice)
        {
            case "1":
                AdvanceTurns(1);
                break;
            case "2":
                AdvanceTurns(10);
                break;
            case "3":
                AddCreature();
                break;
            case "4":
                TriggerEvent();
                break;
            case "5":
                InspectTile();
                break;
            case "q":
                _isRunning = false;
                break;
            default:
                _lastMessage = "That is not a menu option.";
                break;
        }
    }


    private void AdvanceTurns(int count)
    {
        for (int i = 0; i < count; i++)
        {
            _world.Tick();
            TriggerRandomEvent();
            _stats.Record(_world);

            if (_world.GetTurn() >= _targetTurns)
            {
                break;
            }
        }

        if (CheckGameOver())
        {
            EndGame();
        }
    }


    private void TriggerRandomEvent()
    {
        if (_world.GetRandom().Next(100) < 2)
        {
            WorldEvent worldEvent = _events[_world.GetRandom().Next(_events.Count)];
            worldEvent.Apply(_world);
            _world.RemoveDead();
            _lastMessage = $"Turn {_world.GetTurn()}: {worldEvent.GetDescription()}";
        }
    }


    private void AddCreature()
    {
        _renderer.ShowMessage("Which creature? 1) Plant  2) Herbivore  3) Predator");
        string typeChoice = ReadInput();
        string type;

        if (typeChoice == "1")
        {
            type = "plant";
        }
        else if (typeChoice == "2")
        {
            type = "herbivore";
        }
        else if (typeChoice == "3")
        {
            type = "predator";
        }
        else
        {
            _lastMessage = "That is not a creature option.";
            return;
        }

        int x;
        int y;
        if (!ReadCoordinates(out x, out y))
        {
            return;
        }

        Organism organism = CreateOrganism(type, x, y);
        if (_world.AddOrganism(organism))
        {
            _stats.Record(_world);
            _lastMessage = $"Added a {organism.GetName()} at ({x}, {y}).";
        }
        else
        {
            _lastMessage = "That spot is already taken.";
        }
    }


    private void TriggerEvent()
    {
        _renderer.ShowMessage("Which event?");
        for (int i = 0; i < _events.Count; i++)
        {
            _renderer.ShowMessage($"{i + 1}) {_events[i].GetName()}");
        }

        int index;
        string choice = ReadInput();
        if (!int.TryParse(choice, out index) || index < 1 || index > _events.Count)
        {
            _lastMessage = "That is not an event option.";
            return;
        }

        WorldEvent worldEvent = _events[index - 1];
        worldEvent.Apply(_world);
        _world.RemoveDead();
        _stats.Record(_world);
        _lastMessage = worldEvent.GetDescription();
    }


    private void InspectTile()
    {
        int x;
        int y;
        if (!ReadCoordinates(out x, out y))
        {
            return;
        }

        Organism organism = _world.GetOrganismAt(x, y);
        if (organism == null)
        {
            _lastMessage = $"Nothing is at ({x}, {y}).";
        }
        else
        {
            _renderer.DrawInspect(organism);
            ReadInput();
        }
    }


    private bool ReadCoordinates(out int x, out int y)
    {
        x = 0;
        y = 0;

        _renderer.ShowMessage($"Enter x (column, 0 to {_world.GetWidth() - 1}):");
        string xText = ReadInput();
        _renderer.ShowMessage($"Enter y (row, 0 to {_world.GetHeight() - 1}):");
        string yText = ReadInput();

        if (!int.TryParse(xText, out x) || !int.TryParse(yText, out y))
        {
            _lastMessage = "Coordinates must be whole numbers.";
            return false;
        }

        if (!_world.IsInBounds(x, y))
        {
            _lastMessage = "Those coordinates are off the grid.";
            return false;
        }

        return true;
    }


    private string ReadInput()
    {
        string input = Console.ReadLine();
        if (input == null)
        {
            return "q";
        }
        return input.Trim().ToLower();
    }


    private bool CheckGameOver()
    {
        return _world.GetTurn() >= _targetTurns || _world.GetOrganismCount() == 0;
    }


    private void EndGame()
    {
        _renderer.DrawWorld(_world);
        _renderer.DrawStats(_stats);

        if (_stats.AllSpeciesAlive() && _world.GetTurn() >= _targetTurns)
        {
            _renderer.ShowMessage("You did it! All three species survived.");
        }
        else
        {
            _renderer.ShowMessage("Game over. Not every species made it.");
        }

        _renderer.ShowMessage($"Final score: {_stats.CalculateScore()}");
        _isRunning = false;
    }
}