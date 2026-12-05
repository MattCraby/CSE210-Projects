public class Bloom : WorldEvent
{
    private int _extraPlants;


    public Bloom()
    : base("Bloom", "A bloom! New plants sprout across the world.")
    {
        _extraPlants = 15;
    }


    public override void Apply(World world)
    {
        int added = 0;
        int attempts = 0;

        while (added < _extraPlants && attempts < _extraPlants * 20)
        {
            attempts++;
            int x = world.GetRandom().Next(world.GetWidth());
            int y = world.GetRandom().Next(world.GetHeight());

            if (world.AddOrganism(new Plant(x, y)))
            {
                added++;
            }
        }
    }
}