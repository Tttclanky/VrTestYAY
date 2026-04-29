using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using TMPro;
using System.Collections;

public class LocalAutoConnect : MonoBehaviour
{
    [Header("Network Settings")]
    public string hostIP = "192.168.22.11"; 
    public ushort port = 7777;
    public float connectionTimeout = 3f; // How long to wait before giving up and hosting

    [Header("UI Reference")]
    public TextMeshProUGUI statusText;

    private bool _isConnecting = false;

    void Start()
    {
        StartCoroutine(AutoConnectRoutine());
    }

    IEnumerator AutoConnectRoutine()
    {
        var networkManager = NetworkManager.Singleton;
        var transport = networkManager.GetComponent<UnityTransport>();

        if (statusText != null) statusText.text = "Searching for Host...";

        // 1. Setup Transport to point to the potential Host IP
        transport.SetConnectionData(hostIP, port);

        // 2. Try to start as a Client
        _isConnecting = true;
        networkManager.StartClient();

        // 3. Wait to see if we connect successfully
        float timer = 0;
        while (timer < connectionTimeout)
        {
            if (networkManager.IsConnectedClient)
            {
                if (statusText != null) statusText.text = $"CONNECTED TO {hostIP}";
                _isConnecting = false;
                yield break; // Exit routine, we are successfully a client
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // 4. If we reach here, we timed out. Shutdown client and become Host.
        if (!_isConnecting) yield break;

        if (statusText != null) statusText.text = "No Host found. Starting Host...";
        networkManager.Shutdown();
        
        // Brief wait for shutdown to process
        yield return new WaitForSeconds(0.5f);

        // 5. Become the Host (listen on all interfaces)
        transport.SetConnectionData("0.0.0.0", port);
        bool startedHost = networkManager.StartHost();

        if (statusText != null) 
            statusText.text = startedHost ? "HOSTING SESSION" : "FAILED TO HOST";
            
        _isConnecting = false;
    }

    private void OnEnable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnect;
        }
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnect;
        }
    }

    private void OnDisconnect(ulong id)
    {
        // If we get disconnected from a host, we might want to try the routine again
        if (!NetworkManager.Singleton.IsServer && !_isConnecting)
        {
            if (statusText != null) statusText.text = "Disconnected. Retrying...";
            StartCoroutine(AutoConnectRoutine());
        }
    }
}