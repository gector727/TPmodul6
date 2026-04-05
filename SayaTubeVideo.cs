using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace TPmodul6_103082400004
{
    public class SayaTubeVideo
    {
        private int id;
        private string title;
        private int playCount;

        public SayaTubeVideo(string title)
        {
            Debug.Assert(title != null && title.Length <= 100, "Error: Judul video memiliki panjang maksimal 100 karakter dan tidak berupa null.");

            Random rnd = new Random();
            this.id = rnd.Next(10000, 99999);
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 10000000 && count >= 0, "Error: Input penambahan play count maksimal 10.000.000 per panggilan.");
            try
            {
                checked
                {
                    playCount += count;
                }
            }
            catch (OverflowException e)
            {
                Console.WriteLine("\n[Exception Caught] Penambahan play count melebihi batas tertinggi integer!");
                Console.WriteLine("Pesan Error: " + e.Message);
            }
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine($"Video ID   : {id}");
            Console.WriteLine($"Title      : {title}");
            Console.WriteLine($"Play Count : {playCount}");
        }
    }
}