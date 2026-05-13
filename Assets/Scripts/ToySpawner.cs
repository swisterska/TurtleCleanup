using UnityEngine;

public class ToySpawner : MonoBehaviour
{
    public GameObject[] toyPrefabs;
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

            GameObject toy = Instantiate(
                toyPrefabs[Random.Range(0, toyPrefabs.Length)],
                randomPos,
                Quaternion.identity
            );

            Rigidbody rb = toy.GetComponent<Rigidbody>();
            if (rb == null) rb = toy.AddComponent<Rigidbody>();

            rb.mass = 2f;
            rb.linearDamping = 1f;
            rb.angularDamping = 2f;

            toy.tag = "Toy";
        }
    }
}