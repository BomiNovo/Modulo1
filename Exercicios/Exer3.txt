string nomeProfissional = "João Programador";
string emailContato = "joãoprog@exemplo.com";
int anoNascimento = 2007;
bool estaDisponivel = true;
int anoAtual = DateTime.Now.Year;
int idade = anoAtual - anoNascimento;

Console.WriteLine($"Nome: {nomeProfissional}");
Console.WriteLine($"Email: {emailContato}");
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"Idade: {idade} anos");
Console.WriteLine(estaDisponivel ? "Disponivel para projetos!" : "Não disponivel para projetos");
Console.ReadLine();
Console.ReadKey();