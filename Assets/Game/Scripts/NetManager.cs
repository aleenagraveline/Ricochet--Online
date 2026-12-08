using Mirror;
using UnityEngine;

namespace Game
{
    public class NetManager : NetworkManager
    {
		[SerializeField] private Color[] playerColors;
		[SerializeField] private PlayerProjectile[] playerBullets;

		public override void OnStartHost()
		{
			base.OnStartHost();
			Debug.Log("Host Started");
		}

		public override void OnServerAddPlayer(NetworkConnectionToClient conn)
		{
			base.OnServerAddPlayer(conn);

			PlayerSetup setup = conn.identity.GetComponent<PlayerSetup>();

			setup.SetPlayerNum(numPlayers);
			setup.SetPlayerColor(playerColors[setup.GetPlayerNum() - 1]);
			setup.SetPlayerBullet(playerBullets[setup.GetPlayerNum() - 1]);
		}
	}
}