/* Paths class for modeling graphs
 */

class Path
{
    protected string name;
    protected Dictionary<string, Path> edges = new Dictionary<string, Path>();
    public static bool invalidGo = false;

    public Path(string name)
    {
        this.name = name;
    }

    public String GetName()
    {
        return name;
    }

    public void AddEdge(string name, Path path)
    {
        edges.Add(name, path);
    }

    public virtual Path FollowEdge(string direction)
    {
        //TryGetValue returnerer true hvis n�glen findes og s�tter nextPath til den nuv�rende v�rdi
        if (edges.TryGetValue(direction, out Path nextPath))
        {
            invalidGo = false;
            return nextPath;
        }
        else
        {
            invalidGo = true;
            //retningen findes ikke, s� brugeren for besked og returner den nuv�rende v�rdi s� spilleren ikke kan komme videre  
            Console.WriteLine("Jeg forstår ikke hvad du mener, skriv go (sted) f.eks: go sidevejen");
            return this;
        }
    }
}