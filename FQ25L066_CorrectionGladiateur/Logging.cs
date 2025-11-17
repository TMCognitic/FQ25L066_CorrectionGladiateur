using FQ25L066_CorrectionGladiateur.Patterns.Mediator;

namespace FQ25L066_CorrectionGladiateur;

public class Logging
{
    public Logging()
    {
        Messenger<string>.Instance.Register(OnNewMessage);
    }

    private void OnNewMessage(string message)
    {
        Console.WriteLine(message);
    }
}