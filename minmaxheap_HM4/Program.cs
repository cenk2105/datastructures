using System;
using System.Collections.Generic;

namespace HeapExample
{
    // ---------------- MIN HEAP ----------------
    class MinHeap
    {
        private List<int> heap = new List<int>();

        public void Insert(int value)
        {
            heap.Add(value);
            int i = heap.Count - 1;

            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (heap[parent] <= heap[i])
                    break;

                Swap(parent, i);
                i = parent;
            }
        }

        public int ExtractMin()
        {
            if (heap.Count == 0)
                throw new InvalidOperationException("Min Heap boş");

            int min = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            Heapify(0);
            return min;
        }

        private void Heapify(int i)
        {
            int smallest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < heap.Count && heap[left] < heap[smallest])
                smallest = left;

            if (right < heap.Count && heap[right] < heap[smallest])
                smallest = right;

            if (smallest != i)
            {
                Swap(i, smallest);
                Heapify(smallest);
            }
        }

        private void Swap(int i, int j)
        {
            int temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }
    }

    // ---------------- MAX HEAP ----------------
    class MaxHeap
    {
        private List<int> heap = new List<int>();

        public void Insert(int value)
        {
            heap.Add(value);
            int i = heap.Count - 1;

            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (heap[parent] >= heap[i])
                    break;

                Swap(parent, i);
                i = parent;
            }
        }

        public int ExtractMax()
        {
            if (heap.Count == 0)
                throw new InvalidOperationException("Max Heap boş");

            int max = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            Heapify(0);
            return max;
        }

        private void Heapify(int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < heap.Count && heap[left] > heap[largest])
                largest = left;

            if (right < heap.Count && heap[right] > heap[largest])
                largest = right;

            if (largest != i)
            {
                Swap(i, largest);
                Heapify(largest);
            }
        }

        private void Swap(int i, int j)
        {
            int temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }
    }

    // ---------------- MAIN ----------------
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MIN HEAP");
            MinHeap minHeap = new MinHeap();
            minHeap.Insert(10);
            minHeap.Insert(4);
            minHeap.Insert(15);
            minHeap.Insert(1);

            Console.WriteLine("Extract Min: " + minHeap.ExtractMin());

            Console.WriteLine("\nMAX HEAP");
            MaxHeap maxHeap = new MaxHeap();
            maxHeap.Insert(10);
            maxHeap.Insert(4);
            maxHeap.Insert(15);
            maxHeap.Insert(1);

            Console.WriteLine("Extract Max: " + maxHeap.ExtractMax());

            Console.ReadKey();
        }
    }
}
