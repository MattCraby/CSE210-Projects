public class Drought : WorldEvent
{
    private int _energyLoss;


    public Drought()
    : base("Drought", "A drought withers the plants.")
    {
        _energyLoss = 6;
    }


    public override void Apply(World world)
    {
        foreach (Organism organism in world.GetOrganisms())
        {
            if (organism.GetName() == "Plant")
            {
                organism.LoseEnergy(_energyLoss);
            }
        }
    }
}