using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed = 5f;
    public float maxDistance = 100f;
    public LayerMask mask;
    public float knockbackForce = 10f;

    void Update()
    {
        float newAlpha = Mathf.Max(0, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, newAlpha);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, newAlpha);

        if (InputManager.input.Player.Attack.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;

        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1f);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1f);

        line.positionCount = 2;
        line.SetPosition(0, origin);

        RaycastHit hit;
        if (Physics.Raycast(origin, direction, out hit, maxDistance, mask))
        {
            line.SetPosition(1, hit.point);

            EnemyController enemy = hit.collider.GetComponentInParent<EnemyController>();
            if (enemy != null)
            {
                enemy.Kill();
            }

            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb != null && !rb.isKinematic)
            {
                rb.AddForceAtPosition(direction * knockbackForce, hit.point, ForceMode.Impulse);
            }
        }
        else
        {
            line.SetPosition(1, origin + direction * maxDistance);
        }
    }
}
