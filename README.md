# Sistema de Emprestimo de Livros
<br><br><br><br>
Sistema simples para gerenciamento de empréstimo de livros em uma biblioteca. Permite cadastro de livros, leitores e controle de empréstimos e devoluções.
<br><br><br><br>
Principais funcionalidades
<br>•	Gerenciamento de livros (cadastro, edição, remoção)
<br>•	Cadastro e gerenciamento de leitores
<br>•	Empréstimo e devolução de livros com verificação de disponibilidade
<br>•	Registro de histórico de empréstimos
<br><br><br><br>
Tecnologias
  <br>•	.NET 10
  <br>•	C#
  <br>•	Projeto estruturado em solução Visual Studio (.slnx)
<br><br><br><br>
Como executar (desenvolvimento)
1.	Restaurar pacotes: dotnet restore
2.	Compilar: dotnet build
3.	Executar: dotnet run --project <caminho-do-projeto-principal>
<br><br><br><br>
Estrutura relevante
<br>•	SistemaEmprestimoDeLivros.slnx — solução principal
<br>•	Service/BibliotecaService.cs — lógica de negócio de empréstimos
<br>•	Outros diretórios: modelos, repositórios e interfaces conforme convenção do projeto
