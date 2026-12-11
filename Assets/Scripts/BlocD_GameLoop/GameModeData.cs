using UnityEngine;

namespace TourDeForce.BlocD
{
    [CreateAssetMenu(fileName = "NewGameModeData", menuName = "Tour de Force/Game Mode Data")]
    public class GameModeData : ScriptableObject
    {
        [Header("Règles de la partie")]
        public GameMode mode = GameMode.ChacunPourSoi;
        [Min(1)] public int totalRounds = 3;

        [Header("Durées des phases (secondes)")]
        [Min(5f)] public float constructionDuration = 45f;
        [Min(3f)] public float shootTurnDuration = 15f;
        [Min(1f)] public float verificationDuration = 3f;
        [Min(1f)] public float roundEndDelay = 3f;
    }
}