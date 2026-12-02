namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameTitles =
        {
            "Slay the Spire 2",
            "Elden Ring",
            "Risk of Rain 2",
            "Ufo 50",
            "Outer Wilds"
        };

        int[] minutesPlayed =
        {
            47220,
            36000,
            15000,
            6000,
            3000
        };

        for (int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine($"Tu as joué à {gameTitles[i]} pendant {minutesPlayed[i]} minutes.");
        }
    }
}