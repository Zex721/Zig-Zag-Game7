using UnityEngine;
using UnityEngine.SceneManagement; // Sahneyi yeniden yüklemek için

public class ZigZagPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector3 direction;

    // Yerden düþme için sýnýr deðeri (örnek: -1f)
    public float fallThreshold = -1f;

    void Start()
    {
        direction = Vector3.forward;
    }

    void Update()
    {
        transform.position += direction * moveSpeed * Time.deltaTime;

        if (Input.GetMouseButtonDown(0))
        {
            if (direction == Vector3.right)
                direction = Vector3.forward;
            else
                direction = Vector3.right;
        }

       
    }

    

}
