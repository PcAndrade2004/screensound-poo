using ScreenSound;

Console.WriteLine("Screen Sound");

// Criando o objeto Musica
Musica musica = new Musica();
musica.Nome = "Resenha 011";
musica.Artista = "Geral";
musica.Duracao = 12;
musica.Disponivel = true;
Console.WriteLine(musica.DescricaoResumida);

Musica musica2 = new Musica();
musica2.Nome = "Meu erros";
musica2.Artista = "Rogerio";
musica2.Duracao = 11;
musica2.Disponivel = false;

musica.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();

Console.ReadKey();