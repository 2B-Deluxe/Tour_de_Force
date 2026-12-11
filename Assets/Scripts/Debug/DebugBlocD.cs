using UnityEngine;
using UnityEngine.InputSystem;
using TourDeForce.BlocD;

public class DebugBlocD : MonoBehaviour
{
    [SerializeField] private TurnManager turnManager;

    private void Update()
    {
        if (Keyboard.current == null) return;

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
    }
}