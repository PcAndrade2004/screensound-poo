using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Album
    {
        private List<Musica> musicas = new List<Musica>();
        public string Nome { get; set; }
        public int DuracaoTotal => musicas.Sum(m => m.Duracao);

        // Construtor

        public Album(string nome)
        {
            Nome = nome;
        }

        public void AdicionarMusica(Musica musica)
        {
            musicas.Add(musica);
        }


        public void ExibirMusicasDoAlbum()
        {
            Console.WriteLine($"\nLista de Músicas do albúm: ( {Nome} )");
            foreach(var musica in musicas) 
            {
                Console.WriteLine($"Música: {musica.Nome}");
            }
            Console.WriteLine($"Para ouvir esse albúm inteiro você precisa de: {DuracaoTotal}");
        }
    }
}
