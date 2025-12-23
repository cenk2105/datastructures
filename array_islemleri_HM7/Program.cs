using System;

namespace ArrayInsertDeleteExample
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int size = arr.Length;

            Console.WriteLine("Başlangıç Dizisi:");
            PrintArray(arr, size);

            // ---------------- EKLEME ----------------
            Console.WriteLine("\nIndex 2'ye 25 ekleniyor:");
            arr = Insert(arr, ref size, 2, 25);
            PrintArray(arr, size);

            // ---------------- SİLME ----------------
            Console.WriteLine("\nIndex 3'teki eleman siliniyor:");
            arr = Delete(arr, ref size, 3);
            PrintArray(arr, size);

            Console.ReadKey();
        }

        // ---------------- ARRAY EKLEME ----------------
        static int[] Insert(int[] arr, ref int size, int index, int value)
        {
            int[] newArr = new int[size + 1];

            for (int i = 0; i < index; i++)
                newArr[i] = arr[i];

            newArr[index] = value;

            for (int i = index; i < size; i++)
                newArr[i + 1] = arr[i];

            size++;
            return newArr;
        }

        // ---------------- ARRAY SİLME ----------------
        static int[] Delete(int[] arr, ref int size, int index)
        {
            int[] newArr = new int[size - 1];

            for (int i = 0; i < index; i++)
                newArr[i] = arr[i];

            for (int i = index + 1; i < size; i++)
                newArr[i - 1] = arr[i];

            size--;
            return newArr;
        }

        // ---------------- ARRAY YAZDIRMA ----------------
        static void PrintArray(int[] arr, int size)
        {
            for (int i = 0; i < size; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine();
        }
    }
}
