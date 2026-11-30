using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public Transform target;
    public  InputSystem_Actions inputs;
    private Rigidbody rb;    

    private Vector2 moveInput;

    private void Awake()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();

        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // Leer las entradas del jugador
        moveInput = inputs.Player.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
            Vector3 direction =  transform.forward * moveInput.y + transform.right * moveInput.x;


            rb.MovePosition(
                rb.position + direction * speed * Time.fixedDeltaTime
            );
    }
}
