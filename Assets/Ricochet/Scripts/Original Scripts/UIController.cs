using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI p1HealthText;
    [SerializeField] private TextMeshProUGUI p1ScoreText;
    [SerializeField] private TextMeshProUGUI p2HealthText;
    [SerializeField] private TextMeshProUGUI p2ScoreText;
    [SerializeField] private TextMeshProUGUI p3HealthText;
    [SerializeField] private TextMeshProUGUI p3ScoreText;
    [SerializeField] private TextMeshProUGUI p4HealthText;
    [SerializeField] private TextMeshProUGUI p4ScoreText;

    [SerializeField] private GameObject endScreen;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject[] playerPanels;

    [SerializeField] private TextMeshProUGUI finalScores;
    [SerializeField] private TextMeshProUGUI winner;
    


    private void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        PlayerShip.OnTakeDamage += UpdateHealthText;
        PlayerShip.OnIncreaseScore += UpdateScoreText;
        EndManager.OnGameOver += DisplayEndScreen;
    }

    public void Dispose()
    {
        PlayerShip.OnTakeDamage -= UpdateHealthText;
        PlayerShip.OnIncreaseScore -= UpdateScoreText;
        EndManager.OnGameOver -= DisplayEndScreen;
    }

    public void UpdateHealthText(int newHealth)
    {
        
    }

    public void UpdateScoreText(int newScore)
    {
        
    }

    public void DisplayHUD()
    {
        hud.SetActive(true);
        /*for(int i=0; i<players.Count; i++)
        {
            players[i].GetHUDPanel().SetActive(true);
        }
        startScreen.SetActive(false);*/
    }

    public void DisplayEndScreen(List<PlayerShip> players)
    {
        hud.SetActive(false);
        endScreen.SetActive(true);
        List<int> scores = new List<int>();
        finalScores.SetText("Final Scores: ");
/*        foreach (PlayerShip player in players)
        {
            scores.Add(player.GetScore());
            scores.Sort();
            scores.Reverse();
            //finalScores.SetText(finalScores.text + "\nPlayer: " + player.GetPlayerID() + " ")
        }*/
    }

    public GameObject ClaimPlayerPanel(int playerNum)
    {
        GameObject playerPanel = playerPanels[playerNum - 1];
        playerPanel.SetActive(true);
        return playerPanel;
    }
}