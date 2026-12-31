using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Musica
    {
        public Genero genero { get; set; }

        public string Nome { get; set; }
        public Banda Artista { get; }
        public int Duracao { get; set; }
        public bool Disponivel { get; set; }
        public string DescricaoResumida 
        {
            get
            {
                return $"A musica {Nome} pertence á banda {Artista}";
            }
        }

        // Construtor
        public Musica (Banda artista, string nome)
        {
            Artista = artista;
            Nome = nome;
        }

        public void ExibirFichaTecnica()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Artista: {Artista.Nome}");
            Console.WriteLine($"Duração: {Duracao}");
            Console.WriteLine($"Genero: {genero.GeneroMusica}");
            if (Disponivel)
            {
                Console.WriteLine("Disponivel no plano.");
            }else
            {
                Console.WriteLine("Adquira o plano plus Plus+");
            }
        }
    }
}
