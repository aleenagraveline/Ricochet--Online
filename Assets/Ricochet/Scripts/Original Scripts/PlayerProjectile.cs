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
