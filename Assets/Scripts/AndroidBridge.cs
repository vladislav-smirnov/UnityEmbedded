using UnityEngine;
using System;

public class AndroidBridge : MonoBehaviour
{
    private AndroidJavaClass bridge;
    public event Action<string> OnMessageReceived;

    private void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        bridge = new AndroidJavaClass("io.github.airdaydreamers.android.unity.embedded.CommunicationManager");
#endif
    }

    public void SendCommand(string message)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (bridge != null)
        {
            bridge.CallStatic("commandFromUnity", message);
        }
#endif
        Debug.Log($"[Editor] Simulating SendCommand: {message}");
    }

    public void ReceiveMessage(string message)
    {
        Debug.Log($"Received from Android: {message}");
        OnMessageReceived?.Invoke(message);
    }

    private void OnDestroy()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (bridge != null)
        {
            bridge.Dispose();
            bridge = null;
        }
#endif
    }
}
