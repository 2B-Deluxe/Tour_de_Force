using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TourDeForce.BlocD
{
    [CreateAssetMenu(fileName = "NewGameModeData", menuName = "Tour de Force/Game Mode Data")]
    public class GameModeData : ScriptableObject
    {
        [Header("Règles de la partie")]
        public GameMode mode = GameMode.ChacunPourSoi;
        [Min(1)] public int totalRounds = 3;

        [Header("Limites de joueurs")]
        [Range(2, 4)] public int minPlayers = 2;
        [Range(2, 4)] public int maxPlayers = 4;

        [Header("Durées des phases (secondes)")]
        [Min(5f)] public float constructionDuration = 45f;
        [Min(3f)] public float shootTurnDuration = 15f;
        [Min(1f)] public float verificationDuration = 3f;
        [Min(1f)] public float roundEndDelay = 3f;

        public bool IsValidSetup(List<PlayerLobbySlot> slots, out string errorMessage)
        {
            if (slots == null || slots.Count < minPlayers || slots.Count > maxPlayers)
            {
                errorMessage = $"Le mode {mode} nécessite entre {minPlayers} et {maxPlayers} joueurs.";
                return false;
            }

            if (mode == GameMode.DeuxContreDeux)
            {
                if (slots.Count != 4)
                {
                    errorMessage = "Le mode 2v2 nécessite exactement 4 joueurs.";
                    return false;
                }

                int team0Count = slots.Count(s => s.teamId == 0);
                int team1Count = slots.Count(s => s.teamId == 1);

                if (team0Count != 2 || team1Count != 2)
                {
                    errorMessage = "Le mode 2v2 nécessite 2 joueurs dans chaque équipe (Équipe 0 et Équipe 1).";
                    return false;
                }
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}