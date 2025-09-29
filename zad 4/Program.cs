// See https://aka.ms/new-console-template for more information
Console.WriteLine("pyrwo chislo");
int a = int.Parse(Console.ReadLine());
Console.WriteLine("wtoro chislo");
int b = int.Parse(Console.ReadLine());
int result = 1;
for (int i = 0; i < b; i++)
{
    result *= a;
}
Console.WriteLine(result);