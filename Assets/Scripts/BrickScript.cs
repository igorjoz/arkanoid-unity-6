using UnityEngine;

public class BrickScript : MonoBehaviour
{
    public int life = 1;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            life--;

            if (life <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    public void SetBrick(int life)
    {
        this.life = life;

        if (life <= 0)
        {
            Destroy(gameObject);
        }

        SetBrickColor();
    }

    public void SetBrickColor()
    {
        Renderer renderer = GetComponent<Renderer>();
        Color[] colors = { Color.white, Color.blue, Color.red, Color.green };
        int colorIndex = Mathf.Clamp(life - 1, 0, colors.Length - 1);
        renderer.material.color = colors[colorIndex];
    }
}
