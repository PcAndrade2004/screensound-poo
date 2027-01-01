using ScreenSound;

Console.WriteLine("Screen Sound");

Banda queen = new Banda("Queen");

Album albumDoQueen = new Album("A night at te opera");

Genero rock = new Genero();
rock.GeneroMusica = "Rock";

Musica musica1 = new Musica(queen, "Love of my life");
musica1.Duracao = 213;
musica1.genero = rock;

Musica musica2 = new Musica(queen, "Bohemian Rhapsody");
musica2.Duracao = 354;
musica2.genero = rock;

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);
queen.AdicionarAlbum(albumDoQueen);

musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();
albumDoQueen.ExibirMusicasDoAlbum();
queen.ExibirDiscografia();

Busca busca1 = new Busca();
busca1.buscar(queen, "A night at te opera");

Busca buscaMusica = new Busca();
buscaMusica.BuscarMusica(albumDoQueen, "Love of my life");


Console.WriteLine("\n===== Informações Usuário =======\n");
Usuario usuario1 = new Usuario("Paulo Cesar", "pcandradeoliveira@gmail.com", "040704Pc");
usuario1.ExibirCadastroUsuario();
usuario1.AlterarSenha("12345678");







Console.ReadKey();