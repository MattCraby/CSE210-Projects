

public class Plant : Organism
{
    private int _spreadChance;


    public Plant(int x, int y)
    : base("Plant", 'P', 5, x, y, 20)
    {
        _spreadChance = 40;
    }


    public override void Act(World world)
    {
        AgeUp();
        GainEnergy(2);

        if (_energy >= 10 && world.GetRandom().Next(100) < _spreadChance)
        {
            int newX;
            int newY;
            if (world.TryGetEmptyNeighbor(_x, _y, out newX, out newY))
            {
                world.AddOrganism(new Plant(newX, newY));
                LoseEnergy(5);
            }
        }
    }
}
