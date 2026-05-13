using UnityEngine;

// Spawns random trash objects in a selected area at the start of the game.
// Each spawned object receives physics settings and is tagged as "Trash".

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;
    public int amount = 10;
    public Vector3 areaSize = new Vector3(3, 0, 3);

    void Start()
    {
        for (int i = 0; i < amount; i++)
        {
            Vector3 randomPos = transform.position + new Vector3(
                Random.Range(-areaSize.x, areaSize.x),
                0.5f,
                Random.Range(-areaSize.z, areaSize.z)
            );

            GameObject trash = Instantiate(
                trashPrefabs[Random.Range(0, trashPrefabs.Length)],
                randomPos,
                Quaternion.identity
            );

            Rigidbody rb = trash.GetComponent<Rigidbody>();
            if (rb == null) rb = trash.AddComponent<Rigidbody>();

            rb.mass = 2f;
            rb.linearDamping = 1f;
            rb.angularDamping = 2f;

            trash.tag = "Trash";
        }
    }
}