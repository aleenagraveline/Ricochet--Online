using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using Mirror;

public class EndManager : NetworkBehaviour
{
    [SerializeField] private List<PlayerShip> deadShips = new List<PlayerShip>();

    public static event Action<List<PlayerShip>, int> OnGameOver;

    [SyncVar]
    private int winnerNum;

    [SyncVar(hook = nameof(GameEnded))]
    private bool gameOver;

    private void Awake()
    {
        Initialize();
        gameOver = false;
    }

    private void OnDestroy()
    {
        Dispose();
    }

    public void Initialize()
    {
        PlayerShip.OnShipDeath += AddDeadShip;
    }

    public void Dispose()
    {
        PlayerShip.OnShipDeath -= AddDeadShip;
    }

    // gameEnded = newValue
    // gameNotEnded = oldValue
    void GameEnded(bool gameNotEnded, bool gameEnded)
    {
        if(gameEnded)
        {
            OnGameOver?.Invoke(GetAllShips(), winnerNum);
        }
    }

    void Update()
    {
        if(!gameOver && NetworkServer.active && deadShips.Count >= NetworkManager.singleton.numPlayers - 1 && NetworkManager.singleton.numPlayers >= 2)
        {
            Dispose();
            Debug.Log("Game Over");
            winnerNum = GetWinnerNum(); 
            gameOver = true;
        }
    }

    private int GetWinnerNum()
    {
        foreach (PlayerShip ship in GetAllShips())
        {
            if (!ship.GetIsDead())
                return ship.GetSetup().GetPlayerNum();
        }

        return deadShips[deadShips.Count - 1].GetSetup().GetPlayerNum();
    }

    public void AddDeadShip(PlayerShip ship)
    {
        deadShips.Add(ship);
    }

    private List<PlayerShip> GetAllShips()
    {
        var ships = new List<PlayerShip>(
            FindObjectsByType<PlayerShip>(FindObjectsInactive.Include));
        ships.Sort((a, b) => b.GetScore().CompareTo(a.GetScore())); 

        return ships;
    }

    public void RestartGame()
    {
        if (!NetworkServer.active) return;

        NetworkManager.singleton.ServerChangeScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
