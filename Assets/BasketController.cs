using UnityEngine;

public class BasketController : MonoBehaviour
{
    [SerializeField] private Transform[] gridCenters;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float basketY = 0.6f;
    [SerializeField] private float moveSpeed = 22f;
    [SerializeField] private float minX = -2.1f;
    [SerializeField] private float maxX = 2.1f;
    [SerializeField] private float minZ = -2.1f;
    [SerializeField] private float maxZ = 2.1f;

    private Vector3 targetPosition;
    private bool canMove = true;

    private void Start()
    {
        if (gridCenters != null && gridCenters.Length > 0)
        {
            int centerIndex = Mathf.Clamp(gridCenters.Length / 2, 0, gridCenters.Length - 1);
            Vector3 startPos = gridCenters[centerIndex].position;
            targetPosition = new Vector3(startPos.x, basketY, startPos.z);
            transform.position = targetPosition;
        }
        else
        {
            targetPosition = new Vector3(
                Mathf.Clamp(transform.position.x, minX, maxX),
                basketY,
                Mathf.Clamp(transform.position.z, minZ, maxZ)
            );
            transform.position = targetPosition;
        }
    }

    private void Update()
    {
        if (!canMove) return;

        if (TryGetPointerPosition(out Vector2 screenPos))
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, groundMask))
            {
                Vector3 snapped = SnapToGrid(hit.point);
                targetPosition = new Vector3(snapped.x, basketY, snapped.z);
            }
        }

        transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    private bool TryGetPointerPosition(out Vector2 screenPos)
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                screenPos = touch.position;
                return true;
            }
        }

        if (Input.GetMouseButton(0))
        {
            screenPos = Input.mousePosition;
            return true;
        }

        screenPos = Vector2.zero;
        return false;
    }

    private Vector3 SnapToGrid(Vector3 hitPoint)
    {
        if (gridCenters == null || gridCenters.Length == 0)
        {
            return new Vector3(
                Mathf.Clamp(hitPoint.x, minX, maxX),
                basketY,
                Mathf.Clamp(hitPoint.z, minZ, maxZ)
            );
        }

        Transform closest = gridCenters[0];
        float minSqrDist = GetHorizontalSqrDistance(hitPoint, closest.position);

        for (int i = 1; i < gridCenters.Length; i++)
        {
            Transform cell = gridCenters[i];
            float sqrDist = GetHorizontalSqrDistance(hitPoint, cell.position);
            if (sqrDist < minSqrDist)
            {
                minSqrDist = sqrDist;
                closest = cell;
            }
        }

        return new Vector3(
            Mathf.Clamp(closest.position.x, minX, maxX),
            basketY,
            Mathf.Clamp(closest.position.z, minZ, maxZ)
        );
    }

    private float GetHorizontalSqrDistance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return dx * dx + dz * dz;
    }

    public void SetCanMove(bool state)
    {
        canMove = state;
    }
}