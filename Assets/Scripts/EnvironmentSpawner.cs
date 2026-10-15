using UnityEngine;
using System.Collections.Generic;

public class EnvironmentSpawner : MonoBehaviour
{
    [Header("Prefab du décor")]
    public GameObject environmentPrefab; // Le prefab de tuile de décor à répéter

    [Header("Settings")]
    public int tilesCount = 5;  // Nombre de tuiles actives en même temps

    private List<GameObject> tiles = new List<GameObject>(); // Liste de toutes les tuiles instanciées
    private Transform player;         // Référence au joueur
    private float tileLength = 0f;    // Longueur d'une tuile mesurée automatiquement
    private float fixedX = 17f;       // Position X fixe tirée de la scène
    private float fixedY = 0f;        // Position Y fixe tirée de la scène
    private Quaternion fixedRotation; // Rotation fixe tirée de la scène

    void Start()
    {
        // Rotation fixe tirée de la scène (Y = -92)
        fixedRotation = Quaternion.Euler(0f, -92f, 0f);

        // Trouve le joueur par son tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
        {
            Debug.LogError("Player introuvable !");
            return;
        }

        // Instancie temporairement le prefab pour mesurer sa longueur
        GameObject temp = Instantiate(environmentPrefab, Vector3.zero, fixedRotation);
        Transform tileEnd = temp.transform.Find("TileEnd");

        if (tileEnd != null)
        {
            // Utilise la position Z du marker TileEnd comme longueur exacte de la tuile
            tileLength = tileEnd.position.z;
            Debug.Log("Longueur via TileEnd : " + tileLength);
        }
        else
        {
            // Fallback : calcule la longueur via les Bounds de tous les renderers enfants
            Renderer[] renderers = temp.GetComponentsInChildren<Renderer>();
            Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);
            tileLength = bounds.size.z;
            Debug.Log("TileEnd introuvable, longueur via Bounds : " + tileLength);
        }

        // Détruit la tuile temporaire utilisée pour la mesure
        Destroy(temp);

        // Spawn toutes les tuiles initiales avec les valeurs fixes de la scène
        for (int i = 0; i < tilesCount; i++)
        {
            Vector3 spawnPos = new Vector3(
                fixedX, // X fixe de la scène
                fixedY, // Y fixe de la scène
                player.position.z + (i * tileLength) - tileLength
            );
            // Force la rotation correcte tirée de la scène
            GameObject tile = Instantiate(environmentPrefab, spawnPos, fixedRotation);
            tiles.Add(tile);
        }
    }

    void Update()
    {
        if (player == null || tileLength == 0f) return;

        foreach (GameObject tile in tiles)
        {
            // Si la tuile est complètement derrière le joueur, on la recycle
            if (tile.transform.position.z + tileLength < player.position.z)
            {
                // Trouve la tuile la plus avancée en Z
                float maxZ = float.MinValue;
                foreach (GameObject t in tiles)
                    if (t.transform.position.z > maxZ)
                        maxZ = t.transform.position.z;

                // Repositionne la tuile avec les valeurs fixes de la scène
                tile.transform.position = new Vector3(
                    fixedX, // X fixe de la scène
                    fixedY, // Y fixe de la scène
                    maxZ + tileLength
                );
                tile.transform.rotation = fixedRotation; // Rotation fixe de la scène

                break; // Une seule tuile recyclée par frame pour éviter les conflits
            }
        }
    }
}