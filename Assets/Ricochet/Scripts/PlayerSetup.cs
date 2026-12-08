using UnityEngine;
using Mirror;

public class PlayerSetup : NetworkBehaviour
{
    [SyncVar]
    private int playerNum;

    [SyncVar(hook = nameof(SyncPlayerColor))]
    private Color playerColor;

    private PlayerProjectile playerBullet;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void SyncPlayerColor(Color oldColor, Color newColor)
    {
        sr.color = newColor;
    }

    public Color GetPlayerColor()
    {
        return playerColor;
    }

    public void SetPlayerColor(Color color)
    {
        playerColor = color;
    }

    public int GetPlayerNum()
    {
        return playerNum;
    }

    public void SetPlayerNum(int num)
    {
        playerNum = num;
    }

    public PlayerProjectile GetBullet()
    {
        return playerBullet;
    }

    public void SetPlayerBullet(PlayerProjectile bullet)
    {
        playerBullet = bullet;
    }
}
