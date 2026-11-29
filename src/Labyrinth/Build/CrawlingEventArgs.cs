using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Labyrinth.Crawl   ;

namespace Labyrinth.Build
{
    public class CrawlingEventArgs(int x, int y, Direction direction) : EventArgs
    {
        public int X { get; } = x;
        public int Y { get; } = y;
        public Direction Direction { get; } = direction;
    }
}