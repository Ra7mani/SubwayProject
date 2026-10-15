using UnityEngine;

public class SkateboardCollect : MonoBehaviour
{
    public float rotateSpeed = 90f; // Vitesse de rotation du powerup en degrés/seconde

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
                pc.ActivateSkateboard(); // Active l'invincibilité sur le joueur
            Destroy(gameObject);         // Détruit le powerup après collecte
        }
    }
}