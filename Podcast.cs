using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Podcast
    {

        List<Episodio> episodios = new List<Episodio>();

        public string Nome { get; set; }
        public string Host { get; set; }

        public Podcast(string nome, string host)
        {
            Nome = nome;
            Host = host;
        }

        public void AdicionarEpisodio(Episodio episodio)
        {
            episodios.Add(episodio);
        }

        public void ExibirDetalhes()
        {
            var ordenados = episodios.OrderBy(m => m.Titulo);

            foreach(var teste in ordenados)
            {
                Console.WriteLine($"Nome: {Nome} - Host: {Host} Episodios: {teste}");
            }
        }


    }
}
