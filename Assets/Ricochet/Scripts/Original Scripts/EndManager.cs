using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Mirror;

public class EndManager : MonoBehaviour
{
    [SerializeField] private List<PlayerShip> deadShips = new List<PlayerShip>();
    public static event Action<List<PlayerShip>> OnGameOver;

    // "Submit" from the project-wide Input Actions (UI map): Enter on keyboard, A/South on gamepad.
    private InputAction restartAction;

    /*private void Awake()
    {
        restartAction = InputSystem.actions.FindAction("UI/Submit");
        Initialize();
    }

    public void Initialize()
    {
        PlayerShip.OnShipDeath += AddDeadShip;
    }

    public void Dispose()
    {
        PlayerShip.OnShipDeath -= AddDeadShip;
    }

    void Update()
    {
        if(deadShips.Count >= start.GetNumPlayers() - 1)
        {
            OnGameOver?.Invoke(start.GetPlayers());
            Dispose();
            Debug.Log("Game Over");
        }

        // Online, only the host (server) can restart. ServerChangeScene reloads the
        // scene for every connected player; SceneManager.LoadScene would only reload
        // it on this one machine and break the connection.
        if (NetworkServer.active && restartAction.WasPressedThisFrame())
        {
            NetworkManager.singleton.ServerChangeScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddDeadShip(PlayerShip ship)
    {
        deadShips.Add(ship);
    }*/
}
