using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Le joueur à suivre

    [Header("Settings")]
    public Vector3 offset = new Vector3(0f, 5f, -8f); // Décalage de la caméra par rapport au joueur
    public float smoothSpeed = 10f; // Vitesse de lissage du mouvement de caméra

    void Start()
    {
        // Trouve automatiquement le joueur si non assigné dans l'Inspector
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                target = playerObj.transform;
            else
                Debug.LogError("Camera: Player introuvable !");
        }
    }

    void LateUpdate()
    {
        // LateUpdate s'exécute après Update, idéal pour suivre un personnage
        if (target == null) return;

        // Calcule la position désirée avec l'offset
        Vector3 desiredPosition = target.position + offset;

        // Lerp pour un mouvement fluide vers la position désirée
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // La caméra regarde toujours vers le joueur avec un léger décalage vers le haut
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}