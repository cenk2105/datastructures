using System;

namespace CircularLinkedListExample
{
    // ---------------- NODE ----------------
    class Node
    {
        public int Data;
        public Node Next;

        public Node(int data)
        {
            Data = data;
            Next = null;
        }
    }

    // ---------------- CIRCULAR LINKED LIST ----------------
    class CircularLinkedList
    {
        private Node head;

        // Sona ekleme (başlangıç için)
        public void AddLast(int data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
                newNode.Next = head;
            }
            else
            {
                Node temp = head;
                while (temp.Next != head)
                    temp = temp.Next;

                temp.Next = newNode;
                newNode.Next = head;
            }
        }

        // ---------------- ARAYA EKLEME ----------------
        // Belirtilen değerden SONRA ekler
        public void InsertAfter(int target, int data)
        {
            if (head == null)
                return;

            Node current = head;

            do
            {
                if (current.Data == target)
                {
                    Node newNode = new Node(data);
                    newNode.Next = current.Next;
                    current.Next = newNode;
                    return;
                }
                current = current.Next;
            } while (current != head);

            Console.WriteLine("Aranan eleman bulunamadı.");
        }

        // ---------------- SİLME ----------------
        public void Delete(int data)
        {
            if (head == null)
                return;

            Node current = head;
            Node prev = null;

            // Tek eleman varsa
            if (head.Data == data && head.Next == head)
            {
                head = null;
                return;
            }

            do
            {
                if (current.Data == data)
                {
                    // Baştan silme
                    if (current == head)
                    {
                        Node last = head;
                        while (last.Next != head)
                            last = last.Next;

                        head = head.Next;
                        last.Next = head;
                    }
                    // Ortadan veya sondan silme
                    else
                    {
                        prev.Next = current.Next;
                    }
                    return;
                }

                prev = current;
                current = current.Next;

            } while (current != head);

            Console.WriteLine("Silinecek eleman bulunamadı.");
        }

        // ---------------- TRAVERSAL ----------------
        public void Traverse()
        {
            if (head == null)
            {
                Console.WriteLine("Liste boş");
                return;
            }

            Node current = head;
            Console.Write("Liste: ");

            do
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            } while (current != head);

            Console.WriteLine();
        }
    }

    // ---------------- MAIN ----------------
    class Program
    {
        static void Main(string[] args)
        {
            CircularLinkedList list = new CircularLinkedList();

            list.AddLast(10);
            list.AddLast(20);
            list.AddLast(30);

            list.Traverse();

            Console.WriteLine("\n20'den sonra 25 ekleniyor:");
            list.InsertAfter(20, 25);
            list.Traverse();

            Console.WriteLine("\n10 siliniyor:");
            list.Delete(10);
            list.Traverse();

            Console.ReadKey();
        }
    }
}
