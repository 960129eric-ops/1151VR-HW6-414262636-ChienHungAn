using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 6f;
    [SerializeField] private float destroyY = -2f;

    public void SetSpeed(float speed)
    {
        fallSpeed = speed;
    }

    private void Update()
    {
        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Basket")) return;

        if (CompareTag("Apple"))
        {
            if (GameDirector.Instance != null) GameDirector.Instance.CollectApple();
            Destroy(gameObject);
        }
        else if (CompareTag("Bomb"))
        {
            if (GameDirector.Instance != null) GameDirector.Instance.HitBomb();
            Destroy(gameObject);
        }
    }
}