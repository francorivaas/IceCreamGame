using UnityEngine;

public class IceCreamBall : MonoBehaviour
{
    public IceCreamColor color;
    public float fallSpeed = 5f;

    private bool collected = false;

    void Update()
    {
        if (!collected)
        {
            transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Cone"))
        {
            collected = true;

            bool correct = GameManager.Instance.orderManager.CheckColor(color);

            if (correct)
            {
                AttachToCone(collision.transform);
            }
            else
            {
                GameManager.Instance.playerState.LoseLife();
                Destroy(gameObject);
            }
        }
    }

    void AttachToCone(Transform cone)
    {
        Transform stackPoint = cone.GetComponent<ConeStack>().GetNextPoint();

        transform.SetParent(stackPoint, false);
        transform.localPosition = Vector3.zero;
    }
}