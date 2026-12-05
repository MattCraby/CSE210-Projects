public class Plague : WorldEvent
{
    private int _deathChance;


    public Plague()
    : base("Plague", "A plague sweeps through the herbivores.")
    {
        _deathChance = 30;
    }


    public override void Apply(World world)
    {
        foreach (Organism organism in world.GetOrganisms())
        {
            if (organism.GetName() == "Herbivore" && world.GetRandom().Next(100) < _deathChance)
            {
                organism.Kill();
            }
        }
    }
}