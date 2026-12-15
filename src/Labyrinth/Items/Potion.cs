namespace Labyrinth.Items
{
    /// <summary>
    /// A consumable potion with various effects.
    /// </summary>
    public class Potion : ICollectable
    {
        /// <summary>
        /// Creates a potion.
        /// </summary>
        /// <param name="kind">Kind of potion.</param>
        /// <param name="power">Power of the potion, between 1 and 10.</param>
        /// <param name="doses">Number of doses, at least 1.</param>
        /// <exception cref="ArgumentException">Power is out of [1, 10] or there is no dose.</exception>
        public Potion(PotionKind kind, int power, int doses)
        {
            if (power < 1 || power > 10)
            {
                throw new ArgumentException("Power must be between 1 and 10.", nameof(power));
            }
            if (doses < 1)
            {
                throw new ArgumentException("A potion must have at least one dose.", nameof(doses));
            }

            Kind = kind;
            Power = power;
            Doses = doses;
        }

        /// <summary>
        /// Gets the kind of potion.
        /// </summary>
        public PotionKind Kind { get; }

        /// <summary>
        /// Gets the power of the potion, between 1 and 10.
        /// </summary>
        public int Power { get; }

        /// <summary>
        /// Gets or sets the number of remaining doses.
        /// </summary>
        /// <exception cref="ArgumentException">The value is negative.</exception>
        public int Doses
        {
            get => _doses;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Doses cannot be negative.", nameof(value));
                }
                _doses = value;
            }
        }

        /// <summary>
        /// True only for poison.
        /// </summary>
        public bool IsHarmful => Kind == PotionKind.Poison;

        /// <summary>
        /// Drinks one dose of the potion.
        /// </summary>
        /// <exception cref="InvalidOperationException">No dose left.</exception>
        public void Drink()
        {
            if (Doses == 0)
            {
                throw new InvalidOperationException("No doses left in the potion.");
            }
            Doses--;
        }

        /// <summary>
        /// A readable description, e.g. "Potion Healing (power 5, 2 doses)".
        /// </summary>
        public override string ToString() => $"Potion {Kind} (power {Power}, {Doses} doses)";

        private int _doses;
    }
}