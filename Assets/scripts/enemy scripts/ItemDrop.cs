using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] private GameObject[] dropPrefabs;

    public void Drop(bool shouldDrop, Vector3 position)
    {
        if (!shouldDrop || dropPrefabs == null || dropPrefabs.Length == 0)
            return;

        int randomIndex = Random.Range(0, dropPrefabs.Length);
        GameObject prefabToDrop = dropPrefabs[randomIndex];

        if (prefabToDrop != null)
        {
            Instantiate(prefabToDrop, position, Quaternion.identity);
        }
    }
}
