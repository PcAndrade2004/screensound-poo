using ScreenSound;

Console.WriteLine("Screen Sound");

// Criando o objeto Musica
Musica musica = new Musica();
musica.nome = "Resenha 011";
musica.artista = "Geral";
musica.duracao = 12;
musica.disponivel = true;

Musica musica2 = new Musica();
musica2.nome = "Meu erros";
musica2.artista = "Rogerio";
musica2.duracao = 11;
musica2.disponivel = false;


musica.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();



Console.ReadKey();