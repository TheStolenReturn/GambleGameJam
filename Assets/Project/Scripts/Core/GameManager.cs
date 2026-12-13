using System;
using Project.Scripts.Economie;
using Project.Scripts.Effects;
using Project.Scripts.Temps;
using Project.Scripts.Tickets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Scripts.Core
{
    /*
     * Gère les attributs du jeu en fonction notamment de GameConfig
     */
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configuration")] 
        [SerializeField] private GameConfig config;

        [Header("Systèmes du jeu")] 
        [SerializeField] private TimeManager timeManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private BankSystem bankSystem;
        [SerializeField] private ShopSystem shopSystem;
        [SerializeField] private ScratchController scratchController;
        [SerializeField] private EffectManager effectManager;
        [SerializeField] private TicketSpawner ticketSpawner;


        public GameState State { get; private set; } = GameState.Menu;
        public int Lives { get; private set; }
        public int MaxLives { get; private set; } = 3;
        
        public event Action<GameState> OnStateChanged;
        public event Action<int> OnLivesChanged;
        public event Action<EndReason, int> OnGameEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (config != null)
            {
                MaxLives = config.StartingLives;
            }

            // Initilialise le Game Context avec les valeurs données 
            GameContext ctx = new GameContext
            {
                Game = this,
                Time = timeManager,
                Economy = economyManager,
                Fx = effectManager,
                Spawner = ticketSpawner
            };

            if (effectManager != null)
            {
                effectManager.Init(ctx);
            }
        }

        private void OnEnable()
        {
            if (timeManager != null)
            {
                timeManager.OnMidnight += HandleMidnight;
            }
        }

        private void OnDisable()
        {
            if (timeManager != null)
            {
                timeManager.OnMidnight -= HandleMidnight;
            }
        }

        private void Start()
        {
            StartGame();
        }

        /*
         * Démarre le jeu et notamment met le state à playing
         * et lande les chronos du timeManager
         */
        public void StartGame()
        {
            Lives = MaxLives;
            OnLivesChanged?.Invoke(Lives);

            if (timeManager != null)
            {
                timeManager.ResetClock();
                timeManager.StartClock();
            }

            SetState(GameState.Playing);
        }

        /*
         * Gère la perte d'une vie / la fin de jeux si plus de vie
         */
        public void LoseLife(int n = 1)
        {
            if (State != GameState.Playing || n <= 0)
            {
                return;
            }

            Lives = Mathf.Max(0, Lives - n);
            OnLivesChanged?.Invoke(Lives);

            if (Lives <= 0)
            {
                EndGame(EndReason.NoLivesLeft);
            }
        }

        /*
         * Gère l'ajout d'une vie et l'actualisation des vies
         */
        public void AddLife()
        {
            if (Lives >= MaxLives)
            {
                return;
            }

            Lives++;
            OnLivesChanged?.Invoke(Lives);
        }

        /*
         * Termine le jeu avec la raison spécifiée
         */
        public void EndGame(EndReason reason)
        {
            if (State == GameState.GameOver)
            {
                return;
            }

            if (timeManager != null)
            {
                timeManager.StopClock();
            }

            SetState(GameState.GameOver);
            OnGameEnded?.Invoke(reason, FinalScore());
        }

        /*
         * Recharge la scène actuelle pour recommencer une partie propre
         */
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /*
         * Retourne les bénéfices / pertes réelles au final
         */
        public int FinalScore()
        {
            return economyManager != null ? economyManager.NetScore() : 0;
        }

        private void SetState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(State);
        }

        private void HandleMidnight()
        {
            EndGame(EndReason.MidnightReached);
        }
    }
}