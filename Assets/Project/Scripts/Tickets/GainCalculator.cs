using System;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    public static class GainCalculator
    {
        public static float Multiplier(int normaleReveles, float hauteurGain = 0.42f, float raisonExponentielle = 1.42f)
        {
            if (normaleReveles <= 0)
            {
                return 0;
            }
            /*
             * Augmentation exponentielle des gains possibles à chaque cases gagnantes ( -1 car r puissance 0 est égal à 1
             * on veut pas que si 0 cases gratés qu'il n'y ait un multiplicateur de 1 )
             */
            return hauteurGain * (Mathf.Pow(raisonExponentielle, normaleReveles) - 1f);
        }

        /*
         * hauteurGain et raisonExponentielle sont prix de façon à ce que le gain ne soit possible que quand le joueur à
         * enchainé 4 tirages réussit d'affilés
         */
        public static int Gain(int prixAchatTicket, int normaleReveles, float hauteurGain = 0.42f, float raisonExponentielle = 1.42f)
        {
            /*
             * Chaques tickets a le même calcul du prix du gain, seul le prix du ticket change les gains finaux
             */
            return Mathf.RoundToInt(prixAchatTicket * Multiplier(normaleReveles, hauteurGain, raisonExponentielle));
        }
    }
}


