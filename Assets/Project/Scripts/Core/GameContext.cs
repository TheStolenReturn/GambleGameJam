using Project.Scripts.Economie;
using Project.Scripts.Effects;
using Project.Scripts.Temps;
using Project.Scripts.Tickets;

namespace Project.Scripts.Core
{
    /*
     * Permet de centraliser tout les objets de l'éditeur pour éviter les FindObjectByName()...
     */
    public class GameContext
    {
        public GameManager Game;
        public TimeManager Time;
        public EconomyManager Economy;
        public EffectManager Fx;
        public TicketSpawner Spawner;
    }
}