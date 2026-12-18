using UnityEngine;
using UnityEngine.InputSystem;

public class LocalMultiplayerManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Color[] playerColors;

    private void OnPlayerJoined(PlayerInput playerInput)
    {
        int index = playerInput.playerIndex;

        if (index < spawnPoints.Length && spawnPoints[index] != null)
        {
            Rigidbody rb = playerInput.GetComponentInChildren<Rigidbody>();
            if (rb != null)
            {
                rb.position = spawnPoints[index].position;
                rb.rotation = spawnPoints[index].rotation;
                rb.transform.SetPositionAndRotation(
                    spawnPoints[index].position,
                    spawnPoints[index].rotation);
            }
        }

        if (index < playerColors.Length)
        {
            Renderer bodyRenderer = playerInput.GetComponentInChildren<Renderer>();
            if (bodyRenderer != null)
            {
                bodyRenderer.material.color = playerColors[index];
            }
        }
    }

}
