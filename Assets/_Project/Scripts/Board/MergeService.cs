public static class MergeService
{
    public static bool CanMerge(ItemData a, ItemData b)
    {
        if (a == null || b == null) return false;
        if (a != b) return false;
        return a.next != null;
    }

    public static ItemData GetResult(ItemData a, ItemData b)
    {
        return CanMerge(a, b) ? a.next : null;
    }
}