using UnityEngine;

public class DataTester : MonoBehaviour
{
    [SerializeField] private ItemDatabase database;
    [SerializeField] private string testId = "fruit_01";

    private void Start()
    {
        ItemData item = database.GetById(testId);

        if (item == null)
        {
            Debug.LogError($"'{testId}' bulunamadı!");
            return;
        }

        string path = item.displayName;
        while (item.next != null)
        {
            item = item.next;
            path += " → " + item.displayName;
        }

        Debug.Log($"Chain ({item.level} item): {path}");
        Debug.Log($"Max item mı? {item.IsMaxLevel}");
    }
}