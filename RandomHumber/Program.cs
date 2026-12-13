

int numeroSorteado = Random.Shared.Next(1, 101);
bool acertou = false;



do
{

 
    Console.WriteLine(@"
▒█▀▀█ █▀▀█ █▀▀▄ █▀▀▄ █▀▀█ █▀▄▀█ 　 ▒█░▒█ █░░█ █▀▄▀█ █▀▀▄ █▀▀ █▀▀█ 
▒█▄▄▀ █▄▄█ █░░█ █░░█ █░░█ █░▀░█ 　 ▒█▀▀█ █░░█ █░▀░█ █▀▀▄ █▀▀ █▄▄▀ 
▒█░▒█ ▀░░▀ ▀░░▀ ▀▀▀░ ▀▀▀▀ ▀░░░▀ 　 ▒█░▒█ ░▀▀▀ ▀░░░▀ ▀▀▀░ ▀▀▀ ▀░▀▀");
    Console.WriteLine("\n Bem vindo ao RandomHumber");
    Console.WriteLine(" Adivinhe o número escolhido por mim ");
    Console.WriteLine(" \n Digite um número entre 1 e 100");
    int numberChosen = int.Parse(Console.ReadLine());

    if (numberChosen < 1 || numberChosen > 100)
    {
        Console.WriteLine("amigo?????? é um número de 1 a 100!");
    }
    else if (numberChosen < numeroSorteado)
    {
        Console.WriteLine("chute mais alto");
    }
    else if (numberChosen > numeroSorteado)
    {
        Console.WriteLine("chute mais baixo");
    }
    else
    {
        Console.WriteLine("Parabens amigão você adivinhou!");
        acertou = true;
    }

} while (!acertou);
