using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game;
using System;
using Mirror;
using UnityEngine.InputSystem;
using System.Threading;

public class PlayerShip : NetworkBehaviour
{
	[SerializeField] private float speed = 5f;
	[SerializeField] private float firingDelay;

	[SyncVar(hook = nameof(OnHealthChanged))]
	[SerializeField] private int health;

	[SyncVar(hook = nameof(OnScoreChanged))]
	[SerializeField] private int score;

	public static event Action<int, int> OnTakeDamage;
	public static event Action<int, int> OnIncreaseScore;
	public static event Action<PlayerShip> OnShipDeath;

	[SyncVar(hook = nameof(DisableShip))]
	private bool isDead = false;

	private bool canShoot = false;

	private float leftLimit = -9.9f;
	private float rightLimit = 9.9f;

	private float fireTimer;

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
		fireTimer = firingDelay;
	}

	public void EnableShooting()
	{
		canShoot = true;
	}

	public void DisableShooting()
	{
		canShoot = false;
	}

	private void WaitForFiringDelay()
	{
		fireTimer -= Time.deltaTime;
		if(fireTimer <= 0)
		{
			EnableShooting();
			fireTimer = firingDelay;
		}
	}

	[Command]
	void CmdShoot()
    {
		Vector3 spawnPos = new Vector3(transform.position.x, -2.36f, transform.position.z);

		PlayerProjectile bullet = Instantiate(setup.GetBullet());
		bullet.transform.position = spawnPos;
		bullet.SetOwner(this);

		NetworkServer.Spawn(bullet.gameObject);
	}

	// isDisabled = isDead changed to true
	// isEnabled = old value was isDead = false
	void DisableShip(bool isEnabled, bool isDisabled)
    {
		if(isDisabled)
        {
			GetComponent<SpriteRenderer>().enabled = false;
			GetComponent<Collider2D>().enabled = false;
		}
    }

	// Update is called once per frame
	void Update()
	{
		if (!isLocalPlayer) return;

		if (!isDead)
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

			if (canShoot && shootAction.WasPressedThisFrame())
			{
				CmdShoot();
				DisableShooting();
				WaitForFiringDelay();
			}
			else if(!canShoot)
			{
				WaitForFiringDelay();
			}
		}

	}

	void OnHealthChanged(int oldHealth, int newHealth)
    {
		OnTakeDamage?.Invoke(health, setup.GetPlayerNum());
	}

	void OnScoreChanged(int oldScore, int newScore)
    {
		OnIncreaseScore?.Invoke(score, setup.GetPlayerNum());
	}

	public void TakeDamage(int amount)
	{
		health -= amount;
		if (health <= 0)
		{
			Die();
		}
	}

	public void Die()
    {
		OnShipDeath?.Invoke(this);
		isDead = true;
    }

	public void AddToScore(int amount)
	{
		score += amount;
	}

	public int GetScore()
    {
		return score;
    }

	public int GetHealth()
    {
		return health;
    }

	public PlayerSetup GetSetup()
    {
		return setup;
    }

	public void ShowInitialStats()
	{
		OnTakeDamage?.Invoke(health, setup.GetPlayerNum());
		OnIncreaseScore?.Invoke(score, setup.GetPlayerNum());
	}

	public bool GetIsDead()
	{
		return isDead;
	}
}
