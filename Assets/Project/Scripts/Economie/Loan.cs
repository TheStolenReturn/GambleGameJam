using System;

namespace Project.Scripts.Economie
{
    /*
     * Représente un prét individuel emprunté à la banque
     */
    [Serializable]
    public class Loan
    {
        public float Principal;
        public float Interest;

        public Loan(float principal)
        {
            Principal = principal;
            Interest = 0f;
        }

        public float Total()
        {
            return Principal + Interest;
        }
    }
}
    