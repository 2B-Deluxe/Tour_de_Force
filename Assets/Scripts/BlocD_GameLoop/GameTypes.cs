using System;

namespace TourDeForce.BlocD
{
    public enum GamePhase
    {
        Lobby,
        Construction,
        Tir,
        Verification,
        FinDeManche,
        FinDePartie
    }

    public enum GameMode
    {
        ChacunPourSoi,
        DeuxContreDeux
    }

    [Serializable]
    public struct PlayerLobbySlot
    {
        public int playerId; // 0 à 3
        public int teamId;   // 0 ou 1 en 2v2 (ignoré en Chacun pour soi)

        public PlayerLobbySlot(int playerId, int teamId = 0)
        {
            this.playerId = playerId;
            this.teamId = teamId;
        }
    }
}