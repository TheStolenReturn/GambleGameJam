using System;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Permet de gèrer l'affichage / grattage d'une case grattable du ticket
     */
    public class ScratchCellView : MonoBehaviour
    {
        [Header("Identification")] 
        public int cellIndex;
        
        [Header("Références visuelles et physiques")]
        [SerializeField] private SpriteRenderer scratchLayerRenderer;
        [SerializeField] private SpriteRenderer iconRenderer;
        [SerializeField] private BoxCollider cellCollider;
        
        [Header("Paramètres de grattage")]
        [SerializeField] private float scratchSensitivity = 0.015F;
        [SerializeField] private float revealThreshold = 0.15F;
        
        private float currentAlpha = 1f;
        private bool isRevealed = false;
        private ScratchController controller;

        /*
         * Gère l'initialisation de tt les valeurs / activation variables 
         */
        public void Init(int index, Sprite icon, ScratchController scratchController)
        {
            cellIndex = index;
            controller = scratchController;

            if (iconRenderer != null)
            {
                iconRenderer.sprite = icon;
            }

            currentAlpha = 1f;
            isRevealed = false;

            if (scratchLayerRenderer != null)
            {
                // Affichage à l'instanciation du ticket, du sprite renderer du scratch marron
                scratchLayerRenderer.enabled = true;
                SetAlpha(1f);
            }

            if (cellCollider != null)
            {
                cellCollider.enabled = true;
            }

        }
        
        /*
         * Gère le système de scratch en lui même avec calcul en fonction de magnitude sourie
         */
        public void Scratch(float mouseDeltaMagnitude)
        {
            if (isRevealed || mouseDeltaMagnitude <= 0f)
            {
                return;
            }

            // Récupération de l'alpha de la texture du scratch et calcul de sa disparition en fonction du déplacement
            // de la sourie et de la sensibilité de la vitesse de scratch défini
            currentAlpha = Mathf.Clamp01(currentAlpha - mouseDeltaMagnitude * scratchSensitivity);
            SetAlpha(currentAlpha);

            // Si on as assez gratté et que alpha est proche de 0, on supprime simplement le scratch et on le reveal
            if (currentAlpha <= revealThreshold)
            {
                Reveal();
            }
        }

        private void Reveal()
        {
            if (isRevealed)
            {
                return;
            }

            isRevealed = true;
            SetAlpha(0f);
            
            /*
             * On désactive tous les elements liés au scratch et on appelle la méthode qui gère la cellule scratched
             */
            if (scratchLayerRenderer != null)
            {
                scratchLayerRenderer.enabled = false;
            }

            if (cellCollider != null)
            {
                cellCollider.enabled = false;
            }

            if (controller != null)
            {
                controller.OnCellScratched(cellIndex);
            }
        }

        private void SetAlpha(float a)
        {
            if (scratchLayerRenderer == null)
            {
                return;
            }

            Color c = scratchLayerRenderer.color;
            c.a = a;
            scratchLayerRenderer.color = c;
        }
    }
}