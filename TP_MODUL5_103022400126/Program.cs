using System;

namespace TP_MODUL5_103022400126
{
    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser<string>("Kiki");
        }
    }

    public class HaloGeneric
    {
        public void SapaUser<T>(T X)
        {
            Console.WriteLine("Halo user " + X);
        }
    }
}