using FishNet.Object;
using UnityEngine;

public class BridgePiece : NetworkBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public override void OnStartClient()
    {
        // A pure client only copies what the server sends
        if (!IsServerStarted)
            rb.bodyType = RigidbodyType2D.Kinematic;
    }
}