using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class PlayerProjectile : NetworkBehaviour
{
    [SerializeField] private float speed;
    private float top = 5.85f;
    private float bottom = -4.4f;
    private bool ricochet = false;

    private PlayerShip owner;

    // Server time the bullet was spawned. Sent to clients inside the spawn message.
    [SyncVar] private double spawnTime;

    // Ignore unrealistic catch-up times (e.g. the network clock hasn't synced yet)
    private const float MaxCatchUp = 1f;

    // Runs on the server before the spawn message is sent, so spawnTime goes out with it
    public override void OnStartServer()
    {
        spawnTime = NetworkTime.time;
    }

    // Runs on each machine when the bullet appears there
    public override void OnStartClient()
    {
        // The host shares the server's copy, which is already in the right place
        if (isServer) return;

        // NetworkTime.time is Mirror's estimate of the server's clock, shared by all machines
        float elapsed = (float)(NetworkTime.time - spawnTime);
        elapsed = Mathf.Clamp(elapsed, 0f, MaxCatchUp);

        Extrapolate(elapsed);
    }

    // Move the bullet along its path as if it had been flying for 'seconds',
    // including bouncing off the top if it would have already reached it
    private void Extrapolate(float seconds)
    {
        float distance = speed * seconds;
        Vector3 pos = transform.position;

        if (!ricochet)
        {
            float distanceToTop = top - pos.y;
            if (distance < distanceToTop)
            {
                pos.y += distance;               // still on the way up
            }
            else
            {
                ricochet = true;                 // would already have bounced
                pos.y = top - (distance - distanceToTop);
            }
        }
        else
        {
            pos.y -= distance;                   // already on the way down
        }

        transform.position = pos;
    }

    void Update()
    {
        if(transform.position.y >= top)
        {
            ricochet = true;
        }
        else if(transform.position.y <= bottom)
        {
            Destruct();
        }

        if (ricochet)
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
        }
    }

    public void Destruct()
    {
        if (isServer)
            NetworkServer.Destroy(gameObject);
    }

    public void SetOwner(PlayerShip ship)
    {
        owner = ship;
    }

    public PlayerShip GetOwner()
    {
        return owner;
    }

    public bool GetRicochet()
    {
        return ricochet;
    }

    [ServerCallback]
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent<PlayerShip>(out PlayerShip playerShip) && ricochet)
        {
            if(playerShip != owner)
            {
                if(owner != null)
                {
                    owner.AddToScore(1);
                }

                if(playerShip != null)
                {
                    playerShip.TakeDamage(1);
                    Destruct();
                }
            }
        }
    }
}
