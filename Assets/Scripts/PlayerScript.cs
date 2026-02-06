using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

public class PlayerScript : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;

    void Start()
    {
        
    }

    void Update()
    {
        Move();
    }

    private void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float speedDirection = x * speed * Time.deltaTime;
        transform.position += new Vector3(speedDirection, 0, 0);
    }
}
