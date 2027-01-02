using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Episodio
    {

        public List<string> convidados { get; set; } = new List<string>();
        public int  Numero { get; set; }
        public string Titulo { get; set; }
        public string Duracao { get; set; }

        public string Resumo { get; set; }


        public void ExibirResumoCompleto()
        {
            Console.WriteLine($"Numero: {Numero} - Titulo: {Titulo} - Duração: {Duracao}");

            if (convidados.Count == 0)
            {
                string separados = string.Join(", ", convidados);
                Console.WriteLine($"Convidados: {separados}");
            }
            else
            {
                Console.WriteLine("Este episódio não possui convidados.");
            }
        }
    }
}
