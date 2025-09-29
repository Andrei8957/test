// See https://aka.ms/new-console-template for more information
int n = 3;
Console.WriteLine("wywedi cjislata ot masiva");
int[] num = new int[n];
int max = int.MinValue;
int min=int.MaxValue;
for (int i = 0; i < n; i++)
{
    Console.Write($"chislo {i} = ");
    num[i] = int.Parse(Console.ReadLine());
    if (num[i] > max)
    {
        max = num[i];
    }
    if (num[i] < min) 
    { 
        min = num[i]; 
    }
}
Console.WriteLine($"maksimalnoto chislo e {max}");
Console.WriteLine($"minimalnoto chislo e {min}");

