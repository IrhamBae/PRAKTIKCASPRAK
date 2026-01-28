namespace Mobil
{
    internal class Program
    {
        
        class mesinAntreanBola
        {
            private static mesinAntreanBola _instance;
            private int antrean = 0;

            public static mesinAntreanBola Instance
            {
                get
                {
                    if (_instance == null)
                    {
                        _instance = new mesinAntreanBola();
                    }
                    return _instance;
                }
            }

            public int ambilAntrean()
            {
                antrean++;
                return antrean;
            }
        }
        
        static void Main(string[] args)
        {
            mesinAntreanBola a = mesinAntreanBola.Instance;
            mesinAntreanBola b = mesinAntreanBola.Instance;

            Console.WriteLine("Nomor Antrian Bola dari a: " + a.ambilAntrean());
            Console.WriteLine("Nomor Antrian Bola dari b: " + a.ambilAntrean());
            
        }
    }
}
