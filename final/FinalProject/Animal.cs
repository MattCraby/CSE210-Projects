public abstract class Animal : Organism
{
    protected int _moveCost;
    protected int _reproduceEnergy;
    protected int _visionRange;
    protected int _minFoodEnergy;
    protected int _digestPercent;


    protected Animal(string name, char symbol, int energy, int x, int y, int maxEnergy, int moveCost, int reproduceEnergy, int visionRange)
    : base(name, symbol, energy, x, y, maxEnergy)
    {
        _moveCost = moveCost;
        _reproduceEnergy = reproduceEnergy;
        _visionRange = visionRange;
        _minFoodEnergy = 1;
        _digestPercent = 100;
    }


    public override void Act(World world)
    {
        AgeUp();
        LoseEnergy(_moveCost);

        if (!IsAlive())
        {
            return;
        }

        Organism food = FindFood(world);

        if (food == null)
        {
            MoveRandomly(world);
        }
        else if (GetDistance(food) == 1)
        {
            Eat(food);
        }
        else
        {
            MoveToward(food, world);
        }

        TryReproduce(world);
    }


    protected abstract Organism FindFood(World world);


    protected abstract Organism CreateOffspring(int x, int y);


    protected Organism FindNearest(World world, string targetName)
    {
        Organism nearest = null;
        int nearestDistance = _visionRange + 1;

        foreach (Organism organism in world.GetOrganisms())
        {
            if (organism.GetName() == targetName && organism.IsAlive() && organism.GetEnergy() >= _minFoodEnergy)
            {
                int distance = GetDistance(organism);
                if (distance < nearestDistance)
                {
                    nearest = organism;
                    nearestDistance = distance;
                }
            }
        }

        return nearest;
    }


    protected int GetDistance(Organism other)
    {
        return Math.Abs(other.GetX() - _x) + Math.Abs(other.GetY() - _y);
    }


    protected void MoveRandomly(World world)
    {
        int newX;
        int newY;
        if (world.TryGetEmptyNeighbor(_x, _y, out newX, out newY))
        {
            SetPosition(newX, newY);
        }
    }


    protected void MoveToward(Organism target, World world)
    {
        int differenceX = target.GetX() - _x;
        int differenceY = target.GetY() - _y;
        int stepX = Math.Sign(differenceX);
        int stepY = Math.Sign(differenceY);

        
        if (Math.Abs(differenceX) >= Math.Abs(differenceY))
        {
            if (stepX != 0 && TryStep(world, _x + stepX, _y))
            {
                return;
            }
            if (stepY != 0 && TryStep(world, _x, _y + stepY))
            {
                return;
            }
        }
        else
        {
            if (stepY != 0 && TryStep(world, _x, _y + stepY))
            {
                return;
            }
            if (stepX != 0 && TryStep(world, _x + stepX, _y))
            {
                return;
            }
        }

        
        MoveRandomly(world);
    }


    private bool TryStep(World world, int newX, int newY)
    {
        if (world.IsTileEmpty(newX, newY))
        {
            SetPosition(newX, newY);
            return true;
        }
        return false;
    }


    protected void Eat(Organism target)
    {
        GainEnergy(target.GetEnergy() * _digestPercent / 100);
        target.Kill();
    }


    protected void TryReproduce(World world)
    {
        if (_energy < _reproduceEnergy)
        {
            return;
        }

        int newX;
        int newY;
        if (world.TryGetEmptyNeighbor(_x, _y, out newX, out newY))
        {
            world.AddOrganism(CreateOffspring(newX, newY));
            LoseEnergy(_reproduceEnergy / 2);
        }
    }
}