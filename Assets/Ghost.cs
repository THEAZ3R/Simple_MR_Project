using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Ghost : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animator animator;
    public float speed = 1f;
    public float eatDistance = 0.3f;

    void Start()
    {
        // Si l'agent n'est pas assigné dans l'inspecteur
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();

            // Vérifier si le composant NavMeshAgent existe
            if (agent == null)
            {
                Debug.LogError("NavMeshAgent component not found on " + gameObject.name);
            }
        }
    }

    public GameObject GetClosestOrb()
    {
        GameObject closest = null;
        float minDistance = Mathf.Infinity;
        List<GameObject> orbs = OrbSpawner.instance.spawnedOrbs;

        foreach (GameObject orb in orbs)
        {
            // ← FIXED: Changed 'item' to 'orb'
            float d = Vector3.Distance(transform.position, orb.transform.position);
            if (d < minDistance)
            {
                minDistance = d;
                closest = orb; // ← FIXED: Changed 'item' to 'orb'
            }
        }

        if (minDistance < eatDistance)
        {
            OrbSpawner.instance.DestroyOrb(closest);
        }

        return closest; // ← Only one return statement needed
    }

    void Update()
    {
        if (!agent.enabled)
            return;

        // Vérifier si l'agent est valide
        if (agent == null)
            return;

        // Vérifier si la caméra principale existe
        if (Camera.main == null)
        {
            Debug.LogWarning("Main camera not found!");
            return;
        }

        GameObject closestOrb = GetClosestOrb();

        if (closestOrb != null)
        {
            Vector3 orbTargetPosition = closestOrb.transform.position;
            agent.SetDestination(orbTargetPosition);
            agent.speed = speed;
        }
        else
        {
            // Position de la caméra principale (le joueur)
            Vector3 playerTargetPosition = Camera.main.transform.position;

            // Définir la destination
            agent.SetDestination(playerTargetPosition);

            // Définir la vitesse
            agent.speed = speed;
        }
    }

    public void Kill()
    {
        // Désactiver l'agent pour arrêter le mouvement
        if (agent != null)
            agent.enabled = false;

        // Désactiver le collider pour éviter les hits multiples
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        animator.SetTrigger("Death");

        // Détruire après la durée de l'animation
        float destroyDelay = 2f;
        Invoke("DestroyGhost", destroyDelay);
    }

    public void DestroyGhost()
    {
        Destroy(gameObject);
    }
}