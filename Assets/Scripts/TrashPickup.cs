using UnityEngine;
using System.Collections.Generic;

public class TrashPickup : MonoBehaviour
{
    public Transform holdPoint;
    public float pickupRange = 2f;
    public int maxStack = 5;

    public float weightPerItem = 1f;
    public float currentWeight;

    public string trashTag = "Trash";
    public string toyTag = "Toy";

    public string trashBinTag = "Bin";
    public string toyBoxTag = "ToyBox";

    public int trashCollected = 0;
public int toyCollected = 0;

    private List<Rigidbody> heldObjects = new List<Rigidbody>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            string zone;

            if (IsNearDropZone(out zone))
                DropInZone(zone);
            else
                TryPickup();
        }

        UpdateHeldObjects();

        if (Input.GetKeyDown(KeyCode.F))
        {
            DropOne();
        }
    }

    void TryPickup()
    {
        if (heldObjects.Count >= maxStack) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange);

        foreach (Collider hit in hits)
        {
            
            if (!hit.CompareTag(trashTag) && !hit.CompareTag(toyTag)) continue;

            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb == null) continue;

            if (heldObjects.Contains(rb)) continue;

            Collider col = hit.GetComponent<Collider>();
if (col != null)
{
    col.enabled = false;
}

            rb.isKinematic = true;

            heldObjects.Add(rb);

            currentWeight += weightPerItem;

            break;
        }
    }

    void UpdateHeldObjects()
    {
        for (int i = 0; i < heldObjects.Count; i++)
        {
            if (heldObjects[i] == null) continue;

            Rigidbody rb = heldObjects[i];

            Vector3 targetPos = holdPoint.position + Vector3.up * (0.1f + i * 0.15f);

            rb.transform.position = targetPos;
        }
    }

    
    bool IsNearDropZone(out string zoneTag)
    {
        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 2f))
        {
            zoneTag = hit.collider.tag;

            if (zoneTag == trashBinTag || zoneTag == toyBoxTag)
                return true;
        }

        zoneTag = "";
        return false;
    }

// throwing into the right container
    void DropInZone(string zoneTag)
{
    if (heldObjects.Count == 0) return;

    Rigidbody rb = heldObjects[heldObjects.Count - 1];

    if (rb == null) return;

    string itemTag = rb.gameObject.tag;

    // Trash -> Bin
    if (zoneTag == trashBinTag && itemTag == trashTag)
    {
        trashCollected++;

        Destroy(rb.gameObject);

        heldObjects.RemoveAt(heldObjects.Count - 1);

        currentWeight -= weightPerItem;
    }

    // Toy -> ToyBox
    else if (zoneTag == toyBoxTag && itemTag == toyTag)
    {
        toyCollected++;

        Destroy(rb.gameObject);

        heldObjects.RemoveAt(heldObjects.Count - 1);

        currentWeight -= weightPerItem;
    }

    currentWeight = Mathf.Max(0f, currentWeight);

    Debug.Log("Wrzucono do: " + zoneTag);
}

    void DropOne()
{
    if (heldObjects.Count == 0) return;

    Rigidbody rb = heldObjects[heldObjects.Count - 1];

    if (rb != null)
    {
        rb.isKinematic = false;

        // 🔥 włącz collider z powrotem
        Collider col = rb.GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = true;
        }

        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.transform.position =
            transform.position +
            transform.forward * 1f +
            Vector3.up * 1f;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.AddForce(transform.forward * 2f, ForceMode.Impulse);
    }

    heldObjects.RemoveAt(heldObjects.Count - 1);

    currentWeight -= weightPerItem;
    currentWeight = Mathf.Max(0f, currentWeight);
}

}