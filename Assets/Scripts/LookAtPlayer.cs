using UnityEngine;
using System.Collections.Generic;

public class LookAtPlayer : MonoBehaviour
{
    [Header("Configuración de Enemigos y Rango")]
    public List<Transform> enemigos = new List<Transform>();

    public Transform modeloVisual;
    public float velocidadGiro = 5f;

    [Header("Configuración del Indicador (Quad)")]
    public Material materialTarget;
    public float alturaOffsetSuelo = 0.05f;

    private GameObject quadTarget;
    private Transform enemigoMasCercano;

    void Start()
    {
        if (modeloVisual == null)
        {
            modeloVisual = transform;
        }

        quadTarget = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quadTarget.name = "TargetIndicator";
        quadTarget.layer = 2; 
        Destroy(quadTarget.GetComponent<Collider>());

        quadTarget.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        if (materialTarget != null)
        {
            quadTarget.GetComponent<Renderer>().material = materialTarget;
        }
    }

    void Update()
    {
        BuscarEnemigoMasCercano();
        RotarHaciaEnemigo();
        ActualizarPosicionQuad();
    }

    void BuscarEnemigoMasCercano()
    {
        enemigos.RemoveAll(enemigo => enemigo == null || !enemigo.gameObject.activeInHierarchy);

        if (enemigoMasCercano == null || !enemigoMasCercano.gameObject.activeInHierarchy)
        {
            enemigoMasCercano = null;
        }

        float distanciaActualMinima = Mathf.Infinity;

        if (enemigoMasCercano != null)
        {
            distanciaActualMinima = (enemigoMasCercano.position - transform.position).sqrMagnitude;
        }

        foreach (Transform enemigo in enemigos)
        {
            if (enemigo == enemigoMasCercano) continue;

            float distancia = (enemigo.position - transform.position).sqrMagnitude;

            if (distancia < distanciaActualMinima)
            {
                distanciaActualMinima = distancia;
                enemigoMasCercano = enemigo;
            }
        }
    }

    void RotarHaciaEnemigo()
    {
        if (enemigoMasCercano == null) return;

        Vector3 direccion = enemigoMasCercano.position - modeloVisual.position;
        direccion.y = 0f;

        if (direccion != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion) * Quaternion.Euler(0f, 0, 0f);
            modeloVisual.rotation = Quaternion.Slerp(modeloVisual.rotation, rotacionObjetivo, velocidadGiro * Time.deltaTime);
        }
    }

    void ActualizarPosicionQuad()
    {
        if (enemigoMasCercano != null)
        {
            Vector3 posicionPies = enemigoMasCercano.position;
            posicionPies.y += alturaOffsetSuelo;
            quadTarget.transform.position = posicionPies;
        }
        else
        {
            quadTarget.transform.position = transform.position + Vector3.up * alturaOffsetSuelo;
        }
    }
}
