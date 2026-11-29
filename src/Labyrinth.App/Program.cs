using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.explore;

var laby = new Labyrinth.Labyrinth(new AsciiParser("""
    +--+--------+
    |  /        |
    |  +--+--+  |
    |     |k    |
    +--+  |  +--+
       |k |  x  |
    +  +-------/|
    |           |
    +-----------+
    """));

// 1. Afficher le labyrinthe en haut à gauche de la console
Console.Clear();
Console.CursorVisible = false;
string[] map = laby.ToString().Split(Environment.NewLine);
Console.Write(laby.ToString());

// 2. Créer le crawler et l'explorateur
var crawler = laby.NewCrawler();
var explorer = new RandomExplorer(crawler, Random.Shared);

// Position actuellement dessinée, pour pouvoir l'effacer au prochain pas
int lastX = crawler.X;
int lastY = crawler.Y;
DrawExplorer(lastX, lastY, crawler.Direction);

// 3. S'abonner aux événements
explorer.PositionChanged += (sender, e) =>
{
    // Effacer l'ancienne position en remettant le caractère d'origine du plan
    Console.SetCursorPosition(lastX, lastY);
    Console.Write(map[lastY][lastX]);

    DrawExplorer(e.X, e.Y, e.Direction);
    (lastX, lastY) = (e.X, e.Y);
};

explorer.DirectionChanged += (sender, e) =>
{
    DrawExplorer(e.X, e.Y, e.Direction);
};

// 4. Lancer l'exploration
bool isOut = explorer.GetOut(1000);

// Écrire le résultat sous le labyrinthe
Console.SetCursorPosition(0, map.Length);
Console.CursorVisible = true;
Console.WriteLine(isOut ? "Sortie trouvée !" : "Pas de sortie trouvée.");

static void DrawExplorer(int x, int y, Direction direction)
{
    Console.SetCursorPosition(x, y);
    Console.Write(ArrowFor(direction));
    Thread.Sleep(50);   // ralentir pour voir l'animation
}

static char ArrowFor(Direction direction) => (direction.DeltaX, direction.DeltaY) switch
{
    (0, -1) => '^',
    (1, 0) => '>',
    (0, 1) => 'v',
    (-1, 0) => '<',
    _ => '?'
};