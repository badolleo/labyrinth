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
                // check if we get out
                if (_crawler.FacingTile is Outside)
                {
                    return true;
                }

                Turn();

                if (_crawler.FacingTile is Door door && door.IsLocked)
                {
                    TryAllKeys(door);
                }

                TryWalk();
            }

            return _crawler.FacingTile is Outside;
        }

        private void Turn()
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
        }

        /// <summary>
        /// Tries each collected key once, until the door opens.
        /// A wrong key goes back to the end of the inventory, so the next try uses the next key.
        /// </summary>
        private void TryAllKeys(Door door)
        {
            int keyCount = _crawler.Inventory.NbItems;

            for (int i = 0; i < keyCount && door.IsLocked; i++)
            {
                door.Open(_crawler.Inventory);
            }
        }

        private void TryWalk()
        {
            Inventory inventory;
            try
            {
                inventory = _crawler.Walk();
            }
            catch (InvalidOperationException)
            {
                return; // wall, outside or door still locked: stay in place
            }

            Raise(PositionChanged);
            CollectAll(inventory);
        }

        private void CollectAll(Inventory from)
        {
            while (from.HasItems)
            {
                _crawler.Inventory.MoveItemFrom(from);
            }
        }
    }
}