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
        [SerializeField] private List<int> debugPlayerIds = new List<int> { 0, 1, 2 };

        public GamePhase CurrentPhase { get; private set; } = GamePhase.Lobby;
        public float PhaseTimer { get; private set; }
        public int CurrentRound { get; private set; }
        public GameMode CurrentMode => modeData != null ? modeData.mode : GameMode.ChacunPourSoi;

        private readonly HashSet<int> alivePlayers = new HashSet<int>();
        private readonly Dictionary<int, int> scores = new Dictionary<int, int>();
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
            if (autoStartInEditor && debugPlayerIds.Count >= 2)
            {
                InitializeMatch(debugPlayerIds, modeData);
            }
        }

        public void InitializeMatch(List<int> playerIds, GameModeData config)
        {
            if (config != null) modeData = config;

            registeredPlayers = new List<int>(playerIds);
            scores.Clear();

            foreach (int id in registeredPlayers)
            {
                int key = GetParticipantKey(id);
                if (!scores.ContainsKey(key))
                {
                    scores[key] = 0;
                }
            }

            CurrentRound = 0;
            StartNewRound();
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
            Debug.Log($"[GameManager] Début de la manche {CurrentRound}/{totalRounds}");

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
                    turnManager.StartShootingPhase(alivePlayers.ToList(), turnTime);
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
                Debug.Log($"[GameManager] Manche gagnée par {(CurrentMode == GameMode.DeuxContreDeux ? "l'équipe" : "le joueur")} {winnerKey} (Score : {scores[winnerKey]})");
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
            Debug.Log($"[GameManager] FIN DE PARTIE ! Vainqueur : {overallWinner}");
            OnMatchWon?.Invoke(overallWinner);
        }

        public int GetParticipantKey(int playerId)
        {
            return CurrentMode == GameMode.DeuxContreDeux ? playerId / 2 : playerId;
        }

        public IReadOnlyDictionary<int, int> GetScores() => scores;
    }
}