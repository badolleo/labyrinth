namespace Labyrinth.Items
{
    /// <summary>
    /// An offensive equipment, more or less worn out.
    /// </summary>
    public class Weapon : ICollectable
    {
        /// <summary>
        /// Creates a weapon.
        /// </summary>
        /// <param name="name">Name of the weapon (e.g. "Sword").</param>
        /// <param name="damage">Damage dealt by the weapon, zero or positive.</param>
        /// <param name="durability">Initial durability, zero or positive (zero means already broken).</param>
        /// <param name="weight">Weight in kg, strictly positive.</param>
        /// <exception cref="ArgumentException">
        /// The name is empty, the damage or durability is negative, or the weight is not strictly positive.
        /// </exception>
        public Weapon(string name, int damage, int durability, double weight)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            }
            if (damage < 0)
            {
                throw new ArgumentException("Damage cannot be negative.", nameof(damage));
            }
            if (durability < 0)
            {
                throw new ArgumentException("Durability cannot be negative.", nameof(durability));
            }
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be strictly positive.", nameof(weight));
            }

            Name = name;
            Damage = damage;
            Durability = durability;
            Weight = weight;
        }

        /// <summary>
        /// Gets the name of the weapon.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the damage dealt by the weapon.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// Gets the remaining durability. Decreases by one each time the weapon is used.
        /// </summary>
        /// <see cref="Use"/>
        public int Durability { get; private set; }

        /// <summary>
        /// Gets the weight of the weapon, in kg.
        /// </summary>
        public double Weight { get; }

        /// <summary>
        /// True when the durability has reached zero, false otherwise.
        /// </summary>
        public bool IsBroken => Durability <= 0;

        /// <summary>
        /// Uses the weapon, reducing its durability by one.
        /// </summary>
        /// <exception cref="InvalidOperationException">The weapon is broken (check with <see cref="IsBroken"/>).</exception>
        public void Use()
        {
            if (IsBroken)
            {
                throw new InvalidOperationException("The weapon is broken and cannot be used.");
            }
            Durability--;
        }

        /// <summary>
        /// A readable description, e.g. "Weapon Sword (damage 12, durability 30, weight 2.5 kg)".
        /// </summary>
        public override string ToString() =>
            $"Weapon {Name} (damage {Damage}, durability {Durability}, weight {Weight} kg)";
    }
}