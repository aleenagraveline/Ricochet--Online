using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;
using System;
using Mirror;
using UnityEngine.InputSystem;

public class PlayerShip : NetworkBehaviour
{
	[SerializeField] private float speed = 5f;
	[SerializeField] private int health;

	public static event Action<string, int> OnTakeDamage;
	public static event Action<string, int> OnIncreaseScore;
	public static event Action<PlayerShip> OnShipDeath;

	private bool isDead = false;
	private bool canShoot = false;

	private float leftLimit = -9.9f;
	private float rightLimit = 9.9f;

	private PlayerSetup setup;

	// Actions from the project-wide Input Actions asset (Assets/InputSystem_Actions).
	// Unity enables these automatically when the game starts.
	private InputAction moveAction;
	private InputAction shootAction;

	void Awake()
	{
		EnableShooting();
		setup = GetComponent<PlayerSetup>();

		moveAction = InputSystem.actions.FindAction("Player/Move");
		shootAction = InputSystem.actions.FindAction("Player/Shoot");
	}

    /*public void Initialize()
    {
		StartManager.OnStartGame += EnableShooting;
    }

	public void Dispose()
    {
		StartManager.OnStartGame -= EnableShooting;
    }*/

	public void EnableShooting()
	{
		canShoot = true;
	}

	[Command]
	void CmdShoot()
    {
		Vector3 spawnPos = new Vector3(transform.position.x, -4.3f, transform.position.z);

		PlayerProjectile bullet = Instantiate(setup.GetBullet());
		bullet.transform.position = spawnPos;
		bullet.SetOwner(this);

		NetworkServer.Spawn(bullet.gameObject);
	}

	// Update is called once per frame
	void Update()
	{
		if (!isLocalPlayer) return;

		if (canShoot && !isDead)
		{
			Vector2 playerInput = moveAction.ReadValue<Vector2>();

			transform.position += Vector3.right * playerInput.x * speed * Time.deltaTime;
			if (transform.position.x <= leftLimit)
			{
				transform.position = new Vector3(rightLimit, transform.position.y, transform.position.z);
			}
			else if (transform.position.x >= rightLimit)
			{
				transform.position = new Vector3(leftLimit, transform.position.y, transform.position.z);
			}

			if (shootAction.WasPressedThisFrame())
			{
				CmdShoot();
			}

			/*if (health == 0)
			{
				Die();
			}*/
		}

	}

	/*void Start()
    {
		SetScore(0);
		SetInputPrefix(PlayerID);
		OnTakeDamage?.Invoke(GetInputPrefix(), health);
		OnIncreaseScore?.Invoke(GetInputPrefix(), GetScore());
	}

	public void TakeDamage(int amount)
	{
		health -= amount;
		OnTakeDamage?.Invoke(GetInputPrefix(), health);
	}

	public void Die()
    {
		OnShipDeath?.Invoke(this);
		gameObject.SetActive(false);
		isDead = true;
		Dispose();
    }

	public void AddToScore(int amount)
	{
		SetScore(GetScore() + amount);
		OnIncreaseScore?.Invoke(GetInputPrefix(), GetScore());
	}*/
}
