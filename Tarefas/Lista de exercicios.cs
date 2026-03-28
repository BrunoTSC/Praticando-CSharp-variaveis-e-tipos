using System;
using System.Net;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;


class Atividades
{
    static void Main(string[] args)
    {
        Console.WriteLine("Escolha um exercício:");
        Console.WriteLine("1 - Calcular idade");
        Console.WriteLine("2 - Doação");
        Console.WriteLine("3 - Conversão de distância");
        Console.WriteLine("4 - Conversão de horas para minutos");
        Console.WriteLine("5 - Calcule a área de um retângulo");
        Console.WriteLine("6 - Calcule a média de notas"); 
        Console.WriteLine("7 - Conversão de tipos");
        Console.WriteLine("8 - Controle de vidas em um jogo");
        Console.WriteLine("9 - Aumento de salário");
        Console.WriteLine("10 - Calculando a área e o perímetro ");

        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                Exercicios.Exercicio01.Executar();
                break;

            case "2":
                Exercicios.Exercicio02.Executar();
                break;

            case "3":
                Exercicios.Exercicio03.Executar();
                break;

            case "4":
                Exercicios.Exercicio04.Executar();
                break;

            case "5":
                Exercicios.Exercicio05.Executar();
                break;
            case "6":
                Exercicios.Exercicio06.Executar();
                break;
            case "7":
                Exercicios.Exercicio07.Executar();
                break;
            case "8":
                Exercicios.Exercicio08.Executar();
                break;
            case "9":
                Exercicios.Exercicio09.Executar();
                break;
            case "10":
                Exercicios.Exercicio10.Executar();
                break;
        }
    }
}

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
    public class Exercicio02
    {
        public static void Executar()
        {
            Console.Write("Digite o valor que deseja doar: ");
            int valorRecebido = int.Parse(Console.ReadLine());

            Console.Write("Deseja doar de forma anonima, digite sim ou não: ");
            bool resposta = Console.ReadLine().ToLower() == "sim";

            Console.Write("Digite o tipo de conta para a doação, sendo P (poupança) e C (corrente) : ");
            string tipoConta = Console.ReadLine().ToUpper();
            //string poupanca = "P";
            //string corrente = "C";

            if (resposta)
            {
                Console.WriteLine("Doação anônima selecionada.");
            }
            else
            {
                //Console.WriteLine("Doação não anônima selecionada. Digite o seu nome: ");
                Console.Write("Digite o seu nome: ");
                string nomeDoador = Console.ReadLine();
                Console.WriteLine($"{nomeDoador}, obrigado por sua doação!");
            }
            //if (poupanca == "P")
            if (tipoConta == "P")
            {
                Console.WriteLine("Doação para conta poupança selecionada.");
            }
            //else if (corrente == "C")
            else if (tipoConta == "C")
            {
                Console.WriteLine("Doação para conta corrente selecionada.");
            }
            else
            {
                Console.WriteLine("Tipo de conta inválida. Por favor, escolha P para poupança ou C para corrente.");
            }
            Console.WriteLine("\n--- RESUMO ---");
            Console.WriteLine("Valor recebido: R$" + valorRecebido);
            Console.WriteLine("Doação anônima: " + resposta);
            Console.WriteLine("Tipo de conta: " + tipoConta);
        }
        /*Console.WriteLine("Valor recebido: " + valorRecebido);
        Console.WriteLine(resposta ? "Doação anônima" : "Doação não anônima");
        Console.WriteLine("Tipo de conta: " + (poupanca == "P" ? "Poupança" : corrente == "C" ? "Corrente" : "Desconecido"));
        }*/
    }
    public class Exercicio03
    {
        public static void Executar()
        {
            double quilometros = 1.60934;
            double milha = quilometros;
            Console.WriteLine("Digite a distância em milhas: ");


            int distanciaMilhas = int.Parse(Console.ReadLine());


            double distanciaQuilometros = distanciaMilhas * quilometros;
            Console.WriteLine($"A distância de {distanciaMilhas} milhas é equivalente a {distanciaQuilometros} quilômetros.");
        }
    }
    public class Exercicio04
    {
        public static void Executar()
        {
            Console.WriteLine("Digite quantos minutos deseja converter em horas: ");

            int minutos = int.Parse(Console.ReadLine());
            int horas = minutos / 60;

            int minutosRestantes = minutos % 60;

            Console.WriteLine($"Tempo: {horas} horas e {minutosRestantes} minutos");

        }
    }
    public class Exercicio05
    {
        public static void Executar()
        {
            Console.WriteLine("Digite a largura do retângulo: ");
            double largura = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite o comprimento do retângulo: ");
            double comprimento = double.Parse(Console.ReadLine());

            double área = largura * comprimento;

            Console.WriteLine($"A Aréa do terreno é: {área} metros quadrados");
        }
    }
    public class Exercicio06
    {
        public static void Executar()
        {
            Console.WriteLine("Digite a nota do primeiro aluno: ");
            float aluno1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o comprimento do segundo aluno: ");
            float aluno2 = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o comprimento do terceiro aluno: ");
            float aluno3 = float.Parse(Console.ReadLine());

            float media = (aluno1 + aluno2 + aluno3) / 3;

            Console.WriteLine($"A média das notas dos alunos é: {media}");
        }
    }
    public class Exercicio07
    {
        public static void Executar()
        {
            Console.WriteLine("Digite o peso decimal total em toneladas: ");
            decimal pesoContainer = decimal.Parse(Console.ReadLine());

            int conversaoToneladas = (int)pesoContainer;
            Console.WriteLine($"Veículos necessários: {conversaoToneladas} ");
        }
    }
    public class Exercicio08
    {
        public static void Executar()
        {
            Console.WriteLine("Digite o número de vidas do jogador: ");
            int vidas = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o número de vidas perdidas: ");
            int vidasPerdidas = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o número de vidas ganhas: ");
            int vidasGanhadas = int.Parse(Console.ReadLine());

            int vidasRestantes = vidas - vidasPerdidas + vidasGanhadas;
            Console.WriteLine($"Vidas finais: {vidasRestantes}");

            //OpiniãoInstrutor:
            int vidas2 = 5;
            vidas2--;
            vidas2++;
            vidas2++;
            int vidasFinais = vidas2;

            Console.WriteLine("Vidas finais: " + vidasFinais);
        }
    }
    public class Exercicio09
    {
        public static void Executar()
        {
            Console.WriteLine("Digite o salário atual do funcionário: ");
            decimal salarioAtual = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite o percentual de aumento (ex: 10 para 10%): ");
            decimal percentualAumento = decimal.Parse(Console.ReadLine());

            decimal novoSalario = salarioAtual + (salarioAtual * percentualAumento / 100);
            /*Aqui acontece o cálculo principal:

            salarioAtual * percentualAumento → calcula o valor do aumento
            / 100 → transforma o percentual em valor real (ex: 10 vira 0,10)
            + salarioAtual → soma com o salário atual

            👉 Exemplo:

            Salário: 1000
            Aumento: 10%

            Cálculo:

            1000 + (1000 * 10 / 100) = 1000 + 100 = 1100 */

            //Você pode usar o método .ToString("F2") para formatar a saída dos valores no console, por exemplo: novoSalario.ToString("F2")
            Console.WriteLine("O novo salário é de R$" + novoSalario.ToString("F2"));

            /*Mostra o resultado no console.
            "O novo salário é de R$" → texto fixo
            + → concatena (junta texto + valor)
            novoSalario.ToString("F2"):
            converte o número para texto
            "F2" → força 2 casas decimais (ex: 1100.00) */

        }
    }
    public class Exercicio10
    /*Um dos clientes da empresa solicitou um sistema para calcular a área e o perímetro (também conhecido como circunferência) de círculos, informações essenciais para o planejamento de estruturas circulares, como tanques, pisos e jardins.

    Sua missão é criar um programa que, a partir do raio de um círculo, calcule sua área e perímetro utilizando as fórmulas matemáticas adequadas.*/
    {
        public static void Executar()
        {
            double pi = Math.PI;
            //double pi2 = 3.14159;
            Console.WriteLine("Digite o raio do círculo: ");

            double raio = double.Parse(Console.ReadLine());

            double perimetro = 2 * pi * raio;
            double area = pi * Math.Pow(raio, 2);
            //double area2 = pi * raio * raio;

            Console.WriteLine("Raio:"+ raio.ToString("F2"));
            Console.WriteLine("Área: " + area.ToString("F2"));
            Console.WriteLine("Perímetro: " + perimetro.ToString("F2"));

            /*📌 1. Usando constantes e funções da linguagem (Math.PI e Math.Pow)
            double pi = Math.PI;
            double area = pi * Math.Pow(raio, 2);

            ✔️ Vantagens:
            Precisão maior

            Math.PI tem muito mais casas decimais que 3.14159
            → resultado mais exato (principalmente em cálculos grandes)
            Legibilidade (código mais claro)

            Math.Pow(raio, 2) deixa explícito que é "raio ao quadrado"
            Padronização

            Evita erro humano (digitar PI errado, esquecer casas decimais, etc.)
            Manutenção mais fácil
            Outros devs entendem rapidamente o que está sendo feito*/
        }
    }
}

