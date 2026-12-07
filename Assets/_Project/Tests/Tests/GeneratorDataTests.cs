using NUnit.Framework;
using UnityEngine;

public class GeneratorDataTests
{
    private GeneratorData gen;
    private ItemData a, b;

    [SetUp]
    public void SetUp()
    {
        gen = ScriptableObject.CreateInstance<GeneratorData>();
        a = ScriptableObject.CreateInstance<ItemData>();
        b = ScriptableObject.CreateInstance<ItemData>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gen);
        Object.DestroyImmediate(a);
        Object.DestroyImmediate(b);
    }

    [Test]
    public void EmptyDrops_ReturnsNull()
    {
        Assert.IsNull(gen.RollDrop(0.5f));
    }

    [Test]
    public void ZeroWeight_IsNeverChosen()
    {
        gen.drops.Add(new DropEntry { item = a, weight = 0 });
        gen.drops.Add(new DropEntry { item = b, weight = 10 });

        foreach (float roll in new[] { 0f, 0.25f, 0.5f, 0.99f, 1f })
            Assert.AreEqual(b, gen.RollDrop(roll), $"roll={roll}");
    }

    [Test]
    public void Weights_SplitRangeCorrectly()
    {
        gen.drops.Add(new DropEntry { item = a, weight = 70 });
        gen.drops.Add(new DropEntry { item = b, weight = 30 });

        Assert.AreEqual(a, gen.RollDrop(0f));
        Assert.AreEqual(a, gen.RollDrop(0.69f));
        Assert.AreEqual(b, gen.RollDrop(0.70f));
        Assert.AreEqual(b, gen.RollDrop(1f));
    }
}