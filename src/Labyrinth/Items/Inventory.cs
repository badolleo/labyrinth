namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        /// <summary>
        /// True if the inventory contains at least one item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory.
        /// </summary>
        public IEnumerable<Type> ItemTypes => _items.Select(item => item.GetType());

        /// <summary>
        /// Moves the nth item of another inventory into this one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken. The item is removed from it.</param>
        /// <param name="nth">Index of the item to take in <paramref name="from"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">No item at this index in <paramref name="from"/>.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            _items.Add(from._items[nth]);
            from._items.RemoveAt(nth);
        }

        /// <summary>
        /// Swaps the content of this inventory with another one.
        /// </summary>
        public void SwapItems(Inventory other) =>
            (_items, other._items) = (other._items, _items);

        public int NbItems => _items.Count;

        protected List<ICollectable> _items = item is null ? [] : [item];
    }
}