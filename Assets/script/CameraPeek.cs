using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraPeek : MonoBehaviour
{
    [Header("References")]
    public CinemachineCamera vcam; // New class name in Cinemachine 3.0

    [Header("Settings")]
    public float peekDistance = 3f;
    [Range(0, 0.2f)] public float borderThreshold = 0.1f;
    public float smoothSpeed = 5f;

    private CinemachineFollow transposer;
    private Vector2 mousePos;
    private Vector3 targetOffset;

    void Start()
    {
        // In Unity 6 / Cinemachine 3, we look for CinemachineFollow
        transposer = vcam.GetComponent<CinemachineFollow>();
    }

    public void OnMousePos(InputValue value)
    {
        mousePos = value.Get<Vector2>();
    }

    void Update()
    {
        // Normalize mouse coordinates (0 to 1)
        Vector2 screenPoint = new Vector2(mousePos.x / Screen.width, mousePos.y / Screen.height);
        Vector3 nextOffset = Vector3.zero;

        // Border Check Logic
        if (screenPoint.x >= 1 - borderThreshold) nextOffset.x = peekDistance;
        else if (screenPoint.x <= borderThreshold) nextOffset.x = -peekDistance;

        if (screenPoint.y >= 1 - borderThreshold) nextOffset.y = peekDistance;
        else if (screenPoint.y <= borderThreshold) nextOffset.y = -peekDistance;

        targetOffset = Vector3.Lerp(targetOffset, nextOffset, Time.deltaTime * smoothSpeed);

        // In Unity 6, we modify the Follow Offset directly
        if (transposer != null)
        {
            transposer.FollowOffset = new Vector3(targetOffset.x, targetOffset.y, -10f);
        }
    }
}
