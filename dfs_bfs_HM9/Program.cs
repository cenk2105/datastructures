using System;
using System.Collections.Generic;

namespace DFS_BFS_Example
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------------- GRAPH (Adjacency Matrix) ----------------
            // 0 = bağlantı yok, 1 = bağlantı var
            int[,] graph =
            {
                {0, 1, 1, 0, 0},
                {1, 0, 0, 1, 0},
                {1, 0, 0, 1, 1},
                {0, 1, 1, 0, 0},
                {0, 0, 1, 0, 0}
            };

            int n = graph.GetLength(0);

            Console.WriteLine("DFS Traversal (Start: 0):");
            bool[] visitedDFS = new bool[n];
            DFS(graph, visitedDFS, 0, n);

            Console.WriteLine("\n\nBFS Traversal (Start: 0):");
            BFS(graph, 0, n);

            Console.ReadKey();
        }

        // ---------------- DFS ----------------
        static void DFS(int[,] graph, bool[] visited, int node, int n)
        {
            visited[node] = true;
            Console.Write(node + " ");

            for (int i = 0; i < n; i++)
            {
                if (graph[node, i] == 1 && !visited[i])
                {
                    DFS(graph, visited, i, n);
                }
            }
        }

        // ---------------- BFS ----------------
        static void BFS(int[,] graph, int start, int n)
        {
            bool[] visited = new bool[n];
            Queue<int> queue = new Queue<int>();

            visited[start] = true;
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                Console.Write(node + " ");

                for (int i = 0; i < n; i++)
                {
                    if (graph[node, i] == 1 && !visited[i])
                    {
                        visited[i] = true;
                        queue.Enqueue(i);
                    }
                }
            }
        }
    }
}
