using UnityEngine;

public class MagnetCollect : MonoBehaviour
{
    public float rotateSpeed = 180f; // Vitesse de rotation du powerup en degrés/seconde

    void Update()
    {
        // Fait tourner le powerup sur lui-même pour attirer l'attention du joueur
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Vérifie que c'est bien le joueur qui touche le powerup
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
                pc.ActivateMagnet(); // Active le magnet sur le joueur
            Destroy(gameObject);    // Détruit le powerup après collecte
        }
    }
}