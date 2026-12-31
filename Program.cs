using ScreenSound;

Console.WriteLine("Screen Sound");


Genero rock = new Genero();
rock.GeneroMusica = "Rock";

Album albumDoQueen = new Album();
albumDoQueen.Nome = "A night at te opera";

Musica musica1 = new Musica();
musica1.Nome = "Love of my life";
musica1.Duracao = 213;
musica1.genero = rock;

Musica musica2 = new Musica();
musica2.Nome = "Bohemian Rhapsody";
musica2.Duracao = 354;
musica2.genero = rock;

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);

Banda queen = new Banda();
queen.Nome = "Queen";
queen.AdicionarAlbum(albumDoQueen);

queen.ExibirDiscografia();





Console.ReadKey();