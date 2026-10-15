using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [Header("Settings")]
    public float rotateSpeed = 180f; // Vitesse de rotation de la pièce en degrés/seconde

    void Update()
    {
        // Fait tourner la pièce sur elle-même pour la rendre visible
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Vérifie que c'est bien le joueur qui collecte la pièce
        if (other.CompareTag("Player"))
        {
            // Ajoute des points au score via le GameManager
            if (GameManager.instance != null)
                GameManager.instance.AddCoin();
            Destroy(gameObject); // Détruit la pièce après collecte
        }
    }
}