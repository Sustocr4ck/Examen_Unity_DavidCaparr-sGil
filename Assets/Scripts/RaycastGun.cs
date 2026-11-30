using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public LayerMask mask;
    public float knockbackForce = 10;

 
    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

        if (InputManager.input.Player.Attack.WasPressedThisFrame())
        {
            line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
            line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

            line.SetPosition(0, transform.position);
            line.SetPosition(1, transform.position + transform.forward * 1000);

            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 1000f, mask))
            {
                line.SetPosition(1, hit.point);

                OnHit(hit);
            }
            else
            {
                line.SetPosition(1, transform.position + transform.forward * 1000);
            }
        }
    }

    void OnHit(RaycastHit hit)
    {
        Debug.Log("Le has dado");
        if (hit.rigidbody != null)
        {
            hit.rigidbody.AddForce(transform.forward * knockbackForce, ForceMode.Impulse);
        }
    }
}

