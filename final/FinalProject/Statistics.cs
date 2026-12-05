public class Statistics
{
    private List<int> _plantHistory;
    private List<int> _herbivoreHistory;
    private List<int> _predatorHistory;
    private int _turnsSurvived;
    private int _lastTurnRecorded;


    public Statistics()
    {
        _plantHistory = new List<int>();
        _herbivoreHistory = new List<int>();
        _predatorHistory = new List<int>();
        _turnsSurvived = 0;
        _lastTurnRecorded = -1;
    }


    public void Record(World world)
    {
        int plants = 0;
        int herbivores = 0;
        int predators = 0;

        foreach (Organism organism in world.GetOrganisms())
        {
            if (organism.GetName() == "Plant")
            {
                plants++;
            }
            else if (organism.GetName() == "Herbivore")
            {
                herbivores++;
            }
            else if (organism.GetName() == "Predator")
            {
                predators++;
            }
        }

        
        if (world.GetTurn() == _lastTurnRecorded)
        {
            _plantHistory[_plantHistory.Count - 1] = plants;
            _herbivoreHistory[_herbivoreHistory.Count - 1] = herbivores;
            _predatorHistory[_predatorHistory.Count - 1] = predators;
        }
        else
        {
            _plantHistory.Add(plants);
            _herbivoreHistory.Add(herbivores);
            _predatorHistory.Add(predators);
        }

        _lastTurnRecorded = world.GetTurn();
        _turnsSurvived = world.GetTurn();
    }


    public int GetPlantCount()
    {
        return GetLatest(_plantHistory);
    }


    public int GetHerbivoreCount()
    {
        return GetLatest(_herbivoreHistory);
    }


    public int GetPredatorCount()
    {
        return GetLatest(_predatorHistory);
    }


    public bool AllSpeciesAlive()
    {
        return GetSpeciesAlive() == 3;
    }


    public int CalculateScore()
    {
        return _turnsSurvived * 10 + GetSpeciesAlive() * 100;
    }


    private int GetSpeciesAlive()
    {
        int speciesAlive = 0;

        if (GetPlantCount() > 0)
        {
            speciesAlive++;
        }
        if (GetHerbivoreCount() > 0)
        {
            speciesAlive++;
        }
        if (GetPredatorCount() > 0)
        {
            speciesAlive++;
        }

        return speciesAlive;
    }


    private int GetLatest(List<int> history)
    {
        if (history.Count == 0)
        {
            return 0;
        }
        return history[history.Count - 1];
    }
}