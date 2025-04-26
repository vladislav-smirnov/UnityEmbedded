using UnityEngine;
using UnityEngine.UI;

public class UIMessageHandler : MonoBehaviour
{
    [SerializeField] private InputField txtField;

    private void OnEnable()
    {
        AndroidBridge bridge = FindFirstObjectByType<AndroidBridge>();

        if (bridge != null)
        {
            bridge.OnMessageReceived += HandleMessage;
        }
    }

    private void OnDisable()
    {
        AndroidBridge bridge = FindFirstObjectByType<AndroidBridge>();
        if (bridge != null)
        {
            bridge.OnMessageReceived -= HandleMessage;
        }
    }

    private void HandleMessage(string message)
    {
        Debug.Log($"UIMessageHandler received: {message}");

        if (txtField != null)
        {
            txtField.text = message;
        }
        else
        {
            Debug.LogWarning("InputField not assigned in UIMessageHandler.");
        }
    }

    public void SendCommandToAndroid()
    {
        Debug.Log("SendCommandToAndroid");

        AndroidBridge bridge = FindFirstObjectByType<AndroidBridge>();
        bridge.SendCommand("Message From Unity by button");
    }
}