using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject obstaclePrefab;   // Prefab de l'obstacle
    public GameObject coinPrefab;       // Prefab de la pièce
    public GameObject magnetPrefab;     // Prefab du powerup magnet
    public GameObject skateboardPrefab; // Prefab du powerup skateboard

    [Header("Settings")]
    public float spawnDistance = 100f;  // Distance devant le joueur où les objets apparaissent
    public float spawnInterval = 4f;    // Intervalle en secondes entre chaque spawn
    public float initialDelay = 8f;     // Délai avant le premier spawn (laisse le temps au joueur)

    private float timer;
    private Transform player;
    private float[] lanePositions = { -3f, 0f, 3f }; // Positions X des 3 lanes

    void Start()
    {
        // Trouve le joueur par son tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError("Player introuvable !");

        // Timer négatif pour gérer le délai initial avant le premier spawn
        timer = -initialDelay;
    }

    void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        // Spawn un ensemble d'objets à chaque intervalle
        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            SpawnCoin();

            // 1 chance sur 2 de spawner un magnet
            if (Random.Range(0, 2) == 0)
                SpawnMagnet();

            // 1 chance sur 2 de spawner un skateboard
            if (Random.Range(0, 2) == 0)
                SpawnSkateboard();

            timer = 0f;
        }
    }

    // Spawne un obstacle sur une lane aléatoire
    void SpawnObstacle()
    {
        int lane = Random.Range(0, 3);
        Vector3 spawnPos = new Vector3(
            lanePositions[lane],
            1f,
            player.position.z + spawnDistance
        );
        GameObject obs = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        Destroy(obs, 15f); // Détruit l'obstacle après 15s s'il n'est pas touché
    }

    // Spawne des pièces selon 3 patterns différents choisis aléatoirement
    void SpawnCoin()
    {
        int lane = Random.Range(0, 3);
        int pattern = Random.Range(0, 3);

        if (pattern == 0)
        {
            // Pattern ligne : 8 pièces alignées sur une lane
            for (int i = 0; i < 8; i++)
            {
                Vector3 spawnPos = new Vector3(
                    lanePositions[lane],
                    2f,
                    player.position.z + spawnDistance + (i * 3f)
                );
                GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
                Destroy(coin, 15f);
            }
        }
        else if (pattern == 1)
        {
            // Pattern grille : 5 rangées de 3 pièces sur toutes les lanes
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Vector3 spawnPos = new Vector3(
                        lanePositions[j],
                        2f,
                        player.position.z + spawnDistance + (i * 3f)
                    );
                    GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
                    Destroy(coin, 15f);
                }
            }
        }
        else
        {
            // Pattern zigzag : 6 pièces alternant entre les lanes
            for (int i = 0; i < 6; i++)
            {
                int zigzagLane = i % 3;
                Vector3 spawnPos = new Vector3(
                    lanePositions[zigzagLane],
                    2f,
                    player.position.z + spawnDistance + (i * 4f)
                );
                GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
                Destroy(coin, 15f);
            }
        }
    }

    // Spawne un magnet légèrement après les obstacles
    void SpawnMagnet()
    {
        int lane = Random.Range(0, 3);
        Vector3 spawnPos = new Vector3(
            lanePositions[lane],
            2.5f,
            player.position.z + spawnDistance + 10f
        );
        GameObject magnet = Instantiate(magnetPrefab, spawnPos, Quaternion.identity);
        Destroy(magnet, 20f); // Détruit le magnet après 20s s'il n'est pas collecté
    }

    // Spawne un skateboard légèrement après le magnet
    void SpawnSkateboard()
    {
        int lane = Random.Range(0, 3);
        Vector3 spawnPos = new Vector3(
            lanePositions[lane],
            2.3f,
            player.position.z + spawnDistance + 20f
        );
        GameObject skate = Instantiate(skateboardPrefab, spawnPos, Quaternion.identity);
        Destroy(skate, 20f); // Détruit le skateboard après 20s s'il n'est pas collecté
    }
}