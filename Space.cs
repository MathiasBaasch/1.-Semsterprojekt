/* Space class for modeling spaces (rooms, caves, ...)
 */

class Space : Path {
  public Space (String name) : base(name)
  {
  }
  
  public void Welcome () {
    Console.WriteLine( Player.playername + ", you are now at " + name);
    // Metode til at kalde et spørgsmål
    Console.WriteLine("Sulten er nu på " + Levels.hunger + "% og fattigdommen er nu på " + Levels.poverty + "%");
    HashSet<string> exits = edges.Keys.ToHashSet();
    Console.WriteLine("Current exits are:");
    foreach (String exit in exits) {
      Console.WriteLine(" - "+exit);
    }
  }
  
  public void Goodbye () {
  }
  
  public override Space FollowEdge (string direction) {
    return (Space) (base.FollowEdge(direction));
  }
}
