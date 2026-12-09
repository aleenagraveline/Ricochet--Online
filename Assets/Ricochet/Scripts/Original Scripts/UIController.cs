using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject endScreen;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject[] playerPanels;

    [SerializeField] private TextMeshProUGUI finalScores;
    [SerializeField] private TextMeshProUGUI winner;

    private void Awake()
    {
        Initialize();
    }

    private void OnDestroy()
    {
        Dispose();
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

    public void UpdateHealthText(int newHealth, int playerNum)
    {
        TextUpdater updater = playerPanels[playerNum-1].GetComponent<TextUpdater>();
        updater.SetHealthText(newHealth);
    }

    public void UpdateScoreText(int newScore, int playerNum)
    {
        TextUpdater updater = playerPanels[playerNum-1].GetComponent<TextUpdater>();
        updater.SetScoreText(newScore);
    }

    public void DisplayEndScreen(List<PlayerShip> players, int winnerNum)
    {
        hud.SetActive(false);
        endScreen.SetActive(true);
        finalScores.SetText("Final Scores: ");
        foreach (PlayerShip player in players)
        {
            finalScores.SetText(finalScores.text + "\nPlayer {0}: {1}", player.GetSetup().GetPlayerNum(), player.GetScore());
        }

        winner.SetText("PLAYER {0} WINS!", winnerNum);
    }

    public GameObject ClaimPlayerPanel(int playerNum)
    {
        GameObject playerPanel = playerPanels[playerNum - 1];
        playerPanel.SetActive(true);
        return playerPanel;
    }
}