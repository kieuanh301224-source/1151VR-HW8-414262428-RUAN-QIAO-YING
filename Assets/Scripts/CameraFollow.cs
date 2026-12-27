using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    private float startY;

    void Start()
    {
        startY = transform.position.y;
    }

    void LateUpdate()
    {
        if (player != null)
        {
            float y = Mathf.Max(startY, player.position.y + 1f);
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
        }
    }
}
