using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class AlienScript : MonoBehaviour
{
    private EntityManager entityManager;

    // The alien's health
    public float health;
    public Slider healthBar;

    // Player reference
    private GameObject player;

    // Attacks
    public GameObject bulletPrefab;
    private float attackTimer = 0f;
    private WeaponsManager weaponsManager;

    // A* pathfinding classes
    private AStar aStar; 
    private NodeManager nodeManager;
    private List<Node> path = new();  // The path calculated by A* pathfinding

   
    // Pathfinding settings
    private float pathFindingUpdateInterval; // Time in seconds between path-finding updates
    private float pathFindingTimer = 0.0f;  // Timer for path-finding updates

    // Sounds
    private readonly float soundInterval = 6f; // How often the alien makes sounds
    private float soundTimer = 0.0f;
    private readonly List<AudioSource> sounds = new();

    private AudioSource sound1;
    private AudioSource sound2;
    private AudioSource sound3;
    private AudioSource sound4;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the existing NodeManager in the scene
        nodeManager = FindAnyObjectByType<NodeManager>();
        
        // Add A* pathfinding component
        aStar = gameObject.AddComponent<AStar>();

        // Assign the nodeManager
        aStar.nodeManager = nodeManager;

        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();

        // References weapons manager
        weaponsManager = FindAnyObjectByType<WeaponsManager>();

        // Load the health
        health = JSONManager.gameData.AlienStats.MaxHealth;

        // Get the player's game object
        player = GameObject.Find("Player");

        pathFindingUpdateInterval = JSONManager.gameData.AlienStats.PathFindingSettings.PathFindingUpdateInterval;

        // Gets the sounds
        sound1 = GameObject.Find("Alien1").GetComponent<AudioSource>();
        sound2 = GameObject.Find("Alien2").GetComponent<AudioSource>();
        sound3 = GameObject.Find("Alien3").GetComponent<AudioSource>();
        sound4 = GameObject.Find("Alien4").GetComponent<AudioSource>();

        // Add sounds to the list
        sounds.Add(sound1);
        sounds.Add(sound2);
        sounds.Add(sound3);
        sounds.Add(sound4);
    }


    // Update is called once per frame
    void Update()
    {
        // Play random sound (if alien sounds are enabled)
        if (JSONManager.gameData.GameStats.DoAlienSounds)
        {
            soundTimer += Time.deltaTime;
            if (soundTimer > soundInterval)
            {
                // Check if sounds list is not null and has elements
                if (sounds != null)
                {
                    // Play the alien sound
                    sounds[Random.Range(0, sounds.Count)].Play();
                    soundTimer = 0;
                }
            }
        }












        // Calculate the distance to the player
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        // Only pathfind when the alien is greater than its attack range
        if (distanceToPlayer > JSONManager.gameData.AlienStats.AttackingRange)
        {
            // Only removes from the path if the length > 0
            if (path.Count > 0)
            {
                // Calculate direction to next node (convert path position to Vector2 and subtract current position)
                Vector2 directionToNextNode = new Vector2(path[0].position.x, path[0].position.y) - new Vector2(transform.position.x, transform.position.y);

                // Normalize the direction
                directionToNextNode.Normalize();

                // Move the alien towards the next node in the path
                // Convert finalDirection back to Vector3 for transform.position
                transform.position += JSONManager.gameData.AlienStats.Velocity * Time.deltaTime * (Vector3)directionToNextNode;

                
                    // If the alien reaches the current node, 
                    if (Vector2.Distance(transform.position, new Vector2(path[0].position.x, path[0].position.y)) < 1f)
                    {
                        // Remove the node from the path
                        path.RemoveAt(0);
                    }
            }
        }

        // Increases the timer
        pathFindingTimer += Time.deltaTime;

        if (pathFindingTimer >= pathFindingUpdateInterval)
        {
            // Reset the timer
            pathFindingTimer = 0;

            // Only update path if alien is further than attacking range
            if (distanceToPlayer > JSONManager.gameData.AlienStats.AttackingRange)
            {
                // Update the path
                StartCoroutine(UpdatePath());
            }
        }

        // Checks that entityManager isn't null
        if (entityManager != null)
        {
            // Update the health bar
            entityManager.UpdateHealthBar(ref healthBar, health, JSONManager.gameData.AlienStats.MaxHealth);
        }
        else
        {
            Debug.LogError("EntityManager is null. Cannot update health bar.");
        }


        AttackPlayer();
    }


    // Co-routine to update the path
    IEnumerator UpdatePath()
    {
        // Start pathfinding from the alien's current position
        yield return StartCoroutine(aStar.AStarPathfind(gameObject));

        // If the new path is valid and different, update the path
        if (aStar.previousNodePath != null && aStar.previousNodePath.Count > 0)
        {
            path = new List<Node>(aStar.previousNodePath);
        }
    }


    public void AttackPlayer()
    {
        // Work out angle between the alien and player
        Vector2 direction = (player.transform.position - transform.position).normalized;

        // Convert direction to angle
        float angle = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) - 90;


        // Check if weaponsManager is not null
        if (weaponsManager != null)
        {
            // Let weapons manager fire the bullet
            weaponsManager.ManageWeaponFiring(ref attackTimer, JSONManager.gameData.AlienStats.BulletReloadRate, "bullet", "alien", bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle), null, null);
        }
        else
        {
            Debug.LogError("WeaponsManager is null. Cannot fire bullet.");
        }
    }


    // Method to kill the alien
    public void KillAlien()
    {
        // Ensure this method is only executed once per alien
        if (!gameObject.activeSelf) return;

        // Only reduce count if it's greater than 0
        if (JSONManager.gameData.AlienStats.Count > 0)
        {
            // Reduce the count
            JSONManager.gameData.AlienStats.Count -= 1;
        }

        // If entityManager isn't null
        if (entityManager != null)
        {
            // Play the alien death sound
            entityManager.PlayAlienDeathSound();
        }
        else
        {
            Debug.LogError("EntityManager is null. Cannot play alien death sound.");
        }

        // Deactivate the game object before destroying it
        gameObject.SetActive(false);

        // Destroy the game object
        Destroy(gameObject);
    }










    
    // OnDrawGizmos for visualization of path and nodes
    void OnDrawGizmos()
    {
        if (JSONManager.gameData.AlienStats.PathFindingSettings.DisplayNodeGizmos)
        {
            // Draw nodes
            foreach (var row in nodeManager.nodes)
            {
                foreach (Node node in row)
                {
                    if (node.nodeEnabled)
                    {
                        Gizmos.color = Color.green;
                        Gizmos.DrawCube(new Vector2(node.position.x, node.position.y), Vector2.one * 0.5f);
                    }
                    else
                    {
                        Gizmos.color = Color.red;
                        Gizmos.DrawCube(new Vector2(node.position.x, node.position.y), Vector2.one * 0.5f);
                    }
                }
            }

            // Draw the current path
            if (path != null && path.Count > 0)
            {
                // Draw the path in blue
                for (int i = 0; i < path.Count; i++)
                {
                    Gizmos.color = Color.blue;
                    Gizmos.DrawCube(new Vector2(path[i].position.x, path[i].position.y), Vector2.one * 0.5f);
                }
            }
        }
    }
}
