using System.Collections.Generic;
using System.Threading.Tasks;
using Colyseus;
using Colyseus.Schema;
using UnityEngine;
public class NetworkManager : MonoBehaviour
{
    private static ColyseusClient _client = null;
    private static MenuManager _menuManager = null;
    private static ColyseusRoom<State> _room = null;
    private StateCallbackStrategy<State> _callBacks;

    [SerializeField] private GameObject _localController;
    [SerializeField] private GameObject _remoteController;

    private async void Start()
    {
        await JoinOrCreateGame();
        RegisterListeners();
    }

    public async Task JoinOrCreateGame()
    {
        // Will create a new game room if there is no available game rooms in the server.
        _room = await Client.JoinOrCreate<State>(_menuManager.GameName);
    }

    public ColyseusClient Client
    {
        get
        {
            // Initialize Colyseus client, if the client has not been initiated yet or input values from the Menu have been changed.
            if (_client == null || !_client.Settings.WebRequestEndpoint.Contains(_menuManager.HostAddress))
            {
                Initialize();
            }
            return _client;
        }
    }

    public void Initialize()
    {
        if (_menuManager == null)
        {
            _menuManager = gameObject.AddComponent<MenuManager>();
        }

        _client = new ColyseusClient(_menuManager.HostAddress);
    }

    private void RegisterListeners()
    {
        // Retrieve the StateCallbackStrategy object
        _callBacks = Callbacks.Get(GameRoom);

        // Assign listener for incoming messages
        GameRoom.OnMessage<string>("welcomeMessage", message =>
        {
            Debug.Log(message);
        });

        // Assign listeners for state change/add/remove
        GameRoom.OnStateChange += (changedState, firstState) =>
        {
            if (!firstState)
                return;

            _callBacks.OnAdd(addedState => addedState.players, (sessionId, addedPlayer) =>
            {
                Debug.Log($"player {sessionId} joined)");

                string currentSessionId = GameRoom.SessionId;

                GameObject addedPlayerObject = null;

                if (sessionId == currentSessionId)
                {
                    addedPlayerObject = Instantiate(_localController, new Vector2(addedPlayer.x, addedPlayer.y), Quaternion.identity);
                    addedPlayerObject.GetComponent<LocalController>().Init(this);
                }
                else
                {
                    addedPlayerObject = Instantiate(_remoteController, new Vector2(addedPlayer.x, addedPlayer.y), Quaternion.identity);
                    addedPlayerObject.GetComponent<RemoteController>().Init(addedPlayer, _callBacks);
                }

                /* _callBacks.OnChange(addedPlayer, () =>
                {
                    addedPlayerObject.transform.position = new Vector2(addedPlayer.x, addedPlayer.y);
                }); */
            });

            _callBacks.OnRemove(removedState => removedState.players, (sessionId, removedPlayer) =>
            {
                Debug.Log($"player {sessionId} left");
            });
        };
    }

    public ColyseusRoom<State> GameRoom
    {
        get
        {
            if (_room == null)
            {
                Debug.LogError("Room hasn't been initialized yet!");
            }
            return _room;
        }
    }

    public void SendColyseusData(string key, Dictionary<string, object> data)
    {
        _ = GameRoom.Send(key, data);
    }
}
