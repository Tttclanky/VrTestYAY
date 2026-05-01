using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using TMPro;
using System.Collections;

public class LocalAutoConnect : MonoBehaviour
{
    [Header("Network Settings")]
    public string hostIP = "38.186.44.196"; // Updated to your public IP
    public ushort port = 7777;
    public float connectionTimeout = 5f; // Increased slightly for wide-area connections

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

        // Check if we are on Windows
        bool isWindows = Application.platform == RuntimePlatform.WindowsPlayer || 
                         Application.platform == RuntimePlatform.WindowsEditor;

        if (statusText != null) statusText.text = $"Searching for Host at {hostIP}...";

        _isConnecting = true;

        // 1. Setup Transport to point to the remote server
        transport.SetConnectionData(hostIP, port);

        // 2. Try to start as a Client
        networkManager.StartClient();

        // 3. Wait for connection
        float timer = 0;
        while (timer < connectionTimeout)
        {
            if (networkManager.IsConnectedClient)
            {
                if (statusText != null) statusText.text = "CONNECTED TO SERVER";
                _isConnecting = false;
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }

        // 4. Handle Failure based on platform
        if (!isWindows)
        {
            // Non-Windows devices (Android, iOS, etc.) should NEVER host
            if (statusText != null) statusText.text = "Connection Failed. Only Windows can Host.";
            networkManager.Shutdown();
            _isConnecting = false;
        }
        else
        {
            // Only Windows machines proceed to host if the client fails
            if (statusText != null) statusText.text = "No Host found. Starting Host...";
            networkManager.Shutdown();
            
            yield return new WaitForSeconds(0.5f);

            // Listen on all interfaces
            transport.SetConnectionData("0.0.0.0", port);
            bool startedHost = networkManager.StartHost();

            if (statusText != null) 
                statusText.text = startedHost ? "HOSTING SESSION" : "FAILED TO HOST";
                
            _isConnecting = false;
        }
    }

    // ... (Keep OnEnable, OnDisable, and OnDisconnect the same as your original script)
}