using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TourDeForce.BlocD
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Références UI")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Button startButton;
        [SerializeField] private TMP_Dropdown modeDropdown; // Optionnel : 0 = Chacun pour soi, 1 = 2v2

        [Header("Configurations de mode")]
        [SerializeField] private GameModeData chacunPourSoiData;
        [SerializeField] private GameModeData deuxContreDeuxData;

        private GameMode selectedMode = GameMode.ChacunPourSoi;

        private void Awake()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartButtonClicked);
            }

            if (modeDropdown != null)
            {
                modeDropdown.onValueChanged.AddListener(OnModeDropdownChanged);
                OnModeDropdownChanged(modeDropdown.value);
            }
        }

        private void OnEnable()
        {
            GameManager.OnPhaseChanged += HandlePhaseChanged;
        }

        private void OnDisable()
        {
            GameManager.OnPhaseChanged -= HandlePhaseChanged;
        }

        private void OnDestroy()
        {
            if (startButton != null)
            {
                startButton.onClick.RemoveListener(OnStartButtonClicked);
            }

            if (modeDropdown != null)
            {
                modeDropdown.onValueChanged.RemoveListener(OnModeDropdownChanged);
            }
        }

        public void SetModeChacunPourSoi()
        {
            selectedMode = GameMode.ChacunPourSoi;
            Debug.Log("[MainMenu] Mode sélectionné : Chacun pour soi");
        }

        public void SetModeDeuxContreDeux()
        {
            selectedMode = GameMode.DeuxContreDeux;
            Debug.Log("[MainMenu] Mode sélectionné : 2v2");
        }

        private void OnModeDropdownChanged(int index)
        {
            selectedMode = index == 1 ? GameMode.DeuxContreDeux : GameMode.ChacunPourSoi;
            Debug.Log($"[MainMenu] Mode sélectionné via menu déroulant : {selectedMode}");
        }

        public void OnStartButtonClicked()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("[MainMenu] GameManager.Instance est introuvable dans la scène.");
                return;
            }

            if (selectedMode == GameMode.DeuxContreDeux)
            {
                var slots = new List<PlayerLobbySlot>
                {
                    new PlayerLobbySlot(0, 0),
                    new PlayerLobbySlot(1, 0),
                    new PlayerLobbySlot(2, 1),
                    new PlayerLobbySlot(3, 1)
                };
                GameManager.Instance.InitializeMatch(slots, deuxContreDeuxData);
            }
            else
            {
                var slots = new List<PlayerLobbySlot>
                {
                    new PlayerLobbySlot(0),
                    new PlayerLobbySlot(1),
                    new PlayerLobbySlot(2)
                };
                GameManager.Instance.InitializeMatch(slots, chacunPourSoiData);
            }
        }

        private void HandlePhaseChanged(GamePhase newPhase)
        {
            if (menuPanel != null)
            {
                menuPanel.SetActive(newPhase == GamePhase.Lobby);
            }
        }
    }
}