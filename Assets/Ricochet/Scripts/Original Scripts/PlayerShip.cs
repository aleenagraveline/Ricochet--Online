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

	[SyncVar(hook = nameof(OnHealthChanged))]
	[SerializeField] private int health;

	[SyncVar(hook = nameof(OnScoreChanged))]
	[SerializeField] private int score;

	public static event Action<int> OnTakeDamage;
	public static event Action<int> OnIncreaseScore;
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
		}

	}

	void OnHealthChanged(int oldHealth, int newHealth)
    {
		//health = newHealth;
    }

	void OnScoreChanged(int oldScore, int newScore)
    {
		//score = newScore;
    }

	void Start()
    {
		OnTakeDamage?.Invoke(health);
		OnIncreaseScore?.Invoke(score);
	}

	public void TakeDamage(int amount)
	{
		health -= amount;
		OnTakeDamage?.Invoke(health);
		if (health == 0)
		{
			Die();
		}
	}

	public void Die()
    {
		OnShipDeath?.Invoke(this);
		gameObject.SetActive(false);
		isDead = true;
    }

	public void AddToScore(int amount)
	{
		score += amount;
		OnIncreaseScore?.Invoke(score);
	}
}
