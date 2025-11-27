using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conexao_Solidaria
{
    public class ClasseUsuario
    {
        // ---------------------------
        // 1) CAMPOS PRIVADOS
        // ---------------------------
        private string nome;
        private string email;
        private string senhaHash;
        private int perfil;

        // ---------------------------
        // 2) CONSTRUTOR
        // ---------------------------
        public ClasseUsuario(string nome, string email, string senhaHash, int perfil)
        {
            this.nome = nome;
            this.email = email;
            this.senhaHash = senhaHash;
            this.perfil = perfil;
        }

        // ---------------------------
        // 3) GETTERS E SETTERS
        // ---------------------------
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string SenhaHash
        {
            get { return senhaHash; }
            set { senhaHash = value; }
        }

        public int Perfil
        {
            get { return perfil; }
            set { perfil = value; }
        }

        // ---------------------------
        // 4) MÉTODO GERAL (com passagem e retorno)
        // ---------------------------
        public string Resumo()
        {
            return $"Usuário: {nome} | Email: {email} | Perfil: {perfil}";
        }

        // ---------------------------
        // 5) EXEMPLO DE REGRA DE NEGÓCIO (com THROW customizado)
        // ---------------------------
        public void ValidarSenha(string senha)
        {
            if (senha.Length < 6)
            {
                throw new Exception("A senha deve conter pelo menos 6 caracteres.");
            }
        }
    }
}

