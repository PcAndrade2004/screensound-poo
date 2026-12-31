using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Banda
    {

        private List<Album> albuns = new List<Album>();
        public string Nome { get;}

        // Construtor
        public Banda (string nome)
        {
            Nome = nome;
        }
        public void AdicionarAlbum(Album album)
        {
            albuns.Add(album);
        }


        public void ExibirDiscografia()
        {
            Console.WriteLine($"Discografia da Banda {Nome}");

            foreach(var t in albuns)
            {
                Console.WriteLine($"Álbum: {t.Nome} - Duração: {t.DuracaoTotal} ");
            }
        }
    }
}
