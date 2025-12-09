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
        // Creates intances of the Space  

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


        // rooms for the theme "Sult"
        Space kassen = new Space("Kassen");
        Space køleskab = new Space("Køleskabet");

        // Romms for the theme "Uddanelse"
        Space tavle = new Space("Tavlen");
        Space toilet = new Space("Toilettet");


        //Rooms for the theme "Sundhed"

        Space depot = new Space("Depotet");
        Space kantine = new Space("Kantinen");
        Space fødestue = new Space("Fødestuen");

        //Rooms for the theme "Økonomi"

        Space mødelokale = new Space("Mødelokalet");

        //Rooms for the theme "Ligestilling"

        Space kontoret = new Space("Kontoret");
        Space bestyrelsen = new Space("Bestyrelsen");

        // Rooms for the theme "kriminalitet"

        Space cellen = new Space("Cellen");
        Space omklædningsrum = new Space("Omklædningsrummet");



         //Edges from main road
        entry.AddEdge("sidevejen", sidevejen);
        entry.AddEdge("markedsplads", markedsplads);
        entry.AddEdge("skole", skole);
        entry.AddEdge("hospital", hospital);
        entry.AddEdge("bank", bank);
        entry.AddEdge("rådhus", rådhus);
        entry.AddEdge("politistation", politistation);

        //Back to main road
        sidevejen.AddEdge("tilbage", entry);
        markedsplads.AddEdge("tilbage", entry);
        skole.AddEdge("tilbage", entry);
        hospital.AddEdge("tilbage", entry);
        bank.AddEdge("tilbage", entry);
        rådhus.AddEdge("tilbage", entry);
        politistation.AddEdge("tilbage", entry);


        // edges from sidevejen
        sidevejen.AddEdge("hjørnet", hjørnet);
        sidevejen.AddEdge("skraldeposen", skraldeposen);
        sidevejen.AddEdge("skraldespand", skraldespand);
        sidevejen.AddEdge("hunden", hunden);
        sidevejen.AddEdge("elskabet", elskabet);

        //Back to main road

        hjørnet.AddEdge("tilbage", sidevejen);
        skraldeposen.AddEdge("tilbage", sidevejen);
        skraldespand.AddEdge("tilbage", sidevejen);
        hunden.AddEdge("tilbage", sidevejen);
        elskabet.AddEdge("tilbage", sidevejen);

        // edges from markedsplads
        markedsplads.AddEdge("kassen", kassen);
        markedsplads.AddEdge("køleskab", køleskab);

        //Back to main road
        kassen.AddEdge("tilbage", markedsplads);
        køleskab.AddEdge("tilbage", markedsplads);

        // edges from skole

        skole.AddEdge("tavle", tavle);
        skole.AddEdge("toilet", toilet);

        // Back to main raod

        tavle.AddEdge("tilbage", skole);
        toilet.AddEdge("tilbage", skole);


        // edges form hospital

        hospital.AddEdge("depot", depot);
        hospital.AddEdge("kantine", kantine);
        hospital.AddEdge("fødestue", fødestue);

        // Back to main road

        depot.AddEdge("tilbage", hospital);
        kantine.AddEdge("tilbage", hospital);
        fødestue.AddEdge("tilbage", hospital);

        // edges from bank

        bank.AddEdge("mødelokale", mødelokale);

    // Back to main road

        mødelokale.AddEdge("tilbage", bank);

        // edges from Rådhus

        rådhus.AddEdge("kontor", kontoret);
        rådhus.AddEdge("bestyrelsen", bestyrelsen);

        //Back to main road

        kontoret.AddEdge("tilbage", rådhus);
        bestyrelsen.AddEdge("tilbage", rådhus);

        // edges from politistation

        politistation.AddEdge("cellen", cellen);
        politistation.AddEdge("omklædning", omklædningsrum);

        //Back to main road

        cellen.AddEdge("tilbage", politistation);
        omklædningsrum.AddEdge("tilbage", politistation);


        /// ADded questions, paramters is (Question, answers, correct answer, questionNumber)
        hjørnet.AddQuestion(new Questions("Hvad er ekstrem fattigdom?", new[] { "Man lever for under 15 kroner om dagen.", "Man lever for under 50 kroner om dagen." }, 0,1));
        skraldespand.AddQuestion(new Questions("Hvad er en vigtig måde at mindske fattigdom på?", new[] { "Give bedre adgang til uddannelse", "Skære ned på hjælpen til de fattigste" }, 0,2));
        kassen.AddQuestion(new Questions("Hvad er den største grund til, at mange stadig sulter?", new[] { "Der er ikke nok mad i verden", "Mad fordelingen er meget ulige, nogle har for meget, andre har for lidt." }, 1,3));
        skraldeposen.AddQuestion(new Questions("Hvad sker der, hvis madpriserne stiger kraftigt?", new[] { "Fattige familier får råd til flere ting", "De får endnu sværere ved at købe mad" }, 1,4));
        tavle.AddQuestion(new Questions("Hvorfor hjælper uddannelse mod fattigdom?", new[] { "Fordi man får bedre jobmuligheder og viden", "Fordi man ikke skal arbejde i skolen" }, 0,5));
        fødestue.AddQuestion(new Questions("Hvad betyder det for piger i fattige familier?", new[] { "De kan købe bind uden problemer", "De må bruge klude, blade eller papir i stedet" }, 1,6));
        køleskab.AddQuestion(new Questions("Hvad kunne mindske madspild mest?", new[] { "Købe mere mad end man har brug for", "Planlægge indkøb og opbevare mad bedre." }, 1,7));
        depot.AddQuestion(new Questions("Hvordan påvirker det forældrenes valg?", new[] { "De får ofte flere børn som “sikkerhed”", "De vælger at få færre børn" }, 0,8));
        hunden.AddQuestion(new Questions("Hvordan er Danmarks sociale sikkerhedsnet bygget op, og hvordan fjernes fattigdomsgrænsen?", new[] { "Danmark velfærdssystem er bygget således at der er velprøvet krise-håndteringssystemer.", "Gennem fonder og privat invenstering kan det nogenlunde lykkes at løfte den lavindkomstgruppe til over grænsen." }, 0,9));
        elskabet.AddQuestion(new Questions("Hvorfor er børnearbejde et problem?", new[] { "Fordi børn går glip af uddannelse og fremtidige jobmuligheder", "Fordi børn får mindre fritid" }, 0,10));
        kantine.AddQuestion(new Questions("Hvorfor er rent drikkevand vigtigt for at bekæmpe fattigdom?", new[] { "Fordi det mindsker sygdomme og tid brugt på at hente vand", "Fordi det gør vand dyrere og sværere at få fat i" }, 1,11));
        toilet.AddQuestion(new Questions("Hvorfor er det et problem at kvinder har sværre ved at finde et arbejde end mænd?", new[] { "Flere familier får lavere indkomst og samt dårligere levevilkår", "Har ikke en betydning for fattigdommen" }, 0,12));
        mødelokale.AddQuestion(new Questions("Hvad er formålet med mikrolån?", new[] { "At hjælpe folk til at skabe deres egen indkomst", "At gøre folk afhængige af store banker" }, 0,13));
        kontoret.AddQuestion(new Questions("Kvinder har ofte mindre adgang til politiske beslutninger end mænd. \nHvordan påvirker kønsdiskrimination et lands mulighed for at udvikle sig?", new[] { "Politiske processer bliver nemmere", "Det skader samfundet fordi halvdelen af befolkning ikke kan deltage" }, 1,14));
        bestyrelsen.AddQuestion(new Questions("I mange fattige lande tjener kvinder langt mindre end mænd for det samme arbejde\nHvordan påvirker lønforskelle mellem mænd og kvinder, fattigdom i familier?", new[] { "Flere familier får lavere indkomst og samt dårligere levevilkår", "Har ikke en betydning for fattigdommen" }, 0,15));
        cellen.AddQuestion(new Questions("Hvordan kan fattigdom øge risikoen for, at unge involvere sig i kriminalitet?", new[] { "Fattigdom har ingen betydning for unges risiko for kriminalitet", "Unge søger spædning, fælleskab og penge gennem kriminalitet" }, 1,16));
        omklædningsrum.AddQuestion(new Questions("Hvad er et eksempel på kriminalitet drevet af fattigdom?", new[] { "At stjæne basale nødvendigheder som mad og hygiejneartikler", "At slå folk på gaden for sjov" }, 0,17));




        this.entry = entry;
    }
    public Space GetEntry()
    {
        return entry;
    }

}

