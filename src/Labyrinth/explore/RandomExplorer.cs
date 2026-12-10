using Labyrinth.Crawl;
using Labyrinth.Tiles;  
using Labyrinth.Items;

using Labyrinth.Build;

namespace Labyrinth.explore
{
    public class RandomExplorer(ICrawler crawler, Random random)
    {
        private ICrawler _crawler = crawler;
        private Random _random = random;

        public event EventHandler<CrawlingEventArgs>? PositionChanged;
        public event EventHandler<CrawlingEventArgs>? DirectionChanged;

        private void Raise(EventHandler<CrawlingEventArgs>? handler) =>
            handler?.Invoke(this, new CrawlingEventArgs(
                _crawler.X,
                _crawler.Y,
                (Direction)_crawler.Direction.Clone()));

        public bool GetOut(int maxMoves)
        {
            for(int i = 0; i < maxMoves; i++)
            {
                // check if the crawler turn or not
                int n = _random.Next(3); // 0: turn left, 1: turn right, 2: go straight
                if(_crawler.FacingTile is Wall)
                {
                   n = _random.Next(2); // if the crawler is facing a wall, it can only turn left or right
                }
                switch(n)
                {
                    case 0:
                        _crawler.Direction.TurnLeft();
                        Raise(DirectionChanged);
                        break;
                    case 1:
                        _crawler.Direction.TurnRight();
                        Raise(DirectionChanged);
                        break;
                    default:
                        break;
                }

                // then we walk
                try
                {
                    Inventory inventory = _crawler.Walk();
                    Raise(PositionChanged);

                    // We take the key if one is present in the inventory
                    if (inventory.HasItems && !crawler.Inventory.HasItems)
                    {
                        _crawler.Inventory.MoveItemFrom(inventory);
                    }
                    {
                        _crawler.Inventory.MoveItemFrom(inventory);
                    }
                }
                catch (InvalidOperationException)
                {
                    // if the crawler cannot walk, we just continue to the next iteration
                    continue;
                }

                // check if we finally get out
                if (_crawler.FacingTile is Outside)
                {
                    return true;
                }

            }


            return false;
        }
    }
}