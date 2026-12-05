public class Herbivore : Animal
{
    public Herbivore(int x, int y)
    : base("Herbivore", 'h', 20, x, y, 50, 2, 40, 6)
    {
        _minFoodEnergy = 12;
    }


    protected override Organism FindFood(World world)
    {
        return FindNearest(world, "Plant");
    }


    protected override Organism CreateOffspring(int x, int y)
    {
        return new Herbivore(x, y);
    }
}