//Calculando a idade:


//Imagine que você está desenvolvendo um sistema para um cadastro de usuários. Uma das funcionalidades desse sistema é calcular a idade do usuário para oferecer conteúdo e serviços adequados à sua faixa etária.

//Escreva um programa em C# que, a partir do ano de nascimento de uma pessoa, calcule a idade com base no ano atual.







/*using System;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;
namespace Exercicios
{
    public class Exercicio01
    {
        public static void Executar()
        {
            // seu código aqui
            Console.Write("Digite seu ano de nascimento: ");
            int anoNascimento;

            if (int.TryParse(Console.ReadLine(), out anoNascimento))
            {
                Console.WriteLine("Ano válido: " + anoNascimento);
            }
            else
            {
                Console.WriteLine("Você digitou um valor inválido!");
            }

            int anoAtual = DateTime.Now.Year;

            int idade = anoAtual - anoNascimento;

            Console.WriteLine($"Atualmente a sua idade é:{idade} anos");
        }
    }
}*/

//(parte mais importante)
//if (int.TryParse(Console.ReadLine(), out anoNascimento))

//Aqui acontece tudo:

//Console.ReadLine() → pega o que o usuário digitou (como texto)

//int.TryParse(...) → tenta converter esse texto para número inteiro

//👉 Se der certo:

//o valor convertido vai para anoNascimento

//o if entra como true

//👉 Se der errado (ex: digitou "abc"):

//não quebra o programa

//o if vira false

//📌 O out anoNascimento significa:

//“Se conseguir converter, guarda o resultado dentro dessa variável”

/* ************************************************************************** */

//💡 Resumão:

//TryParse = tenta converter sem quebrar o programa

//out = devolve o valor convertido pra variável

//if = decide se deu certo ou não









//EXEMPLO SIMPLES:

//Nessa atividade, exploramos o tipo int (inteiro) e a subtração usando o operador -. O objetivo foi calcular a idade de uma pessoa com base no ano de nascimento e no ano atual. Para isso:

//Declaramos duas variáveis: uma para armazenar o ano de nascimento e outra para armazenar o ano atual.
//Utilizamos o operador de subtração (-) para calcular a diferença entre o ano atual e o ano de nascimento, obtendo assim a idade.
//E por fim, exibimos a resultado através do Console.WriteLine.

//int anoNascimento2 = 1997;
//int anoAtual2 = 2025;

//int idade2 = anoAtual2 - anoNascimento2;

//Console.WriteLine("Sua idade é: " + idade2 + " anos");

