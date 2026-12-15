using Labyrinth.Items;
using NUnit.Framework;

namespace LabyrinthTest.Items;

[TestFixture]
public class TreasureTest
{
    #region Valid construction

    [Test]
    public void ConstructorSetsAllProperties()
    {
        var treasure = new Treasure("Rubis", 250, TreasureRarity.Rare);

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasure.Name, Is.EqualTo("Rubis"));
        Assert.That(treasure.Value, Is.EqualTo(250));
        Assert.That(treasure.Rarity, Is.EqualTo(TreasureRarity.Rare));
    }

    [TestCase(TreasureRarity.Common)]
    [TestCase(TreasureRarity.Rare)]
    [TestCase(TreasureRarity.Legendary)]
    public void ConstructorAcceptsEveryRarity(TreasureRarity rarity)
    {
        var treasure = new Treasure("Couronne", 1000, rarity);

        Assert.That(treasure.Rarity, Is.EqualTo(rarity));
    }

    [Test]
    public void ConstructorAcceptsValueOfOne()
    {
        // 1 is the smallest strictly positive value
        var treasure = new Treasure("Pièce d'or", 1, TreasureRarity.Common);

        Assert.That(treasure.Value, Is.EqualTo(1));
    }

    #endregion

    #region Invalid construction

    [TestCase("")]
    [TestCase(" ")]
    [TestCase("   ")]
    public void ConstructorWithEmptyNameThrowsArgumentException(string name)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new Treasure(name, 250, TreasureRarity.Rare));

        Assert.That(ex.ParamName, Is.EqualTo("name"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(int.MinValue)]
    public void ConstructorWithNonPositiveValueThrowsArgumentException(int value)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new Treasure("Rubis", value, TreasureRarity.Rare));

        Assert.That(ex.ParamName, Is.EqualTo("value"));
    }

    #endregion

    #region Behaviour

    [Test]
    public void ToStringIsReadable()
    {
        var treasure = new Treasure("Rubis", 250, TreasureRarity.Rare);

        Assert.That(treasure.ToString(), Is.EqualTo("Treasure Rubis (Rare, 250 or)"));
    }

    [Test]
    public void TreasureCanBeStoredInAnInventory()
    {
        var treasure = new Treasure("Rubis", 250, TreasureRarity.Rare);
        var inventory = new MyInventory(treasure);

        using var all = Assert.EnterMultipleScope();
        Assert.That(inventory.HasItems, Is.True);
        Assert.That(inventory.Items.First(), Is.SameAs(treasure));
    }

    #endregion
}