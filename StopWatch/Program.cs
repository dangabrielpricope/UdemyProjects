using System;
using System.Diagnostics;



namespace StopWatch
{
   
    
    class StopWatch
    {
        private DateTime _start;
        private DateTime _stop;
       

        public void Start()
        {
           if (_start != default(DateTime))
            {
                Console.WriteLine("Cronometrul este deja pornit. Apasa Stop pentru a opri cronometrul.");
                return;
            }

            _start = DateTime.Now;

            Console.WriteLine("Cronometrul a pornit la:" + _start);

           
        }

        public void Stop()
        {
            if (_start == default(DateTime))
            {
                Console.WriteLine("Cronometrul nu a fost pornit. Apasa Start pentru a porni cronometrul.");
                return;
            }

            _stop = DateTime.Now;
            Console.WriteLine("Cronometrul s-a oprit la:" + _stop);
            TimeSpan elapsedTime = _stop - _start;
            Console.WriteLine($"Timpul scurs: {elapsedTime:hh\\:mm\\:ss}");

            _start = default(DateTime);
                
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
           
            StopWatch stopWatch = new StopWatch();
            /* stopWatch.Start();
             Console.WriteLine("Apasa Enter pentru a opri cronometrul...");
             Console.ReadLine();
             stopWatch.Stop();*/


            Console.WriteLine("Cronometru:");
            Console.WriteLine("1. Start");
            Console.WriteLine("2. Stop");
            Console.WriteLine("3. Exit");
             while (true)
             {
                 Console.WriteLine("Alege o optiune:");
                 string? option = Console.ReadLine();
                 if (option == null)
                 {
                     Console.WriteLine("Optiune invalida. Incearca din nou.");
                     continue;
                 }
                 if (option == "1")
                 {
                     stopWatch.Start();

                 }
                 else if (option == "2")
                 {
                   
                    stopWatch.Stop();
                     
                 }
                 else if (option == "3")
                 {
                     Console.WriteLine("La revedere!");
                     break;
                 }
                 else
                 {
                     Console.WriteLine("Optiune invalida. Incearca din nou.");
                 }
             }

            
        }
    }
}
