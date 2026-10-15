using UnityEngine;
using System.Collections.Generic;

public class GroundSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject groundPrefab;

    [Header("Settings")]
    public int tilesCount = 6;  // Plus de tuiles pour éviter les trous
    public float groundY = 0f;  // Ajuste dans l'Inspector si besoin

    private List<GameObject> tiles = new List<GameObject>();
    private Transform player;
    private float tileLength = 0f;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
        {
            Debug.LogError("Player introuvable !");
            return;
        }

        // Mesure automatique de la longueur du prefab Ground
        GameObject temp = Instantiate(groundPrefab, Vector3.zero, Quaternion.identity);
        Renderer[] renderers = temp.GetComponentsInChildren<Renderer>();
        Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);
        tileLength = bounds.size.z;
        Destroy(temp);
        Debug.Log("Longueur Ground détectée : " + tileLength);

        // Spawn les tuiles initiales devant le joueur
        for (int i = 0; i < tilesCount; i++)
        {
            Vector3 spawnPos = new Vector3(
                0f,
                groundY,
                player.position.z + (i * tileLength) - tileLength
            );
            GameObject tile = Instantiate(groundPrefab, spawnPos, Quaternion.identity);
            tiles.Add(tile);
        }
    }

    void Update()
    {
        if (player == null || tileLength == 0f) return;

        // Recycle dès que la tuile est derrière le joueur
        foreach (GameObject tile in tiles)
        {
            if (tile.transform.position.z + tileLength < player.position.z)
            {
                float maxZ = float.MinValue;
                foreach (GameObject t in tiles)
                    if (t.transform.position.z > maxZ)
                        maxZ = t.transform.position.z;

                tile.transform.position = new Vector3(
                    0f,
                    groundY,
                    maxZ + tileLength
                );
                break;
            }
        }
    }
}