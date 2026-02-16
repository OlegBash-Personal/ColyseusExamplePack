using Colyseus.Schema;
using UnityEngine;

public class RemoteController : BaseController
{
    private Player _currentPlayer;

    public void Init(Player player, StateCallbackStrategy<State> stateCallback)
    {
        _currentPlayer = player;

        stateCallback.OnChange(player, OnChangePlayerMove);
        stateCallback.Listen(player, player => player.playerColor, ListenPlayerColor);
    }

    private void Update()
    {
        Move();
    }

    private void OnChangePlayerMove()
    {
        _targetPosition = new Vector2(_currentPlayer.x, _currentPlayer.y);
    }

    private void ListenPlayerColor(bool currentValue, bool previousValue)
    {
        if (currentValue) _spriteRenderer.color = Color.orange;
        else if (!currentValue) _spriteRenderer.color = _standardColor;
    }
}
