using NUnit.Framework;
using UnityEngine;

public class MergeServiceTests
{
    private ItemData fruit1, fruit2, fruit3;
    private ItemData veg1, veg2;

    [SetUp]
    public void SetUp()
    {
        fruit3 = Create("fruit_03", 3, null);
        fruit2 = Create("fruit_02", 2, fruit3);
        fruit1 = Create("fruit_01", 1, fruit2);

        veg2 = Create("veg_02", 2, null);
        veg1 = Create("veg_01", 1, veg2);
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var item in new[] { fruit1, fruit2, fruit3, veg1, veg2 })
            Object.DestroyImmediate(item);
    }

    [Test]
    public void SameItem_CanMerge_AndReturnsNext()
    {
        Assert.IsTrue(MergeService.CanMerge(fruit1, fruit1));
        Assert.AreEqual(fruit2, MergeService.GetResult(fruit1, fruit1));
    }

    [Test]
    public void DifferentLevels_CannotMerge()
    {
        Assert.IsFalse(MergeService.CanMerge(fruit1, fruit2));
        Assert.IsNull(MergeService.GetResult(fruit1, fruit2));
    }

    [Test]
    public void DifferentChains_SameLevel_CannotMerge()
    {
        Assert.IsFalse(MergeService.CanMerge(fruit1, veg1));
    }

    [Test]
    public void MaxLevel_CannotMerge()
    {
        Assert.IsFalse(MergeService.CanMerge(fruit3, fruit3));
        Assert.IsNull(MergeService.GetResult(fruit3, fruit3));
    }

    [Test]
    public void Null_CannotMerge()
    {
        Assert.IsFalse(MergeService.CanMerge(null, fruit1));
        Assert.IsFalse(MergeService.CanMerge(fruit1, null));
    }

    private static ItemData Create(string id, int level, ItemData next)
    {
        var item = ScriptableObject.CreateInstance<ItemData>();
        item.id = id;
        item.level = level;
        item.next = next;
        return item;
    }
}