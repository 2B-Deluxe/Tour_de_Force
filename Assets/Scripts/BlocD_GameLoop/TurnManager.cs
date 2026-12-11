using System;
using System.Collections.Generic;
using UnityEngine;

namespace TourDeForce.BlocD
{
    public class TurnManager : MonoBehaviour
    {
        public static event Action<int> OnTurnStarted;
        public static event Action<int> OnTurnEnded;

        private readonly Queue<int> turnQueue = new Queue<int>();
        private float turnDuration = 15f;
        private bool isShootingActive;

        public int CurrentShooterId { get; private set; } = -1;
        public float TurnTimer { get; private set; }
        public bool IsShootingActive => isShootingActive;

        public void StartShootingPhase(List<int> alivePlayerIds, float durationPerTurn)
        {
            turnDuration = durationPerTurn;
            turnQueue.Clear();

            foreach (int id in alivePlayerIds)
            {
                turnQueue.Enqueue(id);
            }

            isShootingActive = true;
            NextTurn();
        }

        public void StopShootingPhase()
        {
            isShootingActive = false;
            CurrentShooterId = -1;
            turnQueue.Clear();
        }

        private void Update()
        {
            if (!isShootingActive || CurrentShooterId == -1) return;

            TurnTimer -= Time.deltaTime;
            if (TurnTimer <= 0f)
            {
                Debug.Log($"[TurnManager] Temps écoulé pour le joueur {CurrentShooterId}.");
                EndCurrentTurn();
            }
        }

        public void NotifyShotCompleted(int playerId)
        {
            if (!isShootingActive || playerId != CurrentShooterId) return;

            Debug.Log($"[TurnManager] Tir terminé pour le joueur {playerId}.");
            EndCurrentTurn();
        }

        private void EndCurrentTurn()
        {
            int finishedId = CurrentShooterId;
            CurrentShooterId = -1;
            OnTurnEnded?.Invoke(finishedId);

            NextTurn();
        }

        private void NextTurn()
        {
            if (!isShootingActive) return;

            if (turnQueue.Count == 0)
            {
                isShootingActive = false;
                GameManager.Instance.AdvancePhase();
                return;
            }

            CurrentShooterId = turnQueue.Dequeue();
            TurnTimer = turnDuration;
            Debug.Log($"[TurnManager] Au tour du joueur {CurrentShooterId} ({turnDuration}s).");
            OnTurnStarted?.Invoke(CurrentShooterId);
        }
    }
}