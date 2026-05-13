using UnityEngine;

// Controls turtle movement and animation.
// The turtle moves and rotates based on player input,
// while carrying more items slows down movement
// and rotation speed using the weight system.

public class TurtleController : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public float rotationSpeed = 10f;

    public TrashPickup pickup;
    public float minSpeed = 0.2f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0f, v);

        //  animation
        bool isMoving = move.magnitude > 0.1f;

        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
        }

        // weight system
        float weightFactor = 0f;

        if (pickup != null)
        {
            weightFactor = Mathf.Clamp01(
                pickup.currentWeight / pickup.maxStack
            );
        }

        // speed slowdown
        float currentSpeed = Mathf.Lerp(
            moveSpeed,
            minSpeed,
            weightFactor * weightFactor
        );

        // movement
        transform.position += move * currentSpeed * Time.deltaTime;

        // rotation
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);

            float currentRotationSpeed = Mathf.Lerp(
                rotationSpeed,
                rotationSpeed * 0.4f,
                weightFactor
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                currentRotationSpeed * Time.deltaTime
            );
        }
    }
}