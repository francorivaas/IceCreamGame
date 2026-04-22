using UnityEngine;

public class ConeController : MonoBehaviour
{
    public float speed = 10f;
    public float limitX = 8f;

    void Update()
    {
        if (!GameManager.Instance.isPlaying) return;

        float move = Input.GetAxis("Horizontal");
        Vector3 pos = transform.position;
        pos.x += move * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);

        transform.position = pos;
    }
}