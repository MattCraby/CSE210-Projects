
public class Renderer
{
    
    public void DrawWorld(World world)
    {
       for(int h =0; h< world.GetHeight(); h++)
        {
            for(int w = 0; w < world.GetWidth(); w++)
            {
                if(world.IsTileEmpty(w,h))
                {   
                Console.Write('.');
                }
                else
                {
                    Organism organism = world.GetOrganismAt(w,h);
                    Console.Write($"{organism.GetSymbol()}");
                }
            }
            Console.WriteLine();
        } 
        Console.WriteLine($"Turn: {world.GetTurn()} Count: {world.GetOrganismCount()}");
    }
}