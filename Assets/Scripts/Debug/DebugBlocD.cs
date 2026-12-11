using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TourDeForce.BlocD;

public class DebugBlocD : MonoBehaviour
{
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private GameModeData modeChacunPourSoi;
    [SerializeField] private GameModeData mode2v2;

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.f1Key.wasPressedThisFrame && GameManager.Instance != null)
        {
            var slots = new List<PlayerLobbySlot>
            {
                new PlayerLobbySlot(0),
                new PlayerLobbySlot(1),
                new PlayerLobbySlot(2)
            };
            GameManager.Instance.InitializeMatch(slots, modeChacunPourSoi);
        }

        if (Keyboard.current.f2Key.wasPressedThisFrame && GameManager.Instance != null)
        {
            var slots = new List<PlayerLobbySlot>
            {
                new PlayerLobbySlot(0, 0),
                new PlayerLobbySlot(1, 0),
                new PlayerLobbySlot(2, 1),
                new PlayerLobbySlot(3, 1)
            };
            GameManager.Instance.InitializeMatch(slots, mode2v2);
        }

        if (Keyboard.current.tKey.wasPressedThisFrame && turnManager != null && turnManager.IsShootingActive)
        {
            turnManager.NotifyShotCompleted(turnManager.CurrentShooterId);
        }

        if (Keyboard.current.pKey.wasPressedThisFrame && GameManager.Instance != null)
        {
            GameManager.Instance.AdvancePhase();
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame) GameManager.Instance?.EliminatePlayer(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) GameManager.Instance?.EliminatePlayer(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) GameManager.Instance?.EliminatePlayer(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) GameManager.Instance?.EliminatePlayer(3);
    }
}