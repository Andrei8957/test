// See https://aka.ms/new-console-template for more information
int n = 2;
Console.WriteLine("wywedi 2 celi chisla");
int[] num=new int[n];
int sum = 0;
for (int i = 0; i < n; i++)
{
    num[i]=int.Parse(Console.ReadLine());
    sum += num[i];
}
Console.WriteLine(sum);
