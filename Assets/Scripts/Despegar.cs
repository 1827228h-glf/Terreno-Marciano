using UnityEngine;

public class CoheteDespegue : MonoBehaviour
{
    public float velocidadDespegue = 20.0f; // Controla qué tan rápido sube
    public float limiteAltura = 100.0f;     // Altura máxima antes de destruirse

    void Update()
    {
        // Mueve el cohete hacia arriba (Vector3.up es equivalente a un cambio en el eje Y)
        transform.Translate(Vector3.up * velocidadDespegue * Time.deltaTime);

        // Si sube demasiado alto, lo destruimos para que no gaste memoria de la computadora
        if (transform.position.y > limiteAltura)
        {
            Destroy(gameObject);
        }
    }
}