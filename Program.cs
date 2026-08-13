int idadeParticipante = 17;
bool temAutorizacaoPais = true;
bool jaJogouAntes = false;
bool maiorOuIgual16 = true;
bool exatamente17 = true;

bool podeJogar1 = (idadeParticipante >= 16 && (temAutorizacaoPais));
bool podeJogar2 = (idadeParticipante >= 16 && (jaJogouAntes));
bool naoPodeJogar = (temAutorizacaoPais);

Console.WriteLine($"Idade do Participante: {idadeParticipante}");
Console.WriteLine($"Tem Autorização dos Pais: {temAutorizacaoPais}");
Console.WriteLine($"Já Jogou Antes: {jaJogouAntes}");

Console.WriteLine($"Maior ou Igual a 16: {maiorOuIgual16}");
Console.WriteLine($"Exatamente 17: {exatamente17}");
Console.WriteLine($"Pode Jogar 1: {podeJogar1}");
Console.WriteLine($"Pode Jogar 2: {podeJogar2}");
Console.WriteLine($"Não pode Jogar: {naoPodeJogar}");