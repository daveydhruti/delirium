using UnityEngine;

public class emitterLaser : MonoBehaviour
{
    public LineRenderer lineRenderer;
    [SerializeField] private float maxDistance = 200f;
    public AudioSource audioSource;
    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        EmitBeam(transform.position, transform.forward);
    }
    void Update() {
        audioSource.Play();
        EmitBeam(transform.position, transform.forward);
    }

public void EmitBeam(Vector3 startPosition, Vector3 direction)
{
    

    lineRenderer.SetPosition(0, startPosition);

    if (Physics.Raycast(startPosition, direction, out RaycastHit hit, maxDistance)){
        Receiver receiver = hit.collider.GetComponent<Receiver>();
        if (receiver != null)
        {
            receiver.HitByBeam();
        }

        if (hit.collider.CompareTag("Emitter"))
        {
            Emitter hitEmitter = hit.collider.GetComponent<Emitter>();
            if (hitEmitter != null && hitEmitter.isPlaced)
            {
                hitEmitter.HandleLaserHit(this, hit.point);
            }
        }
        else
        {
            lineRenderer.SetPosition(1, hit.point);
        }
    }
    else
    {
        lineRenderer.SetPosition(1, startPosition + direction * maxDistance);
    }
}
}
