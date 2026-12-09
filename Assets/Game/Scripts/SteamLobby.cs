using Mirror;
using Steamworks;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public class SteamLobby : MonoBehaviour
    {
		private Steam steamManager;

		[Header("Chat")]
		[SerializeField] private GameObject lobbyContainer;
        [SerializeField] private TMP_Text chatText;
		[SerializeField] private TMP_InputField inputField;
		[SerializeField] private ScrollRect chatScroll;
        private List<string> messages = new List<string>();
		private Callback<LobbyChatMsg_t> m_LobbyChatMsg; // Chat message
		private Callback<LobbyChatUpdate_t> m_LobbyStatusUpdate; // Chat status update

		[Header("Members")]
		[SerializeField] private TMP_Text membersListText;
		private string lobbyName;

		[Header("Ready")]
		[SerializeField] private Button readyButton;
		[SerializeField] private Button startButton;
		private bool isReady;

		[Header("Start")]
		// Fires on every member's machine when lobby data or any member's data changes
		// (e.g. someone toggles ready, or the host marks the game as started).
		private Callback<LobbyDataUpdate_t> m_LobbyDataUpdate;
		private const string StartedKey = "started";
		private bool hasJoinedGame;

		// This script sits on the Steam object, which survives scene changes (SteamManager calls
		// DontDestroyOnLoad). Once the Game scene loads, the menu UI below is destroyed, but Steam
		// keeps firing lobby callbacks. Unity reports destroyed objects as null, so callbacks check
		// this and skip all UI work instead of throwing NullReferenceExceptions.
		private bool MenuUIGone => membersListText == null;

		private void Awake()
		{
			steamManager = FindAnyObjectByType<Steam>();
			if (steamManager == null) this.enabled = false;
			Steam.OnLobbyJoin += HandleLobbyJoin;
		}

		private void Start()
		{
			m_LobbyChatMsg = Callback<LobbyChatMsg_t>.Create(OnLobbyChatMsg);
			m_LobbyStatusUpdate = Callback<LobbyChatUpdate_t>.Create(OnLobbyStatusUpdate);
			m_LobbyDataUpdate = Callback<LobbyDataUpdate_t>.Create(OnLobbyDataUpdate);
			inputField.onSubmit.AddListener(SendChatMessage);
		}

		private void OnDestroy()
		{
			// The input field may already be destroyed (e.g. when quitting from the Game scene)
			if (inputField != null)
				inputField.onSubmit.RemoveAllListeners();
			Steam.OnLobbyJoin -= HandleLobbyJoin;

			// Stop listening to Steam once this script is gone
			m_LobbyChatMsg?.Dispose();
			m_LobbyStatusUpdate?.Dispose();
			m_LobbyDataUpdate?.Dispose();
		}

		public void SendChatMessage(string msg)
		{
			string message = inputField.text;
			if (string.IsNullOrEmpty(message)) return;
			if (steamManager.ActiveLobbyId == CSteamID.Nil || steamManager.ActiveLobbyId.m_SteamID == 0)
			{
				Debug.LogError("Not in lobby!");
				return;
			}

			// encode message
			byte[] data = Encoding.UTF8.GetBytes(message);

			// send message
			bool success = SteamMatchmaking.SendLobbyChatMsg(steamManager.ActiveLobbyId, data, data.Length);

			if (!success)
			{
				Debug.LogError("Send message fail!");
			}

			inputField.text = "";
			inputField.ActivateInputField();
		}

		public void OnLobbyChatMsg(LobbyChatMsg_t messageCallback)
        {
			// Make sure that the callback is meant for this lobby
			if (messageCallback.m_ulSteamIDLobby != steamManager.ActiveLobbyId.m_SteamID) return;

			// In the Game scene there's no chat UI to show it in
			if (MenuUIGone) return;

			// Allocate a buffer to hold the incoming data (Steam lobby messages are typically small text)
			byte[] data = new byte[4096];

			CSteamID senderID;
			EChatEntryType chatEntryType;

			// Fetch the message from Steam
			int bytesRead = SteamMatchmaking.GetLobbyChatEntry(
				new CSteamID(messageCallback.m_ulSteamIDLobby),
				(int)messageCallback.m_iChatID,
				out senderID,
				data,
				data.Length,
				out chatEntryType
			);

			// Verify it is a standard chat message
			if (chatEntryType == EChatEntryType.k_EChatEntryTypeChatMsg)
			{
				// Convert bytes back to string
				string message = Encoding.UTF8.GetString(data, 0, bytesRead);

				// Get the sender's Steam display name
				string senderName = SteamFriends.GetFriendPersonaName(senderID);
				if(senderName == SteamFriends.GetPersonaName())
				{
					senderName = $"<color=orange>{senderName}</color>";
				}

				//Debug.Log($"[Lobby Chat] {senderName}: {message}");
				messages.Add($"<b>{senderName}</b>: {message}");
				if (messages.Count > 100)
					messages.RemoveAt(0);
				UpdateChat();
			}
			
		}

		private void OnLobbyStatusUpdate(LobbyChatUpdate_t callback)
		{
			// Make sure that the callback is meant for this lobby
			if (callback.m_ulSteamIDLobby != steamManager.ActiveLobbyId.m_SteamID) return;

			// In the Game scene there's no chat or member list to update
			if (MenuUIGone) return;

			// User who's state changed
			CSteamID changedUser = new CSteamID(callback.m_ulSteamIDUserChanged);

			// User who changed their state (if you want owners to be able to kick users, for example)
			CSteamID makingChangeUser = new CSteamID(callback.m_ulSteamIDMakingChange);
						
			string userName = SteamFriends.GetFriendPersonaName(changedUser);
			uint stateChangeFlags = callback.m_rgfChatMemberStateChange;

			if ((stateChangeFlags & (uint)EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
			{
				messages.Add($"<color=grey>{userName} joined the lobby!</color>");
				if (messages.Count > 100)
					messages.RemoveAt(0);
				UpdateChat();
				UpdateMemberStatus();
				
			}

			if ((stateChangeFlags & (uint)EChatMemberStateChange.k_EChatMemberStateChangeLeft) != 0)
			{
				messages.Add($"<color=grey>{userName} left the lobby!</color>");
				if (messages.Count > 100)
					messages.RemoveAt(0);
				UpdateChat();
				UpdateMemberStatus();
			}
		}

		private void UpdateChat()
		{
			string s = "";
			for (int i = 0; i < messages.Count; i++)
			{
				if(i == messages.Count-1)
					s += "<size=+5>" + messages[i] + "</size>\n";
				else
					s += messages[i] + "\n";
			}
			chatText.text = s;
			Canvas.ForceUpdateCanvases();
			chatScroll.verticalNormalizedPosition = 0f;
		}

		private void HandleLobbyJoin()
		{
			lobbyContainer.SetActive(true);
			lobbyName = SteamMatchmaking.GetLobbyData(steamManager.ActiveLobbyId, "name");
			membersListText.text = lobbyName;
			UpdateMemberStatus();
		}

		private void UpdateMemberStatus()
		{
			int memberCount = SteamMatchmaking.GetNumLobbyMembers(steamManager.ActiveLobbyId);
			membersListText.text = $"<color=orange><size=+10>{lobbyName}</size></color>\n\n";
			bool allReady = true;
			for (int i = 0; i < memberCount; i++)
			{
				CSteamID memberID = SteamMatchmaking.GetLobbyMemberByIndex(steamManager.ActiveLobbyId, i);
				string memberName = SteamFriends.GetFriendPersonaName(memberID);
				string ready = SteamMatchmaking.GetLobbyMemberData(steamManager.ActiveLobbyId, memberID, "ready");
				string readyStr = (ready == "Yes") ? "<color=green><sup>READY</sup></color>" : "";
				membersListText.text += $"  {i + 1}. {memberName}  {readyStr}\n";
				if (ready != "Yes") allReady = false;
			}

			// Enable start button
			if (allReady)
			{
				if(SteamMatchmaking.GetLobbyOwner(steamManager.ActiveLobbyId) == SteamUser.GetSteamID())
				{
					startButton.interactable = true;
				}
			}
			else
			{
				startButton.interactable = false;
			}
		}

		public void ToggleReady()
		{
			isReady = !isReady;
			readyButton.interactable = false;
			SteamMatchmaking.SetLobbyMemberData(steamManager.ActiveLobbyId, "ready", isReady ? "Yes" : "No");
			UpdateMemberStatus();
			Invoke(nameof(ResetReady),0.5f);
		}

		private void ResetReady()
		{
			readyButton.interactable = true;
		}

		public void StartGame()
		{
			SteamMatchmaking.SetLobbyJoinable(steamManager.ActiveLobbyId, false);
			NetManager.singleton.StartHost();
			hasJoinedGame = true;

			// Tell everyone else in the lobby the game is running.
			// Their OnLobbyDataUpdate sees this and connects them to the host.
			SteamMatchmaking.SetLobbyData(steamManager.ActiveLobbyId, StartedKey, "Yes");
		}

		private void OnLobbyDataUpdate(LobbyDataUpdate_t callback)
		{
			// Make sure that the callback is meant for this lobby
			if (callback.m_ulSteamIDLobby != steamManager.ActiveLobbyId.m_SteamID) return;

			// Check for the host starting first: this doesn't need any UI
			TryJoinStartedGame();

			// In the Game scene there's no member list to redraw
			if (MenuUIGone) return;

			// Someone's ready state (or the lobby's data) changed: redraw the member list
			UpdateMemberStatus();
		}

		// Clients: once the host has started, connect to them through Mirror.
		private void TryJoinStartedGame()
		{
			if (hasJoinedGame) return;

			CSteamID lobbyId = steamManager.ActiveLobbyId;

			// The host is already in the game (StartHost), so only joiners connect
			if (SteamMatchmaking.GetLobbyOwner(lobbyId) == SteamUser.GetSteamID()) return;

			if (SteamMatchmaking.GetLobbyData(lobbyId, StartedKey) != "Yes") return;

			// The host's Steam ID, stored in Steam.OnLobbyCreated. FizzySteamworks uses it as the address.
			string hostAddress = SteamMatchmaking.GetLobbyData(lobbyId, "HostAddress");
			if (string.IsNullOrEmpty(hostAddress))
			{
				Debug.LogError("Game started but host has no HostAddress set!");
				return;
			}

			hasJoinedGame = true;
			NetworkManager.singleton.networkAddress = hostAddress;
			NetworkManager.singleton.StartClient();
		}
	}
}