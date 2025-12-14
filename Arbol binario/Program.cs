using Arbol_binario;
using System;

namespace BinaryTreeDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Binary_Tree bst = new Binary_Tree();

            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(60);
            bst.Insert(80);

            Console.WriteLine("Tree elements (InOrder):");
            bst.InOrder();

            Console.WriteLine("Search 40: " + bst.Search(40));
            Console.WriteLine("Search 90: " + bst.Search(90));

            Console.WriteLine("\nDeleting 30...");
            bst.Delete(30);

            Console.WriteLine("Tree after deletion (InOrder):");
            bst.InOrder();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
