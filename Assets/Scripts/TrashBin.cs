using UnityEngine;

public class TrashBin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Trash")) return;

        Destroy(other.gameObject);
        Debug.Log("Wrzucono!");
    }
}