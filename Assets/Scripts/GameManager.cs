using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //Instancja naszego Game Managera
    public static GameManager instance;

    //Lista cegie³ek
    public List<GameObject> bricks = new List<GameObject>();
    //Skrypt naszej kulki
    public BallScript ball;
    //czy gra trwa
    bool isGameRunning = false;
    public GameObject brick;


    public int[,] bricksArray = new int[,] {
        {0,0,0,0,2,0,0,0,0},
        {0,0,0,1,2,1,0,0,0},
        {0,0,2,2,2,2,2,0,0},
        {0,1,1,1,2,1,1,1,0},
        {0,0,0,0,2,0,0,0,0}
    };

    void Start()
    {
        GenerateBricks(bricksArray);

        //Przypisanie obiektu do instancji, stworzeie Singletona
        if (instance == null)
        {
            instance = this.gameObject.GetComponent<GameManager>();
        }

        //Pobranie wszystkich mo¿liwych cegie³ek, szukamy ich po tagu Brick i robimy z nich listê
        bricks.AddRange(GameObject.FindGameObjectsWithTag("Brick"));

        Debug.Log(bricks.Count);
    }

    // Update is called once per frame
    void Update()
    {
        bricks.RemoveAll(b => b == null);

        if (Input.GetKey(KeyCode.Space) && !isGameRunning)
        {
            ball.ThrowBall();
            isGameRunning = true;
        }

        if (bricks.Count == 0 && isGameRunning)
        {
            EndGame(true);
        }

        if (!isGameRunning && Input.GetKey(KeyCode.R))
        {
            SceneManager.LoadScene(0);
        }

        Debug.Log(bricks.Count);
    }

    public void EndGame(bool isWin)
    {
        isGameRunning = false;
        string endGameText = isWin ? "You won! c:" : "Loser :)";
        Debug.Log(endGameText);
        ball.StopBall();
    }

    public void GenerateBricks(int[,] array)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                if (array[i, j] == 0) continue;
                Vector3 pos = new Vector3((-(array.GetLength(1) / 2) + (j * 1)), (4 - i * 0.3f), 0);
                GameObject b = Instantiate(brick, pos, Quaternion.identity);
                b.transform.parent = gameObject.transform;
                b.GetComponent<BrickScript>().SetBrick(array[i, j]);
            }
        }
        GameManager.instance.bricks.AddRange(GameObject.FindGameObjectsWithTag("Brick"));
    }
}
