using System;

namespace DoublyLinkedListExample
{
    // ---------------- NODE ----------------
    class Node
    {
        public int Data;
        public Node Prev;
        public Node Next;

        public Node(int data)
        {
            Data = data;
            Prev = null;
            Next = null;
        }
    }

    // ---------------- DOUBLY LINKED LIST ----------------
    class DoublyLinkedList
    {
        private Node head;
        private Node tail;

        // Sona ekleme (başlangıç için)
        public void AddLast(int data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        // ---------------- ARAYA EKLEME ----------------
        // Belirtilen değerden SONRA ekler
        public void InsertAfter(int target, int data)
        {
            Node current = head;

            while (current != null)
            {
                if (current.Data == target)
                {
                    Node newNode = new Node(data);
                    newNode.Next = current.Next;
                    newNode.Prev = current;

                    if (current.Next != null)
                        current.Next.Prev = newNode;
                    else
                        tail = newNode;

                    current.Next = newNode;
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("Aranan eleman bulunamadı.");
        }

        // ---------------- SİLME ----------------
        public void Delete(int data)
        {
            Node current = head;

            while (current != null)
            {
                if (current.Data == data)
                {
                    // Baştan silme
                    if (current == head)
                    {
                        head = current.Next;
                        if (head != null)
                            head.Prev = null;
                    }
                    // Sondan silme
                    else if (current == tail)
                    {
                        tail = current.Prev;
                        tail.Next = null;
                    }
                    // Ortadan silme
                    else
                    {
                        current.Prev.Next = current.Next;
                        current.Next.Prev = current.Prev;
                    }
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("Silinecek eleman bulunamadı.");
        }

        // ---------------- TRAVERSAL (Baştan Sona) ----------------
        public void TraverseForward()
        {
            Node current = head;
            Console.Write("Baştan Sona: ");

            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        // ---------------- TRAVERSAL (Sondan Başa) ----------------
        public void TraverseBackward()
        {
            Node current = tail;
            Console.Write("Sondan Başa: ");

            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Prev;
            }
            Console.WriteLine();
        }
    }

    // ---------------- MAIN ----------------
    class Program
    {
        static void Main(string[] args)
        {
            DoublyLinkedList list = new DoublyLinkedList();

            list.AddLast(10);
            list.AddLast(20);
            list.AddLast(30);

            list.TraverseForward();
            list.TraverseBackward();

            Console.WriteLine("\n20'den sonra 25 ekleniyor:");
            list.InsertAfter(20, 25);
            list.TraverseForward();

            Console.WriteLine("\n30 siliniyor:");
            list.Delete(30);
            list.TraverseForward();

            Console.ReadKey();
        }
    }
}
