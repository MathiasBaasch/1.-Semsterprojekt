/* World class for modeling the entire in-game world TEST 3
 */


class World
{
    Space entry;

    public World()
    {
        Space entry = new Space("Entry");
        Space corridor = new Space("Corridor");
        Space cave = new Space("Cave");
        Space pit = new Space("Darkest Pit");
        Space outside = new Space("Outside");
        Space library = new Space("Library");
        Space basement = new Space("Basement");
        Space inside = new Space("Inside");
        Space kitchen = new Space("Kitchen");
        Space desert = new Space("Desert");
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
        entry.AddQuestion(new Questions(1, "Omkring 700 millioner mennesker lever stadig under ekstrem fattigdom, \nhvor de lever for under 2.15 dollars om dagen. \nHvad er ekstrem fattigdom?", new[] { "Man lever for under 15 kroner om dagen.", "Man lever for under 50 kroner om dagen." }, 0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,1));
        entry.AddQuestion(new Questions(1, "FN’s Verdensmål 1 handler om at afskaffe al fattigdom inden 2030. \nHvad er en vigtig måde at mindske fattigdom på?", new[] { "Give bedre adgang til uddannelse", "Skære ned på hjælpen til de fattigste" }, 0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,2));
        corridor.AddQuestion(new Questions(1, "Over 800 millioner mennesker verden over går sultne i seng hver dag. \nHvad er den største grund til, at mange stadig sulter?", new[] { "Der er ikke nok mad i verden", "Mad fordelingen er meget ulige, nogle har for meget, andre har for lidt." }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,3));
        cave.AddQuestion(new Questions(1, "Mange familier bruger over halvdelen af deres indkomst på mad. \nHvad sker der, hvis madpriserne stiger kraftigt?", new[] { "Fattige familier får råd til flere ting", "De får endnu sværere ved at købe mad" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,4));
        pit.AddQuestion(new Questions(1, "Mange familier bruger over halvdelen af deres indkomst på mad. \nHvorfor hjælper uddannelse mod fattigdom?", new[] { "Fordi man får bedre jobmuligheder og viden", "Fordi man ikke skal arbejde i skolen" }, 0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,5));
        outside.AddQuestion(new Questions(1, "En pakke bind kan koste lige så meget som en hel dagsløn. \nHvad betyder det for piger i fattige familier?", new[] { "De kan købe bind uden problemer", "De må bruge klude, blade eller papir i stedet" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,6));
        library.AddQuestion(new Questions(1, "Hvert år går omkring ⅓ af al mad i verden tabt eller smidt ud. \nHvad kunne mindske madspild mest?", new[] { "Købe mere mad end man har brug for", "Planlægge indkøb og opbevare mad bedre." }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,7));
        basement.AddQuestion(new Questions(1, "I nogle fattige lande dør mange børn tidligt pga sygdom og sult. \nHvordan påvirker det forældrenes valg?", new[] { "De får ofte flere børn som “sikkerhed”", "De vælger at få færre børn" }, 0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,8));
        inside.AddQuestion(new Questions(1, "I Danmark lever mennesker ikke under fattigdomsgrænsen (1,90 USD om dagen). Dette skyldes bl.a Danmarks social sikkerhedsnet. \nHvordan er Danmarks sociale sikkerhedsnet bygget op, og hvordan fjernes fattigdomsgrænsen?", new[] { "Danmark velfærdssystem er bygget således at der er velprøvet krise-håndteringssystemer.", "Gennem fonder og privat invenstering kan det nogenlunde lykkes at løfte den lavindkomstgruppe til over grænsen." }, 0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,9));
        kitchen.AddQuestion(new Questions(1, "Mange børn i fattige lande arbejder is tedet for at gå i skole. Hvorfor er børnearbejde et problem?", new[] { "Fordi børn går glip af uddannelse og fremtidige jobmuligheder", "Fordi børn får mindre fritid" }, 0, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,10));
        desert.AddQuestion(new Questions(1, "Mange fattige familier bor i områder uden adgang til rent drikkevand?", new[] { "Fordi det mindsker sygdomme og tid brugt på at hente vand", "Fordi det gør vand dyrere og sværere at få fat i" }, 1, Kontinent.Afrika, GameLevel.Niveau1, ContextType.Spørgsmål,11));



        this.entry = entry;
    }
    public Space GetEntry()
    {
        return entry;
    }

}

