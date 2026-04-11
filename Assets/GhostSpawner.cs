using Meta.XR.MRUtilityKit;
using UnityEngine;

public class GhostSpawner : MonoBehaviour
{
    public float spawnTimer = 1f;
    public GameObject prefabToSpawn;
    public MRUKAnchor.SceneLabels spawnLabels;
    public float normalOffset;
    public float minEdgeDistance = 0.1f;

    private float timer;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        // Wait for MRUK to be ready
        if (!MRUK.Instance || !MRUK.Instance.IsInitialized)
            return;

        timer += Time.deltaTime;

        if (timer > spawnTimer)
        {
            SpawnGhost();
            timer -= spawnTimer;
        }
    }

    public void SpawnGhost()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        if (room == null)
        {
            Debug.LogWarning("No current room found");
            return;
        }

        // Fixed: Use new LabelFilter constructor instead of deprecated LabelFilter.Included
        bool success = room.GenerateRandomPositionOnSurface(
            MRUK.SurfaceType.VERTICAL,
            minEdgeDistance,
            new LabelFilter(spawnLabels),  // Fixed this line
            out Vector3 pos,
            out Vector3 norm
        );

        if (!success)
        {
            Debug.LogWarning("Failed to generate random position on surface");
            return;
        }

        Vector3 randomPositionNormalOffset = pos + norm * normalOffset;

        Instantiate(prefabToSpawn, randomPositionNormalOffset, Quaternion.identity);
    }
}