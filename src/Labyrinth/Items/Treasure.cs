using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Labyrinth.Items
{
    /// <summary>
    /// A valuable item collectable in the labyrinth.
    /// </summary>
    public class Treasure: ICollectable
    {
        /// <summary>
        /// Creates a treasure.
        /// </summary>
        /// <param name="name">Name of the treasure (e.g. "Ruby").</param>
        /// <param name="value">Value in gold coins, strictly positive.</param>
        /// <param name="rarity">Rarity of the treasure.</param>
        /// <exception cref="ArgumentException">The name is empty or the value is not strictly positive.</exception>
        public Treasure(string name, int value, TreasureRarity rarity)
        {
            if(name.Trim() == "")
            {
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            }
            if(value <= 0)
            {
                throw new ArgumentException("Value cannot be negative.", nameof(value));
            }

            this.Name = name;
            this.Value = value;
            this.Rarity = rarity;
        }

        /// <summary>
        /// Gets the name of the treasure.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the value of the treasure, in gold coins.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Gets the rarity of the treasure.
        /// </summary>
        ///         
        public TreasureRarity Rarity { get; }

        /// <summary>
        /// A readable description, e.g. "Treasure Ruby (Rare, 250 or)".
        /// </summary>
        public override string ToString() => $"Treasure {Name} ({Rarity}, {Value} or)";

    }
}