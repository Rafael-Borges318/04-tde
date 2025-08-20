double saldo = 1000.00;
int opcao;
do
{
    Console.WriteLine("Olá! Digite o número da operação a ser realizada:");
    Console.WriteLine("1 - Ver Saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Sair");
    opcao = Convert.ToInt32(Console.ReadLine());
    switch (opcao)
    {
        case 1:
            Console.WriteLine($"O seu saldo é: {saldo}");
            break;
        case 2:
            Console.WriteLine("Digite o valor a ser depositado:");
            double deposito = Convert.ToDouble(Console.ReadLine());
            if (deposito > 0)
            {
                saldo = saldo + deposito;
                Console.WriteLine("Depósito concluído com sucesso!");
            }
            else
            {
                Console.WriteLine("Valor inválido");
            }
            break;
        case 3:
            Console.WriteLine("Digite o valor que deseja sacar:");
            double sacar = Convert.ToDouble(Console.ReadLine());
            if (sacar <= saldo)
            {
                saldo -= sacar;
                Console.WriteLine("Saque realizado com sucesso!");
            }
            else
            { Console.WriteLine("Saldo insuficiente!"); }
            break;
        case 4:
            Console.WriteLine("Sessão finalizada com sucesso!");
            break;
        default:
            Console.WriteLine("Valor inválido");
            break;
    }
} while (opcao != 4);