//💻 Código melhorado: EX9:
/*
public class Exercicio09
{
    public static void Executar()
    {
        decimal salarioAtual;
        decimal percentualAumento;

        // Validação do salário
        Console.Write("Digite o salário atual do funcionário: ");
        while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out salarioAtual))
        {
            Console.Write("Valor inválido. Digite novamente o salário: ");
        }

        // Validação do percentual
        Console.Write("Digite o percentual de aumento (ex: 10 para 10%): ");
        while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out percentualAumento))
        {
            Console.Write("Valor inválido. Digite novamente o percentual: ");
        }

        decimal novoSalario = salarioAtual + (salarioAtual * percentualAumento / 100);

        // Formatação em moeda brasileira
        Console.WriteLine("Novo salário: " + novoSalario.ToString("C", new CultureInfo("pt-BR")));
    }
}

1. TryParse no lugar de Parse
decimal.TryParse(...)
Evita erro se o usuário digitar algo inválido
Em vez de quebrar o programa, ele pede novamente

2. while para validação
while (!decimal.TryParse(...))
Fica repetindo até o usuário digitar um valor válido

3. CultureInfo
new CultureInfo("pt-BR")
Define o formato brasileiro:
R$
vírgula para decimal
ponto para milhar

4. Formatação de moeda
novoSalario.ToString("C", new CultureInfo("pt-BR"))
"C" = currency (moeda)

Exemplo de saída:

R$ 1.100,00

Se o usuário digitar:

1000,50 → funciona no Brasil
1000.50 → funciona com InvariantCulture


 */

