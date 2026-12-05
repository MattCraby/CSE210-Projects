using System;

public class Program
{
static void Main(string[] args)
{
    World world = new World(20, 10);
    Renderer renderer = new Renderer();

    world.AddOrganism(new Plant(5, 5));
    world.AddOrganism(new Plant(14, 3));

    for (int i = 0; i < 20; i++)
    {
        world.Tick();
        renderer.DrawWorld(world);
    }
}
}