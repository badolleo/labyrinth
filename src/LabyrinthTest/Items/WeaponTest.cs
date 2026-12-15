using Labyrinth.Items;
using NUnit.Framework;

namespace LabyrinthTest.Items;

[TestFixture]
public class WeaponTest
{
    [Test]
    public void ConstructorSetsAllProperties()
    {
        var weapon = new Weapon("Sword", 12, 30, 2.5);

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Name, Is.EqualTo("Sword"));
        Assert.That(weapon.Damage, Is.EqualTo(12));
        Assert.That(weapon.Durability, Is.EqualTo(30));
        Assert.That(weapon.Weight, Is.EqualTo(2.5));
        Assert.That(weapon.IsBroken, Is.False);
    }

    [TestCase("", 12, 30, 2.5, "name")]
    [TestCase("Sword", -1, 30, 2.5, "damage")]
    [TestCase("Sword", 12, -1, 2.5, "durability")]
    [TestCase("Sword", 12, 30, 0.0, "weight")]
    public void ConstructorWithInvalidArgumentThrowsArgumentException(
        string name, int damage, int durability, double weight, string invalidParam)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new Weapon(name, damage, durability, weight));

        Assert.That(ex.ParamName, Is.EqualTo(invalidParam));
    }

    [Test]
    public void UseReducesDurabilityByOne()
    {
        var weapon = new Weapon("Sword", 12, 2, 2.5);

        weapon.Use();

        Assert.That(weapon.Durability, Is.EqualTo(1));
    }

    [Test]
    public void UsingLastDurabilityBreaksTheWeapon()
    {
        var weapon = new Weapon("Sword", 12, 1, 2.5);

        weapon.Use();

        Assert.That(weapon.IsBroken, Is.True);
    }

    [Test]
    public void UseBrokenWeaponThrowsInvalidOperationException()
    {
        var weapon = new Weapon("Sword", 12, 0, 2.5);

        Assert.Throws<InvalidOperationException>(() => weapon.Use());
        Assert.That(weapon.Durability, Is.EqualTo(0));
    }
}