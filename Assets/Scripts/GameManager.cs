using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField]
    private CameraShake cameraShake;
    private TextMeshProUGUI scoreText;

    public static readonly Color[] playerColors =
    {
        new Color32(64, 179, 255, 255),
        new Color32(255, 197, 83, 255),
    };

    private static int[] scores = { 0, 0 };

    [SerializeField]
    private GameObject ballPrefab;
    public List<GameObject> balls = new List<GameObject>();
    public List<GameObject> threats = new List<GameObject>();
    private int collisionCount = 0;

    [SerializeField]
    private GameObject powerPickupPrefab;

    [SerializeField]
    private GameObject arrowPrefab;

    [SerializeField]
    private float powerSpawnIntervalSec = 15f;

    void Awake()
    {
        instance = this;

        scoreText = GameObject.Find("Canvas/Score").GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        ResetGame();
        StartCoroutine(PowerSpawner());
    }

    private IEnumerator PowerSpawner()
    {
        while (true)
        {
            yield return new WaitForSeconds(powerSpawnIntervalSec);

            Instantiate(powerPickupPrefab, new Vector3(-20f, 0, 0), Quaternion.identity);
        }
    }

    private void AddBall()
    {
        GameObject ballInstance = Instantiate(ballPrefab, Vector3.zero, Quaternion.identity);
        balls.Add(ballInstance);
        AcknowledgeThreat(ballInstance);
        AudioManager.instance.NewBall();
    }

    public void AcknowledgeThreat(GameObject threat)
    {
        threats.Add(threat);
    }

    private void ResetGame()
    {
        foreach (GameObject threat in threats)
        {
            if (threat == null)
                continue;

            Destroy(threat);
        }
        balls.Clear();
        threats.Clear();
        AddBall();
        collisionCount = 0;
    }

    public void BallCollision()
    {
        collisionCount++;

        if (collisionCount % 10 == 0)
        {
            AddBall();
        }

        StartCoroutine(cameraShake.Shake(0.05f, 0.05f));
        AudioManager.instance.Collision();
    }

    public void ScoreGoal(int playerId)
    {
        AudioManager.instance.Score();
        StartCoroutine(cameraShake.Shake(0.2f, 0.3f));

        scores[playerId]++;
        scoreText.text = $"{scores[0]} | {scores[1]}";
        ResetGame();
    }
}
