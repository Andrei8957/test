// See https://aka.ms/new-console-template for more information
int n = 3;
Console.WriteLine("wywedi 2 celi chisla");
double[] num = new double[n];
double sum = 0;
for (int i = 0; i < n; i++)
{
    num[i] = double.Parse(Console.ReadLine());
    sum += num[i];
}
Console.WriteLine($" sredno aretmetichnoto e {sum/3:F2}");
