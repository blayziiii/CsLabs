
using System.Linq;
using NUnit.Framework;
using sem_1_lab_11_inventory_stacks;

public class ItemStackTests
{
    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        var result = new ItemStack("Камень", 10).Split(3);

        Assert.That(
            result.Select(x => x.Count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Add_CombinesSameItems()
    {
        var result = new ItemStack("Камень", 25)
                   + new ItemStack("Камень", 40);

        Assert.That(result.Count, Is.EqualTo(65));
    }

    [Test]
    public void Add_DifferentItems_ThrowsException()
    {
        Assert.Throws<System.InvalidOperationException>(() =>
        {
            var result = new ItemStack("Камень", 10)
                       + new ItemStack("Факел", 5);
        });
    }

    [Test]
    public void Compare_EqualStacks_ReturnsTrue()
    {
        var a = new ItemStack("Камень", 10);
        var b = new ItemStack("Камень", 10);

        Assert.That(a == b, Is.True);
    }

    [Test]
    public void SplitWithOverflow_ReturnsTwoStacks()
    {
        var a = new ItemStack("Камень", 700);
        var b = new ItemStack("Камень", 500);

        var result = a.SplitWithOverflow(b);

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Count, Is.EqualTo(999));
        Assert.That(result[1].Count, Is.EqualTo(201));
    }
}
