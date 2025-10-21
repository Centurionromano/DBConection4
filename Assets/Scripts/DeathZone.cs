using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public Transform respawnLeft;
    public Transform respawnRight;
    public Transform centerPoint; // Punto que separa el lado izquierdo del derecho (puede ser el centro del mapa)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            JohnMovement player = other.GetComponent<JohnMovement>();
            if (player != null)
            {
                // 🔹 Primero, quitar una vida
                player.Hit();

                // 🔹 Si todavía tiene vidas, reaparece en el punto correspondiente
                if (player != null)
                {
                    if (other.transform.position.x < centerPoint.position.x)
                        player.Respawn(respawnLeft.position);
                    else
                        player.Respawn(respawnRight.position);
                }
            }
        }
    }
}
