namespace TPmodul6_103082400004
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SayaTubeVideo video = new SayaTubeVideo("Tutorial Design By Contract – Muh Aqsa Sirojudin");
            Console.WriteLine("=== Detail Awal ===");
            video.PrintVideoDetails();

            Console.WriteLine("\n=== Menjalankan Loop Penambahan Play Count ===");
            for (int i = 0; i < 215; i++)
            {
                video.IncreasePlayCount(10000000);
            }

            Console.WriteLine("\n=== Detail Akhir (Setelah Overflow) ===");
            video.PrintVideoDetails();

            Console.ReadLine();
        }
    }
}
