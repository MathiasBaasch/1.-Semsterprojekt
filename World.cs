/* World class for modeling the entire in-game world TEST 3
 */


class World
{
    Space entry;

    public World()
    {


          // Main road
        Space entry = new Space("Landsbyen");


        // rooms from the main road
        Space sidevejen = new Space("Sidevejen");
        Space markedsplads = new Space("Markedspladsen");
        Space skole = new Space("Skolen");
        Space hospital = new Space("Hospitalet");
        Space bank = new Space("Banken");
        Space rådhus = new Space("Rådhuset");
        Space politistation = new Space("Politistationen");

        // rooms for the theme "Fattigdom"
        Space hjørnet = new Space("Det skumle hjørne");
        Space skraldespand = new Space("Skraldespanden");
        Space skraldeposen = new Space("Ved skraldeposen");
        Space hunden = new Space("Den sultne hund");
        Space elskabet = new Space("Det ødelagdte elskab");



// Old rooms for reference
        Space corridor = new Space("Corridor");
        Space cave = new Space("Cave");
        Space pit = new Space("Darkest Pit");
        Space outside = new Space("Outside");
        Space library = new Space("Library");
        Space basement = new Space("Basement");
        Space inside = new Space("Inside");
        Space kitchen = new Space("Kitchen");
        Space desert = new Space("Desert");
        Space desertp = new Space("Desert pit");
        Space toilet = new Space("Toilet");
        Space storageroom = new Space("Storage Room");
        Space seacretroom = new Space("Seacret Room");
        Space vurdering = new Space("Vurdering"); 


         //Edges from main road
        entry.AddEdge("sidevejen", sidevejen);
        entry.AddEdge("markedsplads", markedsplads);
        entry.AddEdge("skole", skole);
        entry.AddEdge("hospital", hospital);
        entry.AddEdge("bank", bank);
        entry.AddEdge("rådhus", rådhus);
        entry.AddEdge("politistation", politistation);


        // edges from sidevejen
        sidevejen.AddEdge("hjørnet", hjørnet);
        sidevejen.AddEdge("skraldeposen", skraldeposen);
        sidevejen.AddEdge("skraldespand", skraldespand);
        sidevejen.AddEdge("hunden", hunden);
        sidevejen.AddEdge("elskabet", elskabet);
      
        //Old edges for refference
        
        entry.AddEdge("door", corridor);
        corridor.AddEdge("door", cave);
        cave.AddEdge("door", pit);
        pit.AddEdge("door", outside);
        outside.AddEdge("door", library);
        library.AddEdge("door", basement);
        basement.AddEdge("door", inside);
        inside.AddEdge("door", kitchen);
        kitchen.AddEdge("door", desert);
        desert.AddEdge("door", desertp);
        desertp.AddEdge("door", toilet);
        toilet.AddEdge("door", storageroom);
        storageroom.AddEdge("door", seacretroom);
        seacretroom.AddEdge("door", vurdering);
        

        /// ADded questions, paramters is (Order, QUestion, answers, correct answer, questionNumber)
        entry.AddQuestion(new Questions(1, "INFORMATIONEN \nOmkring 700 millioner mennesker lever stadig under ekstrem fattigdom, \nhvor de lever for under 2.15 dollars om dagen. \nHvad er ekstrem fattigdom?", new[] { "Man lever for under 15 kroner om dagen.", "Man lever for under 50 kroner om dagen." }, 0,1));
        entry.AddQuestion(new Questions(1, "INFORMATIONEN \nFN’s Verdensmål 1 handler om at afskaffe al fattigdom inden 2030. \nHvad er en vigtig måde at mindske fattigdom på?", new[] { "Give bedre adgang til uddannelse", "Skære ned på hjælpen til de fattigste" }, 0,2));
        corridor.AddQuestion(new Questions(1, "INFORMATIONEN \nOver 800 millioner mennesker verden over går sultne i seng hver dag. \nHvad er den største grund til, at mange stadig sulter?", new[] { "Der er ikke nok mad i verden", "Mad fordelingen er meget ulige, nogle har for meget, andre har for lidt." }, 1,3));
        cave.AddQuestion(new Questions(1, "INFORMATIONEN \nMange familier bruger over halvdelen af deres indkomst på mad. \nHvad sker der, hvis madpriserne stiger kraftigt?", new[] { "Fattige familier får råd til flere ting", "De får endnu sværere ved at købe mad" }, 1,4));
        pit.AddQuestion(new Questions(1, "INFORMATIONEN \nMange familier bruger over halvdelen af deres indkomst på mad. \nHvorfor hjælper uddannelse mod fattigdom?", new[] { "Fordi man får bedre jobmuligheder og viden", "Fordi man ikke skal arbejde i skolen" }, 0,5));
        outside.AddQuestion(new Questions(1, "INFORMATIONEN \nEn pakke bind kan koste lige så meget som en hel dagsløn. \nHvad betyder det for piger i fattige familier?", new[] { "De kan købe bind uden problemer", "De må bruge klude, blade eller papir i stedet" }, 1,6));
        library.AddQuestion(new Questions(1, "INFORMATIONEN \nHvert år går omkring ⅓ af al mad i verden tabt eller smidt ud. \nHvad kunne mindske madspild mest?", new[] { "Købe mere mad end man har brug for", "Planlægge indkøb og opbevare mad bedre." }, 1,7));
        basement.AddQuestion(new Questions(1, "INFORMATIONEN \nI nogle fattige lande dør mange børn tidligt pga sygdom og sult. \nHvordan påvirker det forældrenes valg?", new[] { "De får ofte flere børn som “sikkerhed”", "De vælger at få færre børn" }, 0,8));
        inside.AddQuestion(new Questions(1, "INFORMATIONEN \nI Danmark lever mennesker ikke under fattigdomsgrænsen (1,90 USD om dagen). Dette skyldes bl.a Danmarks social sikkerhedsnet. \nHvordan er Danmarks sociale sikkerhedsnet bygget op, og hvordan fjernes fattigdomsgrænsen?", new[] { "Danmark velfærdssystem er bygget således at der er velprøvet krise-håndteringssystemer.", "Gennem fonder og privat invenstering kan det nogenlunde lykkes at løfte den lavindkomstgruppe til over grænsen." }, 0,9));
        kitchen.AddQuestion(new Questions(1, "INFORMATIONEN \nMange børn i fattige lande arbejder is tedet for at gå i skole. Hvorfor er børnearbejde et problem?", new[] { "Fordi børn går glip af uddannelse og fremtidige jobmuligheder", "Fordi børn får mindre fritid" }, 0,10));
        desert.AddQuestion(new Questions(1, "INFORMATIONEN \nMange fattige familier bor i områder uden adgang til rent drikkevand?", new[] { "Fordi det mindsker sygdomme og tid brugt på at hente vand", "Fordi det gør vand dyrere og sværere at få fat i" }, 1,11));
        desertp.AddQuestion(new Questions(1, "INFORMATIONEN \nHvad betyder det for fattigdommen i samfundet?", new[] { "Flere familier får lavere indkomst og samt dårligere levevilkår", "Har ikke en betydning for fattigdommen" }, 0,12));
        
        toilet.AddQuestion(new Questions(1, "INFORMATIONEN \nMikrolån giver små beløb til folk der vil starte en lille virksomhed. \nHvad er formålet med mikrolån?", new[] { "At hjælpe folk til at skabe deres egen indkomst", "At gøre folk afhængige af store banker" }, 0,13));
        storageroom.AddQuestion(new Questions(1, "INFORMATIONEN \nEn pakke bind kan koste lige så meget som en hel dagsløn. \nHvad betyder det for piger i fattige familier?", new[] { "De kan købe bind uden problemer", "De må bruge klude, blade eller papir i stedet." }, 1,14));
        seacretroom.AddQuestion(new Questions(1, "INFORMATIONEN \nI mange lande har kvinder sværere ved at få arbejde end mænd.  \nHvad betyder det for fattigdommen i samfundet?", new[] { "Flere familier får lavere indkomst og samt dårligere levevilkår", "Har ikke en betydning for fattigdommen" }, 0,15));




        this.entry = entry;
    }
    public Space GetEntry()
    {
        return entry;
    }

}

