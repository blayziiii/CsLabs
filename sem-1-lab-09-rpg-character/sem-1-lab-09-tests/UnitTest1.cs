using sem_1_lab_09_rpg_character;
using NUnit.Framework;

public class CharacterTests
{
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        character.TakeDamage(150);
        Assert.That(character.Health, Is.EqualTo(0));
    }
    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        character.TakeDamage(30);
        character.Heal(50);

        Assert.That(character.Health, Is.EqualTo(100));
    }
    [Test]
    public void GainExperience_IncreasesLevel()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        character.GainExperience(150);

        Assert.That(character.Level, Is.EqualTo(2));
        Assert.That(character.Experience, Is.EqualTo(50));
    }
    [Test]
    public void Attack_ReducesTargetHealth()
    {
        var attacker = new Character(
            "Aria", "Warrior", 100, 1, 0, 50, 20, 5);

        var target = new Character(
            "Enemy", "Mage", 100, 1, 0, 50, 10, 8);

        attacker.Attack(target);

        Assert.That(target.Health, Is.EqualTo(88));
    }
    [Test]
    public void AddGold_IncreasesGold()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        character.AddGold(30);

        Assert.That(character.Gold, Is.EqualTo(80));
    }
    [Test]
    public void SpendGold_DecreasesGold()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        bool result = character.SpendGold(20);

        Assert.That(result, Is.True);
        Assert.That(character.Gold, Is.EqualTo(30));
    }
    [Test]
    public void SpendGold_NotEnoughGold_ThrowsException()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        Assert.Throws<InvalidOperationException>(
            () => character.SpendGold(100));

        Assert.That(character.Gold, Is.EqualTo(50));
    }
    [Test]
    public void GainExperience_CanIncreaseMultipleLevels()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        character.GainExperience(250);

        Assert.That(character.Level, Is.EqualTo(3));
        Assert.That(character.Experience, Is.EqualTo(50));
    }
    [Test]
    public void TakeDamage_NegativeDamage_ThrowsException()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        Assert.Throws<ArgumentException>(
            () => character.TakeDamage(-10));

        Assert.That(character.Health, Is.EqualTo(100));
    }
    [Test]
    public void Attack_NullTarget_ThrowsException()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        Assert.Throws<ArgumentNullException>(
            () => character.Attack(null));
    }
    [Test]
    public void CharacterClass_ReturnsCorrectValue()
    {
        var character = new Character(
            "Aria", "Mage", 100, 1, 0, 50, 12, 5);

        Assert.That(character.CharacterClass, Is.EqualTo("Mage"));
    }
}