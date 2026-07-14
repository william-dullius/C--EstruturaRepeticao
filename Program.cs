/*
Exercício 1: Faça um programa que exiba a tabuada do 2 (do 0 ao 20) utilizando o laço while.

int numero = 0;

while (numero <= 20)
{
    Console.WriteLine($"2 x {numero} = {2 * numero}");
    numero++;
}
*/

/*
Exercicio 2: Faça um programa que solicite ao usuário que digite um número entre 1 e 10. Caso o usuário digite um número fora desse intervalo, 
o programa deve continuar solicitando até que seja digitado um número válido.

int entrada = 0;

Console.Write("Digite um número entre 1 e 10: ");
entrada = int.Parse(Console.ReadLine());

while (entrada < 1 || entrada > 10)
{
    Console.Write("Número inválido! Digite um número entre 1 e 10: ");
    entrada = int.Parse(Console.ReadLine());
}

Console.WriteLine($"Correto! Você digitou o número {entrada}.");
*/