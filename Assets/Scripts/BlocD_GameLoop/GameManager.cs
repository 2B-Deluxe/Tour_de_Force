using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TourDeForce.BlocD
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static event Action<GamePhase> OnPhaseChanged;
        public static event Action<int, int> OnRoundStarted;
        public static event Action<int> OnPlayerEliminated;
        public static event Action<int> OnRoundWon;
        public static event Action<int> OnMatchWon;

        [Header("Configuration")]
        [SerializeField] private GameModeData modeData;
        [SerializeField] private TurnManager turnManager;

        [Header("Test rapide en scène")]
        [SerializeField] private bool autoStartInEditor = true;
        [SerializeField] private List<PlayerLobbySlot> debugSlots = new List<PlayerLobbySlot>
        {
            new PlayerLobbySlot(0, 0),
            new PlayerLobbySlot(1, 0),
            new PlayerLobbySlot(2, 1),
            new PlayerLobbySlot(3, 1)
        };

        public GamePhase CurrentPhase { get; private set; } = GamePhase.Lobby;
        public float PhaseTimer { get; private set; }
        public int CurrentRound { get; private set; }
        public GameMode CurrentMode => modeData != null ? modeData.mode : GameMode.ChacunPourSoi;

        private readonly HashSet<int> alivePlayers = new HashSet<int>();
        private readonly Dictionary<int, int> scores = new Dictionary<int, int>();
        private readonly Dictionary<int, int> playerTeams = new Dictionary<int, int>();
        private List<int> registeredPlayers = new List<int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            CurrentPhase = GamePhase.Lobby;
            OnPhaseChanged?.Invoke(CurrentPhase);

            if (autoStartInEditor && debugSlots.Count >= 2)
            {
                InitializeMatch(debugSlots, modeData);
            }
        }

        public bool InitializeMatch(List<PlayerLobbySlot> slots, GameModeData config)
        {
            if (config != null) modeData = config;

            if (modeData != null && !modeData.IsValidSetup(slots, out string error))
            {
                Debug.LogError($"[GameManager] Configuration invalide : {error}");
                return false;
            }

            registeredPlayers.Clear();
            playerTeams.Clear();
            scores.Clear();

            foreach (PlayerLobbySlot slot in slots)
            {
                registeredPlayers.Add(slot.playerId);
                playerTeams[slot.playerId] = slot.teamId;

                int key = GetParticipantKey(slot.playerId);
                if (!scores.ContainsKey(key))
                {
                    scores[key] = 0;
                }
            }

            CurrentRound = 0;
            Debug.Log($"[GameManager] Partie initialisée en mode {CurrentMode} avec {registeredPlayers.Count} joueurs.");
            StartNewRound();
            return true;
        }

        private void Update()
        {
            if (CurrentPhase == GamePhase.Construction || CurrentPhase == GamePhase.Verification)
            {
                PhaseTimer -= Time.deltaTime;
                if (PhaseTimer <= 0f)
                {
                    AdvancePhase();
                }
            }
        }

        public void StartNewRound()
        {
            CancelInvoke(nameof(StartNewRound));

            CurrentRound++;
            alivePlayers.Clear();
            foreach (int id in registeredPlayers)
            {
                alivePlayers.Add(id);
            }

            int totalRounds = modeData != null ? modeData.totalRounds : 3;
            OnRoundStarted?.Invoke(CurrentRound, totalRounds);
            Debug.Log($"[GameManager] Début de la manche {CurrentRound}/{totalRounds} ({CurrentMode})");

            ChangePhase(GamePhase.Construction);
        }

        private void ChangePhase(GamePhase newPhase)
        {
            CurrentPhase = newPhase;
            Debug.Log($"[GameManager] Phase -> {CurrentPhase}");
            OnPhaseChanged?.Invoke(CurrentPhase);

            switch (CurrentPhase)
            {
                case GamePhase.Construction:
                    PhaseTimer = modeData != null ? modeData.constructionDuration : 45f;
                    break;

                case GamePhase.Tir:
                    float turnTime = modeData != null ? modeData.shootTurnDuration : 15f;
                    turnManager?.StartShootingPhase(alivePlayers.ToList(), turnTime);
                    break;

                case GamePhase.Verification:
                    PhaseTimer = modeData != null ? modeData.verificationDuration : 3f;
                    break;

                case GamePhase.FinDeManche:
                    HandleRoundEnd();
                    break;

                case GamePhase.FinDePartie:
                    HandleMatchEnd();
                    break;
            }
        }

        public void AdvancePhase()
        {
            switch (CurrentPhase)
            {
                case GamePhase.Construction:
                    ChangePhase(GamePhase.Tir);
                    break;

                case GamePhase.Tir:
                    ChangePhase(GamePhase.Verification);
                    break;

                case GamePhase.Verification:
                    if (HasRoundWinner(out _))
                        ChangePhase(GamePhase.FinDeManche);
                    else
                        ChangePhase(GamePhase.Construction);
                    break;
            }
        }

        public void EliminatePlayer(int playerId)
        {
            if (CurrentPhase == GamePhase.FinDeManche || CurrentPhase == GamePhase.FinDePartie) return;
            if (!alivePlayers.Contains(playerId)) return;

            alivePlayers.Remove(playerId);
            Debug.Log($"[GameManager] Joueur {playerId} éliminé !");
            OnPlayerEliminated?.Invoke(playerId);

            if (HasRoundWinner(out _))
            {
                turnManager?.StopShootingPhase();
                ChangePhase(GamePhase.FinDeManche);
            }
        }

        private bool HasRoundWinner(out int winnerKey)
        {
            winnerKey = -1;
            List<int> survivingKeys = alivePlayers.Select(GetParticipantKey).Distinct().ToList();

            if (survivingKeys.Count == 1)
            {
                winnerKey = survivingKeys[0];
                return true;
            }

            return survivingKeys.Count == 0;
        }

        private void HandleRoundEnd()
        {
            if (HasRoundWinner(out int winnerKey) && winnerKey != -1)
            {
                scores[winnerKey]++;
                Debug.Log($"[GameManager] Manche gagnée par {GetParticipantLabel(winnerKey)} (Score : {scores[winnerKey]})");
            }
            else
            {
                Debug.Log("[GameManager] Manche nulle (aucun survivant).");
            }

            OnRoundWon?.Invoke(winnerKey);

            int totalRounds = modeData != null ? modeData.totalRounds : 3;
            int roundsToWin = (totalRounds / 2) + 1;
            bool matchDecided = scores.Values.Any(s => s >= roundsToWin);

            if (matchDecided || CurrentRound >= totalRounds)
            {
                ChangePhase(GamePhase.FinDePartie);
            }
            else
            {
                float delay = modeData != null ? modeData.roundEndDelay : 3f;
                Invoke(nameof(StartNewRound), delay);
            }
        }

        private void HandleMatchEnd()
        {
            int overallWinner = scores.OrderByDescending(kvp => kvp.Value).First().Key;
            Debug.Log($"[GameManager] FIN DE PARTIE ! Vainqueur : {GetParticipantLabel(overallWinner)}");
            OnMatchWon?.Invoke(overallWinner);
        }

        public int GetParticipantKey(int playerId)
        {
            if (CurrentMode == GameMode.DeuxContreDeux && playerTeams.TryGetValue(playerId, out int teamId))
            {
                return teamId;
            }
            return playerId;
        }

        public bool AreTeammates(int playerA, int playerB)
        {
            if (playerA == playerB) return true;
            if (CurrentMode != GameMode.DeuxContreDeux) return false;

            return playerTeams.TryGetValue(playerA, out int teamA) &&
                   playerTeams.TryGetValue(playerB, out int teamB) &&
                   teamA == teamB;
        }

        public string GetParticipantLabel(int key)
        {
            return CurrentMode == GameMode.DeuxContreDeux ? $"l'Équipe {key + 1}" : $"le Joueur {key}";
        }

        public IReadOnlyDictionary<int, int> GetScores() => scores;
    }
}