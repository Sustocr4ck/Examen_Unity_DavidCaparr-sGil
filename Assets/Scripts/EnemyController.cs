using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    [Header("Movement & Rotation")]
    public float speed = 3f;
    public float speedRotation = 5f;
    public float stoppingDistance = 3f;

    [Header("Target")]
    public Transform target;

    private Rigidbody rb;
    private Animator animator;
    private Collider mainCollider;
    private Rigidbody[] skeletonRigidbodies;

    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        mainCollider = GetComponent<Collider>();
        skeletonRigidbodies = GetComponentsInChildren<Rigidbody>();
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }
    }

    private void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;
        isMoving = distance > stoppingDistance;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speedRotation * Time.deltaTime);
        }

        animator.SetFloat("Velocity", isMoving ? 1f : 0f);
    }

    public void Kill()
    {
        foreach (Rigidbody boneRb in skeletonRigidbodies)
        {
            boneRb.isKinematic = false;
        }

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }

        if (animator != null)
        {
            animator.enabled = false;
        }

        if (mainCollider != null)
        {
            mainCollider.enabled = false;
        }

        Destroy(this);
    }
}
