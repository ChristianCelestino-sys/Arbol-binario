using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Arbol_binario
{
    internal class Binary_Tree
    {
        private Node root;

        public Binary_Tree()
        {
            root = null;
        }

        public void Insert(int value)
        {
            root = InsertRecursive(root, value);
        }

        private Node InsertRecursive(Node current, int value)
        {
            if (current == null)
                return new Node(value);

            if (value < current.Value)
                current.Left = InsertRecursive(current.Left, value);
            else if (value > current.Value)
                current.Right = InsertRecursive(current.Right, value);

            return current;
        }

        public bool Search(int value)
        {
            return SearchRecursive(root, value);
        }

        private bool SearchRecursive(Node current, int value)
        {
            if (current == null)
                return false;

            if (value == current.Value)
                return true;

            if (value < current.Value)
                return SearchRecursive(current.Left, value);
            else
                return SearchRecursive(current.Right, value);
        }

        public void Delete(int value)
        {
            root = DeleteRecursive(root, value);
        }

        private Node DeleteRecursive(Node current, int value)
        {
            if (current == null)
                return null;

            if (value < current.Value)
            {
                current.Left = DeleteRecursive(current.Left, value);
            }
            else if (value > current.Value)
            {
                current.Right = DeleteRecursive(current.Right, value);
            }
            else
            {
                if (current.Left == null && current.Right == null)
                    return null;

                if (current.Left == null)
                    return current.Right;

                if (current.Right == null)
                    return current.Left;

                int minValue = FindMin(current.Right);
                current.Value = minValue;
                current.Right = DeleteRecursive(current.Right, minValue);
            }

            return current;
        }

        private int FindMin(Node node)
        {
            while (node.Left != null)
                node = node.Left;

            return node.Value;
        }

        public void InOrder()
        {
            InOrderRecursive(root);
            Console.WriteLine();
        }

        private void InOrderRecursive(Node current)
        {
            if (current != null)
            {
                InOrderRecursive(current.Left);
                Console.Write(current.Value + " ");
                InOrderRecursive(current.Right);
            }
        }
    }
}
