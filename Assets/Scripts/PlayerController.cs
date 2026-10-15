using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float runSpeed = 10f;        // Vitesse de course en Z
    public float jumpForce = 20f;       // Force du saut
    public float laneDistance = 3f;     // Distance entre chaque lane
    public float laneChangeSpeed = 15f; // Vitesse de changement de lane

    [Header("Magnet")]
    public float magnetDuration = 5f;   // Durée d'activation du magnet en secondes
    public float magnetRadius = 10f;    // Rayon d'attraction des coins

    [Header("Skateboard")]
    public float skateboardDuration = 15f; // Durée d'invincibilité du skateboard

    private int currentLane = 1;           // Lane actuelle (0=gauche, 1=centre, 2=droite)
    private float targetX = 0f;            // Position X cible pour le déplacement latéral
    private bool isGrounded = true;        // Vrai si le joueur touche le sol
    private bool isSliding = false;        // Vrai si le joueur est en train de glisser
    private bool isGameOver = false;       // Vrai si le jeu est terminé
    private bool magnetActive = false;     // Vrai si le magnet est actif
    private bool skateboardActive = false; // Vrai si le skateboard est actif
    private bool skateboardUsed = false;   // Empêche plusieurs collisions dans la même frame

    private Rigidbody rb;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    
        // Remet la rotation à zéro au démarrage
        transform.rotation = Quaternion.identity;

        // Configure le Rigidbody pour éviter les glissements et rotations indésirables
        rb.sleepThreshold = 0f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationY
                       | RigidbodyConstraints.FreezeRotationZ;

        targetX = 0f;

        // Lance l'animation de course dès le départ
        animator?.SetFloat("Speed", 1f);
    }

    void Update()
    {
        // Stop tout si game over
        if (isGameOver) return;

        // Détecte si le joueur est au sol via un Raycast vers le bas
        isGrounded = Physics.Raycast(
            transform.position + Vector3.up * 0.05f,
            Vector3.down,
            1.6f
        );

        // Affiche le rayon dans la Scene view (vert = sol, rouge = en l'air)
        Debug.DrawRay(
            transform.position + Vector3.up * 0.05f,
            Vector3.down * 1.6f,
            isGrounded ? Color.green : Color.red
        );

        // Déplacement vers la gauche si pas déjà à la lane la plus à gauche
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame && currentLane > 0)
        {
            currentLane--;
            targetX = (currentLane - 1) * laneDistance;
        }

        // Déplacement vers la droite si pas déjà à la lane la plus à droite
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame && currentLane < 2)
        {
            currentLane++;
            targetX = (currentLane - 1) * laneDistance;
        }

        // Saut : seulement si au sol et pas en train de glisser
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && isGrounded && !isSliding)
        {
            // Remet la vélocité Y à 0 avant d'appliquer la force pour un saut propre
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator?.SetBool("IsJumping", true);
            // Réinitialise le saut après 1.5 secondes
            Invoke(nameof(ResetJump), 1.5f);
        }

        // Glissade : seulement si au sol et pas déjà en train de glisser
        if (Keyboard.current.downArrowKey.wasPressedThisFrame && isGrounded && !isSliding)
            StartCoroutine(Slide());

        // Attire les coins si le magnet est actif
        if (magnetActive)
            AttractCoins();

        // Reset skateboardUsed chaque frame pour permettre une nouvelle collision
        skateboardUsed = false;

        // Met à jour les paramètres de l'Animator à chaque frame
        animator?.SetFloat("Speed", 1f);
        animator?.SetBool("IsJumping", !isGrounded);
        animator?.SetBool("IsSliding", isSliding);
    }

    // Attire tous les coins dans le rayon du magnet vers le joueur
    void AttractCoins()
    {
        Collider[] coins = Physics.OverlapSphere(transform.position, magnetRadius);

        foreach (Collider col in coins)
        {
            if (col.CompareTag("Coin"))
            {
                // Déplace chaque coin vers le joueur à vitesse constante
                col.transform.position = Vector3.MoveTowards(
                    col.transform.position,
                    transform.position,
                    20f * Time.deltaTime
                );
            }
        }
    }

    // Active le magnet et le désactive après magnetDuration secondes
    public void ActivateMagnet()
    {
        magnetActive = true;
        Debug.Log("Magnet activé !");
        // Annule un éventuel Invoke précédent pour éviter les conflits
        CancelInvoke(nameof(DeactivateMagnet));
        Invoke(nameof(DeactivateMagnet), magnetDuration);
    }

    void DeactivateMagnet()
    {
        magnetActive = false;
        Debug.Log("Magnet désactivé !");
    }

    // Active le skateboard (invincibilité) et le désactive après skateboardDuration secondes
    public void ActivateSkateboard()
    {
        skateboardActive = true;
        skateboardUsed = false; // Remet à false pour permettre une nouvelle protection
        Debug.Log("Skateboard activé ! Invincible pendant " + skateboardDuration + "s");
        // Annule un éventuel Invoke précédent pour éviter les conflits
        CancelInvoke(nameof(DeactivateSkateboard));
        Invoke(nameof(DeactivateSkateboard), skateboardDuration);
    }

    void DeactivateSkateboard()
    {
        skateboardActive = false;
        Debug.Log("Skateboard désactivé !");
    }

    // Remet IsJumping à false dans l'Animator après le saut
    void ResetJump()
    {
        animator?.SetBool("IsJumping", false);
    }

    void FixedUpdate()
    {
        if (isGameOver) return;

        // Calcule la nouvelle position X avec un Lerp pour un mouvement fluide entre les lanes
        float currentX = rb.position.x;
        float newX = Mathf.Lerp(currentX, targetX, Time.fixedDeltaTime * laneChangeSpeed);

        // Applique la vélocité : X pour changer de lane, Y conservé (gravité), Z pour courir
        rb.linearVelocity = new Vector3(
            (newX - currentX) / Time.fixedDeltaTime,
            rb.linearVelocity.y,
            runSpeed
        );
    }

    // Coroutine de glissade : active isSliding pendant 1 seconde puis le désactive
    System.Collections.IEnumerator Slide()
    {
        isSliding = true;
        yield return new WaitForSeconds(1f);
        isSliding = false;
    }

    /* void OnCollisionEnter(Collision collision)
     {
         if (collision.gameObject.CompareTag("Obstacle"))
         {
             // Si déjà traité cette frame, ignore pour éviter les doubles collisions
             if (skateboardUsed) return;

             // Si skateboard actif, bloque le game over et consomme le skateboard
             if (skateboardActive)
             {
                 Debug.Log("Obstacle évité grâce au Skateboard !");
                 skateboardActive = false;
                 skateboardUsed = true; // Marque comme traité pour cette frame
                 CancelInvoke(nameof(DeactivateSkateboard));
                 return;
             }

             Debug.Log("GAME OVER !!!!!!");
             GameOver();
         }
     }*/


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (skateboardUsed) return;

            //Ignore la collision si en l'air ou en train de glisser
            if (!isGrounded || isSliding) return;

            if (skateboardActive)
            {
                Debug.Log("Obstacle évité grâce au Skateboard !");  
                skateboardActive = false;
                skateboardUsed = true;
                CancelInvoke(nameof(DeactivateSkateboard));
                return;
            }

            Debug.Log("GAME OVER !!!");
            GameOver();
        }
    }

    // Arrête le joueur et déclenche le Game Over dans le GameManager
    void GameOver()
    {
        isGameOver = true;
        rb.linearVelocity = Vector3.zero;
        animator?.SetFloat("Speed", 0f);
        GameManager.instance?.TriggerGameOver();
    }
}