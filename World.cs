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


    /// Spørgsmål simulation 
    entry.AddQuestion(new Questions(1, "Omkring 700 millioner mennesker lever stadig under ekstrem fattigdom, \nhvor de lever for under 2.15 dollars om dagen. \n\nHvad er ekstrem fattigdom?", new[] { "Man lever for under 15 kroner om dagen.", "Man lever for under 50 kroner om dagen."},  0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    entry.AddQuestion(new Questions(1, "Spørgsmål 2 tekst", new[] { "Svar 1", "Svar 2", "Svar 3" }, 2, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    corridor.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new[] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    cave.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    pit.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    outside.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    library.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    basement.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    inside.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    kitchen.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));
    desert.AddQuestion(new Questions(1, "Spørgsmål 1 tekst", new [] { "Svar 1", "Svar 2", "Svar 3" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål));


    this.entry = entry;
  }
  
  public Space GetEntry () {
    return entry;
  }
}

