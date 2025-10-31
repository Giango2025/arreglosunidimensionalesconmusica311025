using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;

namespace JPS11_6414
{
    internal class Program
    {
        static string[] ListaCanciones = { "Creep.mp3", "The Reason.mp3", "Joji.mp3" };
        static void Main(string[] args)
        {
            mostrar();

        }
        static void mostrar()
        {
            Console.WriteLine("...Voy a reproducir una lista de tus canciones favoritas...");
            Console.WriteLine("Por favor presiona cualquier tecla para cambiar de cancion");
            Console.WriteLine("PRESIONA ENTER");
            Console.ReadKey();
            for (int i = 0; i < ListaCanciones.Length; i++) { 
                Console.WriteLine(ListaCanciones[i]);
                AudioFileReader cancionACTUAL = new AudioFileReader (ListaCanciones[i]);
                WaveOutEvent reproductor = new WaveOutEvent();
                reproductor.Init (cancionACTUAL);
                reproductor.Play();
                Console.ReadKey();
                reproductor.Stop();
                
            }
   
            
        }
    }
}
