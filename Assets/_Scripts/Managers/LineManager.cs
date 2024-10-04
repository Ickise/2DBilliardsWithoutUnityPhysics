using UnityEngine;

public class LineManager : MonoBehaviour
{
    public static LineManager instance;
    
    [SerializeField] private LineRenderer lineRenderer;

    [SerializeField] private Camera mainCamera;

    private int segmentCount = 2;
    private Vector2[] segments;

    [SerializeField] private Transform whiteBallTransform;

    private void Awake()
    {
        PreInitialize();
    }
    private void PreInitialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        segments = new Vector2[segmentCount];
    }

    public void EnableTrail(bool enable)
    {
        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0)); // changer le z
        lineRenderer.enabled = enable;

        lineRenderer.positionCount = segmentCount;

        segments[0] = whiteBallTransform.position;
        lineRenderer.SetPosition(0, whiteBallTransform.position);

        segments[1] = mousePosition;
        lineRenderer.SetPosition(1, mousePosition);
    }
}