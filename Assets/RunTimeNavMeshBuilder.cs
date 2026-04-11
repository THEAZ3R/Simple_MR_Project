using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Meta.XR.MRUtilityKit;
using Unity.AI.Navigation;

public class RunTimeNavMeshBuilder : MonoBehaviour
{
    public NavMeshSurface navmeshSurface;

    // Start is called before the first frame update
    void Start()
    {
        navmeshSurface = GetComponent<NavMeshSurface>();

        if (MRUK.Instance != null)
        {
            MRUK.Instance.RegisterSceneLoadedCallback(BuildNavMesh);
        }
        else
        {
            Debug.LogError("MRUK Instance is null!");
        }
    }

    public void BuildNavMesh()
    {
        StartCoroutine(BuildNavMeshRoutine());
    }

    public IEnumerator BuildNavMeshRoutine()
    {
        // Wait for the end of the frame to ensure all objects are loaded
        yield return new WaitForEndOfFrame();

        if (navmeshSurface != null)
        {
            navmeshSurface.BuildNavMesh();
            Debug.Log("NavMesh built successfully");
        }
        else
        {
            Debug.LogError("NavMeshSurface component not found!");
        }
    }
}