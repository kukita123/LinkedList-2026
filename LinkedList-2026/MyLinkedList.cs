using System;
using System.Collections.Generic;
using System.Text;

namespace LinkedList_2026
{
    #region 1va grupa
    //internal class MyLinkedList
    //{
    //    private class Node
    //    {
    //        //data for the node:
    //        public int value;
    //        //pointer to the next node:
    //        public Node next;

    //        //constructor for the node:
    //        public Node(int value)
    //        {
    //            this.value = value;
    //            this.next = null;
    //        }
    //    }

    //    //data members for the linked list:
    //    private Node first;
    //    private Node last;
    //    private int size;
    //    public int Size
    //    {
    //        get { return size; }
    //    }
    //    private bool isEmpty()
    //    {
    //        return first == null;
    //    }
    //    //Add a new node at the beginning of the list:
    //    public void AddFirst(int value)
    //    {
    //        Node newNode = new Node(value);

    //        if (isEmpty())  //empty list 
    //        {
    //            //linked list with one element
    //            first = newNode;
    //            last = newNode;
    //            //first = last = newNode;
    //        }
    //        else
    //        {
    //            newNode.next = first;
    //            first = newNode;
    //        }
    //        size++;
    //    }
    //    public void AddLast(int value)
    //    {
    //        Node newNode = new Node(value);
    //        if (isEmpty())  //empty list 
    //        {
    //            //linked list with one element
    //            first = newNode;
    //            last = newNode;
    //            //first = last = newNode;
    //        }
    //        else
    //        {
    //            last.next = newNode;
    //            last = newNode;
    //        }
    //        size++;
    //    }
    //    public int IndexOf(int item)
    //    {
    //        Node current = first;
    //        int index = 0;
    //        while (current != null)
    //        {
    //            if (current.value == item)
    //            {
    //                return index;
    //            }
    //            current = current.next;
    //            index++;
    //        }
    //        return -1; // Item not found
    //    }
    //    public void Print()
    //    {
    //        var current = first;
    //        while (current != null)
    //        {
    //            Console.Write(current.value + " ");
    //            current = current.next;
    //        }
    //        Console.WriteLine();
    //    }
    //    public int[] ToArray()
    //    {
    //        int[] array = new int[size];
    //        var current = first;
    //        int index = 0;
    //        while(current != null)
    //        {
    //            array[index] = current.value;
    //            index++;
    //            current = current.next;
    //        }
    //        return array;
    //    }
    //    public void RemoveFirst()
    //    {
    //        if (isEmpty())
    //            throw new InvalidOperationException("List is empty.");
    //        if(first == last) // Only one element
    //        {
    //            first = last = null;
    //        }
    //        else
    //        {
    //            var second = first.next;
    //            first.next = null;
    //            first = second;
    //        }
    //        size--;
    //    }
    //    private Node GetPrevious(Node node)
    //    {
    //        var current = first;
    //        while(current != null)
    //        {
    //            if (current.next == node)
    //                return current;
    //            current = current.next;
    //        }
    //        return null;
    //    }
    //    public void RemoveLast()
    //    {
    //        if (isEmpty())
    //            throw new InvalidOperationException("List is empty.");
    //        if (first == last) // Only one element
    //        {
    //            first = last = null;
    //        }
    //        else
    //        {
    //            var previous = GetPrevious(last);
    //            last = previous;
    //            previous.next = null;
    //        }
    //        size--;
    //    }
    //    public void InsertAfter(int after, int value)
    //    {
    //        if(isEmpty())
    //            throw new InvalidOperationException("List is empty.");  
    //        if(first.value == after)
    //        {
    //            AddFirst(value);
    //            return;
    //        }
    //        var current = first;
    //        while(current != null)
    //        {
    //            if (current.value == after)
    //            {
    //                var newNode = new Node(value);
    //                newNode.next = current.next;
    //                current.next = newNode;
    //                if (current == last) // Update last if we inserted at the end
    //                    last = newNode;
    //                size++;
    //                return;
    //            }
    //            current = current.next;
    //        }
    //        throw new InvalidOperationException("The specified value to insert after was not found.");
    //    }
    //}
    #endregion

    #region 2ra grupa
    internal class MyLinkedList
    {
        private class Node
        {
            public int value;
            public Node next;

            //Node constructor:
            public Node(int value)
            {
                this.value = value;
                this.next = null;
            }
        }

        private Node first; //object - node
        private Node last;  //object - node
        private int size;

        public int Size
        {
            get { return size; }
        }

        private bool IsEmpty()
        {
            return first == null;
        }
        public void AddFirst(int value)
        {
            Node newNode = new Node(value); //new object - node to add to the begining of the list

            if (IsEmpty())       //empty list
            {
                first = newNode;
                last = newNode;
            }
            else
            {
                newNode.next = first;  //new node points to the previous first node
                first = newNode;  //first points to the new node
            }
            size++;
        }
        public void AddLast(int value)
        {
            Node newNode = new Node(value); //new object - node to add to the end of the list

            if (IsEmpty())       //empty list
            {
                first = last = newNode;
            }
            else
            {
                last.next = newNode;  //previous last node points to the new node
                last = newNode;  //last points to the new node
            }
            size++;
        }
        public void Print()
        {
            var current = first;
            while (current != null)
            {
                Console.Write(current.value + " ");
                current = current.next;
            }
            Console.WriteLine();
        }
        public int IndexOf(int item)
        {
            int index = 0;
            var current = first;
            while(current != null)
            {
                if (current.value == item)
                    return index;

                current = current.next;
                index++;
            }
            return -1;
        }
        public bool Contains(int item)
        {
            return IndexOf(item )!= -1;
        }
        public void RemoveFirst()
        {
            if (IsEmpty())
                throw new InvalidOperationException("List is empty.");
            if (first == last) // Only one element
            {
                first = last = null;
            }
            else
            {
                var second = first.next;
                first.next = null;
                first = second;
            }
            size--;
        }
        private Node GetPrevious(Node node)
        {
            var current = first;
            while(current != null)
            {
                if (current.next == node)
                    return current;
                current = current.next;
            }
            return null;
        }
        public void RemoveLast()
        {
            if (IsEmpty())
                throw new InvalidOperationException("List is empty.");
            if (first == last) // Only one element
            {
                first = last = null;
            }
            else
            { 
                var previous = GetPrevious(last);
                last = previous;
                last.next = null;
            }
            size--;
        }
        public int[] ToArray()
        {
            int[] array = new int[Size];
            int index = 0;
            var current = first;
            while(current != null)
            {
                array[index] = current.value;
                current = current.next;
                index++;
            }
            return array;
        }

    }
    #endregion

}
