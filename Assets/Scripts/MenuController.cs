using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField]
    private GameObject menuPanel;

    [SerializeField]
    private EnemyAI enemyAI;

    [SerializeField]
    private PlayerController player2Controller;

    void Start()
    {
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
        AudioManager.instance.PlayMenuMusic();
    }

    public void SelectSinglePlayer()
    {
        enemyAI.enabled = true;
        player2Controller.enabled = false;
        StartGame();
    }

    public void SelectTwoPlayers()
    {
        enemyAI.enabled = false;
        player2Controller.enabled = true;
        StartGame();
    }

    private void StartGame()
    {
        AudioManager.instance.StopMusic();
        AudioManager.instance.PlayBackgroundMusic();
        menuPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
