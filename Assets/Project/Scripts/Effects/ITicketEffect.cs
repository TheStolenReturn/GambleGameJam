using Project.Scripts.Core;
namespace Project.Scripts.Effects
{
    /*
     * Permet de centraliser / accéder facilement au type d'objet que l'on veut appeller
     */
    public interface ITicketEffect
    {
        void Apply(GameContext ctx);
    }
}