using Modul4_103022400048;

class Program
{
    static void Main(string[] args)
    {
        //1
        KodePaket kp = new KodePaket(); 

        Console.WriteLine(kp.GetKodePaket("Basic"));
        Console.WriteLine(kp.GetKodePaket("Traveler"));
        Console.WriteLine(kp.GetKodePaket("Student"));

        Console.WriteLine();

        //2
        MesinKopi mesin = new MesinKopi();

        mesin.ChangeState("POWER_ON");
        mesin.ChangeState("START_BREW");
        mesin.ChangeState("FINISH_BREW");
        mesin.ChangeState("START_MAINTENANCE");
        mesin.ChangeState("FINISH_MAINTENANCE");
        mesin.ChangeState("POWER_OFF");
        mesin.ChangeState("START_BREW");

        Console.WriteLine();
    }
}
