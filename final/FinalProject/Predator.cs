public class Predator : Animal
{
    public Predator(int x, int y)
    : base("Predator", 'X', 45, x, y, 100, 1, 90, 6)
    {
        _digestPercent = 50;
    }


    protected override Organism FindFood(World world)
    {
        return FindNearest(world, "Herbivore");
    }


    protected override Organism CreateOffspring(int x, int y)
    {
        return new Predator(x, y);
    }
}