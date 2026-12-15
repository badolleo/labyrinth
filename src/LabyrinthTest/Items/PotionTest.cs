using Labyrinth.Items;
using NUnit.Framework;

namespace LabyrinthTest.Items;

[TestFixture]
public class PotionTest
{
    #region Valid construction

    [Test]
    public void ConstructorSetsAllProperties()
    {
        var potion = new Potion(PotionKind.Healing, 5, 3);

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Kind, Is.EqualTo(PotionKind.Healing));
        Assert.That(potion.Power, Is.EqualTo(5));
        Assert.That(potion.Doses, Is.EqualTo(3));
    }

    [TestCase(1)]
    [TestCase(10)]
    public void ConstructorAcceptsPowerBounds(int power)
    {
        var potion = new Potion(PotionKind.Strength, power, 1);

        Assert.That(potion.Power, Is.EqualTo(power));
    }

    [Test]
    public void ConstructorAcceptsOneDose()
    {
        // 1 is the minimum number of doses at creation
        var potion = new Potion(PotionKind.Speed, 5, 1);

        Assert.That(potion.Doses, Is.EqualTo(1));
    }

    #endregion

    #region Invalid construction

    [TestCase(0)]
    [TestCase(11)]
    [TestCase(-5)]
    [TestCase(int.MaxValue)]
    public void ConstructorWithPowerOutOfRangeThrowsArgumentException(int power)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new Potion(PotionKind.Healing, power, 1));

        Assert.That(ex.ParamName, Is.EqualTo("power"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ConstructorWithoutDoseThrowsArgumentException(int doses)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new Potion(PotionKind.Healing, 5, doses));

        Assert.That(ex.ParamName, Is.EqualTo("doses"));
    }

    #endregion

    #region Doses setter

    [Test]
    public void DosesCanBeSet()
    {
        var potion = new Potion(PotionKind.Healing, 5, 1);

        potion.Doses = 4;

        Assert.That(potion.Doses, Is.EqualTo(4));
    }

    [Test]
    public void DosesCanBeSetToZero()
    {
        // An empty potion is valid after creation
        var potion = new Potion(PotionKind.Healing, 5, 1);

        potion.Doses = 0;

        Assert.That(potion.Doses, Is.EqualTo(0));
    }

    [Test]
    public void SettingNegativeDosesThrowsArgumentException()
    {
        var potion = new Potion(PotionKind.Healing, 5, 2);

        Assert.Throws<ArgumentException>(() => potion.Doses = -1);
        Assert.That(potion.Doses, Is.EqualTo(2)); // unchanged
    }

    #endregion

    #region IsHarmful

    [TestCase(PotionKind.Healing, false)]
    [TestCase(PotionKind.Strength, false)]
    [TestCase(PotionKind.Speed, false)]
    [TestCase(PotionKind.Poison, true)]
    public void IsHarmfulOnlyForPoison(PotionKind kind, bool expected)
    {
        var potion = new Potion(kind, 5, 1);

        Assert.That(potion.IsHarmful, Is.EqualTo(expected));
    }

    #endregion

    #region Drink

    [Test]
    public void DrinkConsumesOneDose()
    {
        var potion = new Potion(PotionKind.Healing, 5, 3);

        potion.Drink();

        Assert.That(potion.Doses, Is.EqualTo(2));
    }

    [Test]
    public void DrinkLastDoseEmptiesThePotion()
    {
        var potion = new Potion(PotionKind.Healing, 5, 1);

        potion.Drink();

        Assert.That(potion.Doses, Is.EqualTo(0));
    }

    [Test]
    public void DrinkEmptyPotionThrowsInvalidOperationException()
    {
        var potion = new Potion(PotionKind.Healing, 5, 1);
        potion.Drink();

        Assert.Throws<InvalidOperationException>(() => potion.Drink());
        Assert.That(potion.Doses, Is.EqualTo(0)); // still 0, not negative
    }

    [Test]
    public void DrinkDoesNotChangeOtherProperties()
    {
        var potion = new Potion(PotionKind.Poison, 7, 2);

        potion.Drink();

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Kind, Is.EqualTo(PotionKind.Poison));
        Assert.That(potion.Power, Is.EqualTo(7));
    }

    #endregion

    #region Other behaviour

    [Test]
    public void ToStringIsReadable()
    {
        var potion = new Potion(PotionKind.Healing, 5, 2);

        Assert.That(potion.ToString(), Is.EqualTo("Potion Healing (power 5, 2 doses)"));
    }

    [Test]
    public void PotionCanBeStoredInAnInventory()
    {
        var potion = new Potion(PotionKind.Healing, 5, 2);
        var inventory = new MyInventory(potion);

        Assert.That(inventory.Items.First(), Is.SameAs(potion));
    }

    #endregion
}