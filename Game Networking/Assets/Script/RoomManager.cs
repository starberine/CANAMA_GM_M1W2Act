using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;

public class RoomManager : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    public Transform playerListContent;    
    public GameObject playerItemPrefab;

    void Start()
    {
        
        UpdatePlayerList();
    }

    public override void OnJoinedRoom()
    {
        UpdatePlayerList();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }

    void UpdatePlayerList()
    {
        
        foreach (Transform child in playerListContent)
            Destroy(child.gameObject);

        
        foreach (Player p in PhotonNetwork.PlayerList)
        {
            GameObject item = Instantiate(playerItemPrefab, playerListContent);
            TMP_Text nameText = item.GetComponentInChildren<TMP_Text>();

            if (nameText != null)
                nameText.text = string.IsNullOrEmpty(p.NickName) ? "Unnamed Player" : p.NickName;
        }
    }
}
