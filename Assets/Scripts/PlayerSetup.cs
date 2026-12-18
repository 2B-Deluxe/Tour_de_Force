using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSetup : MonoBehaviour
{
    private PlayerInput playerInput;
    private CinemachineCamera cinemachineCamera;
    private CinemachineBrain brain;
    private CinemachineInputAxisController axisController;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        cinemachineCamera = GetComponentInChildren<CinemachineCamera>();
        brain = GetComponentInChildren<CinemachineBrain>();
        axisController = GetComponentInChildren<CinemachineInputAxisController>();
    }

    private void Start()
    {
        if (playerInput == null)
        {
            Debug.LogError(
                "PlayerInput est introuvable sur le prefab du joueur.",
                this);
        }

        if (cinemachineCamera == null)
        {
            Debug.LogError(
                "CinemachineCamera est introuvable dans les enfants du joueur.",
                this);
        }

        if (brain == null)
        {
            Debug.LogError(
                "CinemachineBrain est introuvable dans les enfants du joueur.",
                this);
        }

        if (axisController == null)
        {
            Debug.LogError(
                "CinemachineInputAxisController est introuvable dans les enfants du joueur.",
                this);
        }

        if (playerInput == null)
        {
            return;
        }

        int index = playerInput.playerIndex;
        OutputChannels canal = (OutputChannels)(1 << (index + 1));

        if (cinemachineCamera != null)
        {
            cinemachineCamera.OutputChannel = canal;
        }

        if (brain != null)
        {
            brain.ChannelMask = canal;
        }

        if (axisController != null)
        {
            axisController.PlayerIndex = playerInput.user.index;
            axisController.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
