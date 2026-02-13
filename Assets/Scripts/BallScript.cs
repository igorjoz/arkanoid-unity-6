using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //ThrowBall();
    }

    public void ThrowBall()
    {
        float x = Random.Range(0, 2) == 0 ? -1 : 1;
        rb.linearVelocity = new Vector3(x * speed, speed, 0f);
    }

    public void StopBall()
    {
        rb.linearVelocity = new Vector3(0f, 0f, 0f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BottomWall"))
        {
            Debug.Log("You lost the game :c");
            StopBall();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
