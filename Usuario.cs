using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenSound
{
    internal class Usuario
    {
        public string Nome { get; }
        public string Email { get; set; }
        private string Senha { get; set; }

        public Usuario(string nome, string email, string SenhaInicial)
        {
            Nome = nome;
            Email = email;
            Senha = SenhaInicial;
        }

        // Alterar Senha 
        public bool AlterarSenha(string novaSenha)
        {
            if(novaSenha.Contains(Senha))
            {
                Console.WriteLine("Senha não pode ser igual");
                return false;
            }
            Console.WriteLine("Senha alterada com sucesso!");
            Senha = novaSenha;
            return true;
        }

        public void ExibirCadastroUsuario()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Email: {Email}");
        }

    }
}
