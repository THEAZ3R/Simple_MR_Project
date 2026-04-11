using UnityEngine;

public class RayGun : MonoBehaviour
{
    public LayerMask layerMask;
    public OVRInput.RawButton shootingButton;
    public LineRenderer linePrefab;
    public Transform shootingPoint;
    public float maxLineDistance = 5f;
    public float lineShowTimer = 0.3f;
    public AudioSource source;
    public AudioClip shootingAudioClip;
    public GameObject rayImpactPrefab;

    void Update()
    {
        if (OVRInput.GetDown(shootingButton))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        // Play audio if both source and clip are assigned
        if (source != null && shootingAudioClip != null)
        {
            source.PlayOneShot(shootingAudioClip);
        }

        Ray ray = new Ray(shootingPoint.position, shootingPoint.forward);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, maxLineDistance, layerMask);
        Vector3 endPoint;

        if (hasHit)
        {
            endPoint = hit.point;
            Ghost ghost = hit.transform.GetComponentInParent<Ghost>();
            if (ghost)
            {
                hit.collider.enabled = false;
                ghost.Kill();
            }
            else
            {
                Quaternion rayImpactRotation = Quaternion.LookRotation(-hit.normal);
                GameObject rayImpact = Instantiate(rayImpactPrefab, hit.point, rayImpactRotation);
                Destroy(rayImpact, 1f);
            }
              
        
    }
        else
        {
            endPoint = shootingPoint.position + shootingPoint.forward * maxLineDistance;
        }

        // Check if linePrefab is assigned
        if (linePrefab != null)
        {
            LineRenderer line = Instantiate(linePrefab);
            line.positionCount = 2;
            line.SetPosition(0, shootingPoint.position);
            line.SetPosition(1, endPoint);

            Destroy(line.gameObject, lineShowTimer);
        }
        else
        {
            Debug.LogWarning("LinePrefab is not assigned in the RayGun script!");
        }
    }

    // Optional: Visualize the ray in the Scene view for debugging
    private void OnDrawGizmosSelected()
    {
        if (shootingPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(shootingPoint.position, shootingPoint.forward * maxLineDistance);
        }
    }
}