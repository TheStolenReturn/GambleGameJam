using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project.Scripts.UI
{
    /*
     * Affichage de fin avec récap sous, detes et score 
     */
    public class EndScreenView : MonoBehaviour
    {
        [Header("Textes UI")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text debtText;
        [SerializeField] private TMP_Text scoreText;

        [Header("Bouton Rejouer")]
        [SerializeField] private Button restartButton;


        private void OnEnable()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(RestartScene);
            }
        }

        private void OnDisable()
        {
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(RestartScene);
            }
        }
        
        /*
         * Montre les attributs montré sur l'ecran de fin
         */
        public void Show(int money, float debt, int score)
        {
            gameObject.SetActive(true);

            if (moneyText != null)
            {
                moneyText.text = $"Cash : {money} $";
            }
            
            if (debtText != null)
            {
                debtText.text = $"Dette : -{Mathf.RoundToInt(debt)} $";
            }
            
            if (scoreText != null)
            {
                string sign = score > 0 ? "+" : "";
                scoreText.text = $"Score Net : {sign}{score} $";
            }
        }

        /*
         * Redemarre ma scène
         */
        private void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}