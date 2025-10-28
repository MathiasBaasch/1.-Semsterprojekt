/* World class for modeling the entire in-game world TEST 3
 */

class World {
  Space entry;
  
  public World () {
    Space entry    = new Space("Entry");
    Space corridor = new Space("Corridor");
    Space cave     = new Space("Cave");
    Space pit      = new Space("Darkest Pit");
    Space outside  = new Space("Outside");
    Space library  = new Space("Library");
    Space basement = new Space("Basement");
    Space inside   = new Space("Inside");
    Space kitchen  = new Space("Kitchen");
    Space desert   = new Space("Desert");
    Space vurdering = new Space("Vurdering");
    
    entry.AddEdge("door", corridor);
    corridor.AddEdge("door", cave);
    cave.AddEdge("door", pit);
    pit.AddEdge("door", outside);
    outside.AddEdge("door", library);
    library.AddEdge("door", basement);
    basement.AddEdge("door", inside);
    inside.AddEdge("door", kitchen);
    kitchen.AddEdge("door", desert);
    desert.AddEdge("door", vurdering);

    
    this.entry = entry;
  }
  
  public Space GetEntry () {
    return entry;
  }
}

