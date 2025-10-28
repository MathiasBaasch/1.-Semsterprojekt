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
  
  public virtual Path FollowEdge (string direction) {
    return edges[direction];
  }
}

