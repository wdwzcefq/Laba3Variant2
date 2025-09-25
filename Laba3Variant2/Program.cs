/*2 Дано действительное число х. Вычислить: S = 1+2+3+4+5+...+х */
using System.Numerics;

int S = 0;
Console.Write("Введите x: ");
int x = Convert.ToInt32(Console.ReadLine());
for(int i = 1; i <= x; i++)
{
    S += i;
}

Console.WriteLine($"Сумма чисел от 1 до {x} = {S}.");