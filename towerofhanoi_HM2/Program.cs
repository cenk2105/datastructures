internal class Program
{
    private static void Main(string[] args)
    {
        int n = 3; // Disk sayısı
        Console.WriteLine("Towers of Hanoi çözümü:");
        SolveHanoi(n, 'A', 'C', 'B');


        static void SolveHanoi(int n, char from, char to, char aux)
        {
            if (n == 1)
            {
                Console.WriteLine($"Disk 1: {from} -> {to}");
                return;
            }

            SolveHanoi(n - 1, from, aux, to);
            Console.WriteLine($"Disk {n}: {from} -> {to}");
            SolveHanoi(n - 1, aux, to, from);
        }
    }
}
/*   Big O analizi = T(n) = 2*T(n-1) + 1 = T(n) = 2^n - 1
    
     CALL TREE (n=3 için) 
        SolveHanoi(3, A, C, B)
        ├─ SolveHanoi(2, A, B, C)
        │  ├─ SolveHanoi(1, A, C, B)->Move Disk 1: A->C
        │  └─ Move Disk 2: A->B
        │  └─ SolveHanoi(1, C, B, A)->Move Disk 1: C->B
        ├─ Move Disk 3: A->C
        └─ SolveHanoi(2, B, C, A)
           ├─ SolveHanoi(1, B, A, C)->Move Disk 1: B->A
           └─ Move Disk 2: B->C
           └─ SolveHanoi(1, A, C, B)->Move Disk 1: A->C
*/