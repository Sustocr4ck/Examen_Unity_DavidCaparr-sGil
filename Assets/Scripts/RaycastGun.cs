using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public float maxDistance;
    public LayerMask mask;
    public float knockbackForce = 10;

 
    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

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

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForceAtPosition(direction * knockbackForce, hit.point, ForceMode.Impulse);
            }
        }
        else
        {
            line.SetPosition(1, origin + direction * maxDistance);
        }
    }


}

/*Kill Enemy (1pts)
Implementa la función "Kill" del EnemyController.cs. Debería:
Desactivar el rigidbody principal
Desactivar su animator
Desactivar su collider principal
Activar los rigidbodies presentes en su esqueleto
Eliminar el script EnemyController

Hitscan Gun (1.75pts)
Modifica el script RaycastGun.cs para que cuando se pulse el botón se lance un rayo.
Al chocar con un enemigo llame a la función Kill.
Al chocar con un elemento con rigidbody, se añada una fuerza a ese elemento en el punto de colisión.
Se coloque el ultimo punto del line renderer en la posicion de colisión
*/

