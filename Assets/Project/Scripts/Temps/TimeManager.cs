using System;
using UnityEngine;

namespace Project.Scripts.Temps
{
    /*
     * Gère le temps en général, que ce soit pour l'affichage de l'horloge,
     * le bonus de gel ou le saut d'heures dans le temps
     */
    public class TimeManager : MonoBehaviour
    {
        [Header("Paramètres temporels")]
        [SerializeField] private float startHour = 8f;
        [SerializeField] private float endHour = 24f;
        [SerializeField] private float secondsPerHour = 37.5f;
        
        private float realElapsed;
        private float frozenRemaining;
        private int lastTriggeredHour;
        private bool isRunning;
        private bool midnightReached;
        
        public float InGameHour { get; private set; }
        public bool IsFrozen => frozenRemaining > 0f;

        /// <summary>
        /// Progression normalisée de la journée entre 0 (startHour) et 1 (endHour).
        /// </summary>
        public float DayProgress
        {
            get
            {
                float totalDuration = endHour - startHour;
                if (totalDuration <= 0f)
                {
                    return 1f;
                }

                return Mathf.Clamp01((InGameHour - startHour) / totalDuration);
            }
        }
        
        public event Action OnHourTick;
        public event Action<string> OnTimeChanged;
        public event Action OnMidnight;
        public event Action<bool> OnFreezeChanged;

        private void Start()
        {
            // Au start, mise à 0 des compteur et démarrage
            ResetClock();
            StartClock();
        }

        public void ResetClock()
        {
            realElapsed = 0f;
            frozenRemaining = 0f;
            InGameHour = startHour;
            lastTriggeredHour = Mathf.FloorToInt(startHour);
            midnightReached = false;
            OnTimeChanged?.Invoke(GetClockString());
        }
        
        public void StartClock()
        {
            isRunning = true;
        }

        public void StopClock()
        {
            isRunning = false;
        }

        private void Update()
        {
            if (!isRunning || midnightReached)
            {
                return;
            }

            // Partie bonus horloge gelée
            if (frozenRemaining > 0f)
            {
                frozenRemaining -= Time.deltaTime;
                if (frozenRemaining <= 0f)
                {
                    frozenRemaining = 0f;
                    OnFreezeChanged?.Invoke(false);
                }
                return;
            }
            
            // Avancement normal du temps
            realElapsed += Time.deltaTime;
            AdvanceTime(Time.deltaTime / secondsPerHour);
        }

        /*
         * Gèle l'horloge pendant un nombre donné en secondes
         */
        public void FreezeTime(float realSeconds)
        {
            if (realSeconds <= 0f || midnightReached)
            {
                return;
            }

            bool wasFrozen = IsFrozen;
            frozenRemaining += realSeconds;

            if (!wasFrozen)
            {
                OnFreezeChanged?.Invoke(true);
            }
        }

        /*
         * Fait avancer l'horloge d'un certain nb d'heure ( pour le malus sablier )
         */
        public void SkipHours(float hours)
        {
            if (hours <= 0f || midnightReached)
            {
                return;
            }

            AdvanceTime(hours);
        }

        /*
         * Appelle le OnHourTick à chaque heures, vérifie si minuit
         * est passé.
         */
        private void AdvanceTime(float deltaHours)
        {
            InGameHour = Mathf.Min(endHour, InGameHour + deltaHours);
            
            // vérifie la partie de l'heure pile franchie
            int currentFloorHour = Mathf.FloorToInt(InGameHour);
            while (lastTriggeredHour < currentFloorHour && lastTriggeredHour < Mathf.FloorToInt(endHour))
            {
                lastTriggeredHour++;
                OnHourTick?.Invoke();
            }
            
            OnTimeChanged?.Invoke(GetClockString());
            
            // vérifie si minuit est atteint
            if (InGameHour >= endHour && !midnightReached)
            {
                midnightReached = true;
                isRunning = false;
                OnMidnight?.Invoke();
            }
        }

        // Récupération du temps en heures pour affichage horloge
        public string GetClockString()
        {
            int totalMinutes = Mathf.FloorToInt(InGameHour * 60f);
            int hours = (totalMinutes / 60) % 24;
            int minutes = totalMinutes % 60;
            return $"{hours:00}:{minutes:00}";
        }
    }
}