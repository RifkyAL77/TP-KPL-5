using System;

namespace TP_MODUL5_103022400126
{
    class Program
    {
        static void Main(string[] args)
        {
            DataGeneric<string> dataNIM = new DataGeneric<string>("103022400126");
            dataNIM.PrintData();

            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser<string>("Kiki");
        }
    }

    public class DataGeneric<T>
    {
        public T Data { get; set; }

        public DataGeneric(T data)
        {
            this.Data = data;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + Data);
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