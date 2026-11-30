using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeLauncher : MonoBehaviour
{
    public GameObject grenade;
    void Update()
    {
        if (InputManager.input.Player.Interact.WasPressedThisFrame())
        {
            Instantiate(grenade, transform.position, transform.rotation);
        }
    }
}
