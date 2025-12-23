using System;

namespace ArrayTreeExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------------- TREE (Array Representation) ----------------
            // Index:   0   1   2   3   4   5   6
            // Tree:    A   B   C   D   E   F   G
            char[] tree = { 'A', 'B', 'C', 'D', 'E', 'F', 'G' };

            Console.WriteLine("Preorder Traversal:");
            PreOrder(tree, 0);

            Console.WriteLine("\n\nInorder Traversal:");
            InOrder(tree, 0);

            Console.WriteLine("\n\nPostorder Traversal:");
            PostOrder(tree, 0);

            Console.ReadKey();
        }

        // ---------------- PREORDER ----------------
        static void PreOrder(char[] tree, int index)
        {
            if (index >= tree.Length)
                return;

            Console.Write(tree[index] + " ");
            PreOrder(tree, 2 * index + 1);
            PreOrder(tree, 2 * index + 2);
        }

        // ---------------- INORDER ----------------
        static void InOrder(char[] tree, int index)
        {
            if (index >= tree.Length)
                return;

            InOrder(tree, 2 * index + 1);
            Console.Write(tree[index] + " ");
            InOrder(tree, 2 * index + 2);
        }

        // ---------------- POSTORDER ----------------
        static void PostOrder(char[] tree, int index)
        {
            if (index >= tree.Length)
                return;

            PostOrder(tree, 2 * index + 1);
            PostOrder(tree, 2 * index + 2);
            Console.Write(tree[index] + " ");
        }
    }
}
