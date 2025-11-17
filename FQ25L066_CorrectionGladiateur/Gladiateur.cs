using FQ25L066_CorrectionGladiateur.Patterns.Mediator;
using FQ25L066_CorrectionGladiateur.Patterns.Observer;

namespace FQ25L066_CorrectionGladiateur;

public class Gladiateur : ILifeStateChanged
{
    public event Action<Gladiateur>? IsDeadHandler;

    private int _pv;
    public string Nom { get; }

    public int PV 
    {
        get 
        {
            return _pv;
        } 
        private set 
        {
            _pv = value;
            if(_pv <= 0)
                IsDeadHandler?.Invoke(this);
        } 
    }

    public Gladiateur(string nom)
    {
        Nom = nom;
        PV = 100;        
    }

    public void Frappe(Gladiateur cible)
    {
        int random = Random.Shared.Next(4) + 1;
        Messenger<string>.Instance.Send($"{Nom} frappe {cible.Nom} et lui inflige {random} point de dégats");
        //Retirer des PV sur base d'un random Random.Shared.Next(4)
        cible.PV -= random;
    }
}