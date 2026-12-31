using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Busca
    {


        // Buscando uma Música 
        public Album buscar (Banda banda, string nome)
        {
            foreach(Album a in banda.albuns)
            {
                if(a.Nome.Contains(nome))
                {
                    Console.WriteLine($"Álbum encontrado: {a.Nome}");
                    return a;
                }
            }
            Console.WriteLine("Álbum não encontrado!");
            return null;
        }

    }
}
