using Labyrinth.Items;
using NUnit.Framework;

namespace LabyrinthTest.Items;

/// <summary>
/// Linq queries on a varied inventory.
/// </summary>
/// <remarks>
/// Content of the inventory (15 items):
/// <code>
/// Treasures : Rubis        250  Rare
///             Couronne    1200  Legendary
///             Pièce d'or    10  Common
///             Pièce d'or    15  Common
///             Émeraude     400  Rare
///             Calice       800  Legendary
/// Potions   : Healing   power 5  doses 3
///             Strength  power 8  doses 1
///             Speed     power 3  doses 2
///             Poison    power 9  doses 2
/// Weapons   : Sword   damage 12  durability 30  weight 2.5
///             Axe     damage 12  durability 0   weight 6.0  (broken)
///             Dagger  damage 6   durability 15  weight 0.8
/// Keys      : 2
/// </code>
/// </remarks>
[TestFixture]
public class InventoryQueries
{
    private MyInventory _inventory = null!;

    private IEnumerable<ICollectable> Items => _inventory.Items;

    [SetUp]
    public void CreateInventory()
    {
        _inventory = NewInventory(
            new Treasure("Rubis", 250, TreasureRarity.Rare),
            new Treasure("Couronne", 1200, TreasureRarity.Legendary),
            new Treasure("Pièce d'or", 10, TreasureRarity.Common),
            new Treasure("Pièce d'or", 15, TreasureRarity.Common),
            new Treasure("Émeraude", 400, TreasureRarity.Rare),
            new Treasure("Calice", 800, TreasureRarity.Legendary),

            new Potion(PotionKind.Healing, 5, 3),
            new Potion(PotionKind.Strength, 8, 1),
            new Potion(PotionKind.Speed, 3, 2),
            new Potion(PotionKind.Poison, 9, 2),

            new Weapon("Sword", 12, 30, 2.5),
            new Weapon("Axe", 12, 0, 6.0),
            new Weapon("Dagger", 6, 15, 0.8),

            new Key(),
            new Key()
        );
    }

    /// <summary>
    /// Creates an inventory containing all the given items, in this order.
    /// </summary>
    private static MyInventory NewInventory(params ICollectable[] items)
    {
        var inventory = new MyInventory();

        foreach (var item in items)
        {
            inventory.MoveItemFrom(new MyInventory(item));
        }
        return inventory;
    }

    #region Filtering : Where, OfType

    [Test]
    public void GetAllTreasures()
    {
        var treasures = Items.OfType<Treasure>();

        Assert.That(treasures.Count(), Is.EqualTo(6));
    }

    [Test]
    public void GetTreasuresWorthMoreThan100()
    {
        var treasures = Items
            .OfType<Treasure>()
            .Where(t => t.Value > 100);

        Assert.That(treasures.Select(t => t.Name),
            Is.EquivalentTo(new[] { "Rubis", "Couronne", "Émeraude", "Calice" }));
    }

    [Test]
    public void GetWeaponsThatAreNotBrokenAndWeightIsLessThan5()
    {
        var weapons = Items
            .OfType<Weapon>()
            .Where(w => !w.IsBroken && w.Weight < 5);

        Assert.That(weapons.Select(w => w.Name),
            Is.EquivalentTo(new[] { "Sword", "Dagger" }));
    }

    [Test]
    public void RecoverHealingPotionWithDosesOver2()
    {
        var potions = Items.OfType<Potion>()
            .Where(p => p.Kind == PotionKind.Healing && p.Doses > 2);
    }

    [Test]
    public void GetTreasureNames()
    {
        var treasureNames = Items.OfType<Treasure>()
            .Select(t => t.Name);

        Assert.That(treasureNames,
            Is.EquivalentTo(new[] { "Rubis", "Couronne", "Pièce d'or", "Pièce d'or", "Émeraude", "Calice" }));
    }

    [Test]
    public void GetAnonyLegendaryTreasures()
    {
        var legendaryTreasures = Items.OfType<Treasure>()
            .Where(t => t.Rarity == TreasureRarity.Legendary)
            .Select(t => new { t.Name, t.Value });

        Assert.That(legendaryTreasures,
            Is.EquivalentTo(new[]
            {
                new { Name = "Couronne", Value = 1200 },
                new { Name = "Calice", Value = 800 }
            }));
    }

    [Test]
    public void FlattenSeveralInventories()
    {
        var key = new Key();
        var potion = new Potion(PotionKind.Healing, 2, 1);
        var treasure = new Treasure("Saphir", 300, TreasureRarity.Rare);

        var inventories = new List<MyInventory>
        {
            _inventory,                     // the 15 items of the test inventory
            NewInventory(key, potion),      // 2 items
            NewInventory(treasure)          // 1 item
        };

        var allItems = inventories.SelectMany(inventory => inventory.Items);

        using var all = Assert.EnterMultipleScope();
        Assert.That(allItems.Count(), Is.EqualTo(18));
        Assert.That(allItems, Does.Contain(key));
        Assert.That(allItems, Does.Contain(potion));
        Assert.That(allItems, Does.Contain(treasure));
    }

    [Test]
    public void GetAllDistinctTypesToString()
    {
        var distinctTypes = Items
            .Select(item => item.GetType().ToString())
            .Distinct();

        Assert.That(distinctTypes,
            Is.EquivalentTo(new[]
            {
                "Labyrinth.Items.Treasure",
                "Labyrinth.Items.Potion",
                "Labyrinth.Items.Weapon",
                "Labyrinth.Items.Key"
            }));
    }

    [Test]
    public void SortTreasuresByValueDescending()
    {
        var treasures = Items.OfType<Treasure>()
            .OrderByDescending(t => t.Value);

        Assert.That(treasures.Select(t => t.Name),
            Is.EqualTo(new[] { "Couronne", "Calice", "Émeraude", "Rubis", "Pièce d'or", "Pièce d'or" }));
    }

    [Test]
    public void SortTreasuresByRarityThenName()
    {
        var treasures = Items.OfType<Treasure>()
            .OrderBy(t => t.Rarity)
            .ThenBy(t => t.Name);

        Assert.That(treasures.Select(t => t.Name),
            Is.EqualTo(new[] { "Pièce d'or", "Pièce d'or", "Rubis", "Émeraude", "Calice", "Couronne" }));
    }

    [Test]
    public void SortWeaponByDamageAscendingThenDurabilityDescending()
    {
        var weapons = Items.OfType<Weapon>()
            .OrderBy(w => w.Damage)
            .ThenByDescending(w => w.Durability);

        Assert.That(weapons.Select(w => w.Name),
            Is.EqualTo(new[] { "Dagger", "Sword", "Axe" }));
    }

    [Test]
    public void RecoverTreeMostValuableTreasures()
    {
        var top3Treasures = Items.OfType<Treasure>()
            .OrderByDescending(t => t.Value)
            .Take(3);

        Assert.That(top3Treasures.Select(t => t.Name),
            Is.EqualTo(new[] { "Couronne", "Calice", "Émeraude" }));
    }

    [Test]
    public void RecoverSecondLightestWeapon()
    {
        var secondLightestWeapon = Items.OfType<Weapon>()
            .OrderBy(w => w.Weight)
            .Skip(1)
            .First();

        Assert.That(secondLightestWeapon.Name, Is.EqualTo("Sword"));
    }

    #endregion
}