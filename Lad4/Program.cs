
Console.Write("Введите число D (> 0): ");
double D = double.Parse(Console.ReadLine());
double aPrev2 = 1;  
double aPrev1 = 2;  
int N = 2;        
while (Math.Abs(aPrev1 - aPrev2) >= D)
{
    N++; 
    double aCurrent = (aPrev2 + aPrev1) / 2;
    aPrev2 = aPrev1;
    aPrev1 = aCurrent;
}
Console.WriteLine($"K = {N}");
Console.WriteLine($"A(K-1) = {aPrev2}");
Console.WriteLine($"A(K) = {aPrev1}");

         
        