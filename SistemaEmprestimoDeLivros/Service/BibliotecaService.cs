using SistemaEmprestimoDeLivros.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEmprestimoDeLivros.Service
{
    class BibliotecaService
    {
        private List<Livro> livros = new List<Livro>();
        private List<Usuario> usuarios = new List<Usuario>();
        private List<Emprestimo> emprestimos = new List<Emprestimo>();

        private int LivroIdCounter = 1;
        private int UsuarioIdCounter = 1;
        private int EmprestimoIdCounter = 1;





        public void MenuPrincipal()
        {
            while (true)
            {
                Console.WriteLine("\n ============== MENU BIBLIOTECA ==============");
                Console.WriteLine("1. Gerenciar Livros");
                Console.WriteLine("2. Gerenciar Usuários");
                Console.WriteLine("3. Gerenciar Empréstimos");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");
                var opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": MenuLivros(); break;
                    case "2": MenuUsuarios(); break;
                    case "3": MenuEmprestimos(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção inválida!"); break;

                }
            }
        }

        private void MenuLivros()
        {
            while (true)
            {
                Console.WriteLine("\n ============== GERENCIAR LIVROS ==============");
                Console.WriteLine("1. Adicionar Livro");
                Console.WriteLine("2. Listar Livro");
                Console.WriteLine("3. Atualizar Livro");
                Console.WriteLine("4. Remover Livro");
                Console.WriteLine("0. Voltar");
                Console.Write("Escolha uma opção: ");
                var opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarLivro(); break;
                    case "2": ListarLivros(); break;
                    case "3": AtualizarLivro(); break;
                    case "4": RemoverLivro(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção inválida!"); break;
                }
            }

        }

        private void MenuUsuarios()
        {
            while (true)
            {
                Console.WriteLine("\n ============== GERENCIAR USUÀRIOS ==============");
                Console.WriteLine("1. Adicionar Usuários");
                Console.WriteLine("2. Listar Usuários");
                Console.WriteLine("3. Atualizar Usuários");
                Console.WriteLine("4. Remover Usuários");
                Console.WriteLine("0. Voltar");
                Console.Write("Escolha uma opção: ");
                var opcao = Console.ReadLine();
                
                switch (opcao)
                {
                    case "1": AdicionarUsuario(); break;
                    case "2": ListarUsuarios(); break;
                    case "3": AtualizarUsuario(); break;
                    case "4": RemoverUsuario(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção inválida!"); break;
                }
            }


        }
        private void MenuEmprestimos()
        {
            while (true)
            {
                Console.WriteLine("\n ============== GERENCIAR EMPRÉSTIMOS ==============");
                Console.WriteLine("1. Adicionar Empréstimo");
                Console.WriteLine("2. Listar Empréstimos Ativos");
                Console.WriteLine("3. Devolver Livro");
                Console.WriteLine("4. Hístorico de Emprestimos por Usuários");
                Console.WriteLine("0. Voltar");
                Console.Write("Escolha uma opção: ");
                var opcao = Console.ReadLine();

                
                switch (opcao)
                {
                    case "1": AdicionarEmprestimo(); break;
                    case "2": ListarEmprestimosAtivos(); break;
                    case "3": DevolverLivro(); break;
                    case "4": HistoricoEmprestimosUsuario(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção inválida!"); break;
                }
            }
        }

        // Implementação dos métodos de gerenciamento de livros, usuários e empréstimos aqui
        //Metodo livro
        private void AdicionarLivro()
        {
            Console.WriteLine("\n ============== ADICIONAR LIVRO ==============");
            Console.Write("Digite o título do livro: ");
            var titulo = Console.ReadLine();
            Console.Write("Digite o autor do livro: ");
            var autor = Console.ReadLine();
            
            var livro = new Livro
            {
                Id = LivroIdCounter++,
                Titulo = titulo,
                Autor = autor,
                
            };
            livros.Add(livro);
            Console.WriteLine("Livro adicionado com sucesso!");
        }
        
        private void ListarLivros()
        {
            Console.WriteLine("\n ============== LISTA DE LIVROS ==============");
            foreach (var livro in livros)
            {
                string status = livro.Disponivel ? "Disponivel" : "Emprestado";
                Console.WriteLine($"ID: {livro.Id} | Título: {livro.Titulo} | Autor: {livro.Autor} | {status}");
            }
        }

        private void AtualizarLivro() {
            Console.WriteLine("Id do livro a atualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro != null)
            {
                Console.Write("Novo título do livro: ");
                livro.Titulo = Console.ReadLine();

                Console.Write("Novo autor do livro: ");
                livro.Autor = Console.ReadLine();

                Console.WriteLine("Livro atualizado com sucesso!");
            } 
            else
            {
                Console.WriteLine("Livro não encontrado!");
                return;
            }
        }

        private void RemoverLivro()
        {
            Console.WriteLine("Id do livro a remover: ");
            int id = Convert.ToInt32(Console.ReadLine());
            
            livros.RemoveAll(l => l.Id == id);
            Console.WriteLine("Livro removido com sucesso!");
        }


        //Metodo usuario
        private void AdicionarUsuario()
        {
            Console.WriteLine("\n ============== ADICIONAR USUÁRIO ==============");
            Console.Write("Digite o nome do usuário: ");
            var nome = Console.ReadLine();
            Console.Write("Digite o email do usuário: ");
            var email = Console.ReadLine();
            var usuario = new Usuario
            {
                Id = UsuarioIdCounter++,
                Name = nome,
                Email = email
            };
            usuarios.Add(usuario);
            Console.WriteLine("Usuário adicionado com sucesso!");
        }

        private void ListarUsuarios()
        {
            Console.WriteLine("\n ============== LISTA DE USUÁRIOS ==============");
            foreach (var usuario in usuarios)
            {
                Console.WriteLine($"ID: {usuario.Id} | Nome: {usuario.Name} | Email: {usuario.Email}");
            }
        }

        private void AtualizarUsuario()
        {
            Console.WriteLine("Id do usuário a atualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
            {
                Console.Write("Novo nome do usuário: ");
                usuario.Name = Console.ReadLine();
                Console.Write("Novo email do usuário: ");
                usuario.Email = Console.ReadLine();
                Console.WriteLine("Usuário atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Usuário não encontrado!");
                return;
            }
        }
        private void RemoverUsuario()
        {
            Console.WriteLine("Id do usuário a remover: ");
            int id = Convert.ToInt32(Console.ReadLine());
            usuarios.RemoveAll(u => u.Id == id);
            Console.WriteLine("Usuário removido com sucesso!");
        }



        //Metodo emprestimo
        private void AdicionarEmprestimo()
        {
            Console.WriteLine("\n ============== ADICIONAR EMPRÉSTIMO ==============");
            Console.Write("Digite o ID do livro: ");
            int livroId = Convert.ToInt32(Console.ReadLine());
            var livro = livros.FirstOrDefault(l => l.Id == livroId && l.Disponivel);
            if (livro == null)
            {
                Console.WriteLine("Livro não disponível para empréstimo!");
                return;
            }
            Console.Write("Digite o ID do usuário: ");
            int usuarioId = Convert.ToInt32(Console.ReadLine());
            var usuario = usuarios.FirstOrDefault(u => u.Id == usuarioId);
            if (usuario == null)
            {
                Console.WriteLine("Usuário não encontrado!");
                return;
            }
            var emprestimo = new Emprestimo
            {
                Id = EmprestimoIdCounter++,
                LivroId = livroId,
                UsuarioId = usuarioId,
                DataEmprestimo = DateTime.Now,
                DataDevolucao = null
            };
            emprestimos.Add(emprestimo);
            livro.Disponivel = false;
            Console.WriteLine("Empréstimo adicionado com sucesso!");


        }

        private void ListarEmprestimosAtivos()
        {
            Console.WriteLine("\n ============== EMPRÉSTIMOS ATIVOS ==============");
            var emprestimosAtivos = emprestimos.Where(e => e.DataDevolucao == null).ToList();
            foreach (var emprestimo in emprestimosAtivos)
            {
                var livro = livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
                var usuario = usuarios.FirstOrDefault(u => u.Id == emprestimo.UsuarioId);
                Console.WriteLine($"ID: {emprestimo.Id} | Livro: {livro?.Titulo} | Usuário: {usuario?.Name} | Data Empréstimo: {emprestimo.DataEmprestimo}");
            }
        }

        private void DevolverLivro()
        {
            Console.WriteLine("Id do empréstimo a devolver: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var emprestimo = emprestimos.FirstOrDefault(e => e.Id == id && e.DataDevolucao == null);
            if (emprestimo != null)
            {
                emprestimo.DataDevolucao = DateTime.Now;
                var livro = livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
                if (livro != null)
                {
                    livro.Disponivel = true;
                }
                Console.WriteLine("Livro devolvido com sucesso!");
            }
            else
            {
                Console.WriteLine("Empréstimo não encontrado ou já devolvido!");
                return;
            }
        }

        private void HistoricoEmprestimosUsuario()
        {
            Console.WriteLine("Id do usuário para histórico: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
            {
                var historico = emprestimos.Where(e => e.UsuarioId == id).ToList();
                Console.WriteLine($"\n ============== HISTÓRICO DE EMPRÉSTIMOS DE {usuario.Name} ==============");
                foreach (var emprestimo in historico)
                {
                    var livro = livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
                    string status = emprestimo.DataDevolucao == null ? "Ativo" : $"Devolvido em {emprestimo.DataDevolucao}";
                    Console.WriteLine($"ID: {emprestimo.Id} | Livro: {livro?.Titulo} | Data Empréstimo: {emprestimo.DataEmprestimo} | Status: {status}");
                }
            }
            else
            {
                Console.WriteLine("Usuário não encontrado!");
                return;
            }
        }

        
}
}
