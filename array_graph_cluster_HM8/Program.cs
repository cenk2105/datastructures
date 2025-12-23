using System;

namespace GraphClusterExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------------- GRAPH (Adjacency Matrix) ----------------
            // 0 - bağlantı yok, 1 - bağlantı var
            int[,] graph =
            {
                {0, 1, 0, 0, 0},
                {1, 0, 0, 0, 0},
                {0, 0, 0, 1, 1},
                {0, 0, 1, 0, 1},
                {0, 0, 1, 1, 0}
            };

            int n = graph.GetLength(0);
            bool[] visited = new bool[n];

            Console.WriteLine("Graph Clusters (Connected Components):");

            int clusterNo = 1;
            for (int i = 0; i < n; i++)
            {
                if (!visited[i])
                {
                    Console.Write("Cluster " + clusterNo + ": ");
                    DFS(graph, visited, i, n);
                    Console.WriteLine();
                    clusterNo++;
                }
            }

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
    }
}
