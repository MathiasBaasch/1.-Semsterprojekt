/* Paths class for modeling graphs
 */

class Path {
  protected string name;
  protected Dictionary<string, Path> edges = new Dictionary<string, Path>();
  
  public Path (string name) {
    this.name = name;
  }
  
  public String GetName () {
    return name;
  }
  
  public void AddEdge (string name, Path path) {
    edges.Add(name, path);
  }
  
  public virtual Path FollowEdge (string direction) 
  {
    //TryGetValue returnerer true hvis nøglen findes og sætter nextPath til den nuværende værdi
    if (edges.TryGetValue(direction, out Path nextPath))
    {
        return nextPath;
    }
    else
        {
            //retningen findes ikke, så brugeren for besked og returner den nuværende værdi så spilleren ikke kan komme videre  
            Console.WriteLine("Ivalid path, try again");
                return this;
        }
  }
}

