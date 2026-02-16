using System.Collections.Generic;
using UnityEngine;

public class LocalController : BaseController
{
    public static float speed = 10f;
    private NetworkManager _networkManager;

    public void Init(NetworkManager networkManager)
    {
        _networkManager = networkManager;
    }

    private void Update()
    {
        Move();

        if (Input.GetMouseButtonDown(0))
        {
            _spriteRenderer.color = Color.orange;
            SendColorData(true);

            _targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            SendMoveData(_targetPosition.x, _targetPosition.y);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            _spriteRenderer.color = _standardColor;
            SendColorData(false);
        }
    }

    private void SendMoveData(float x, float y)
    {
        Dictionary<string, object> data = new Dictionary<string, object> { { "x", x }, { "y", y } };

        _networkManager.SendColyseusData("move", data);
    }

    private void SendColorData(bool playerColor)
    {
        Dictionary<string, object> data = new Dictionary<string, object> { { "playerColor", playerColor } };

        _networkManager.SendColyseusData("playerColor", data);
    }
}
