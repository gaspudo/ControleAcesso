using ControleAcesso;

Console.WriteLine("=== TERMINAL DE ACESSO SMART ===");

IValidavel usuarioTentandoEntrar;

Console.WriteLine("Quem está tentando entrar? (1) GERENTE | (2) OPERADOR");


string escolha = Console.ReadLine();

Console.Write("Informe seu nome: ");
string nome = Console.ReadLine();

switch (escolha)
{
    case "1":
        Gerente g = new Gerente(nome);
        g.BoasVindas();
        usuarioTentandoEntrar = g;
        break;
    case "2":
        Operador o = new Operador(nome);
        o.BoasVindas();
        usuarioTentandoEntrar = o;
        break;
    default:
        Console.WriteLine("Opção inválida! O sistema será encerrado.");
        return;
}

if (usuarioTentandoEntrar.Validar()) {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n[Sucesso] Acesso Liberado. Bem vindo!");
} else {
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n[ERRO] Acesso Negado. Credenciais Inválidas");
}

Console.ResetColor();
Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();
