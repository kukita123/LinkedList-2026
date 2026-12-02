namespace LinkedList_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1vaGrupa
            //MyLinkedList list = new MyLinkedList();
            //list.AddFirst(10);
            //list.AddFirst(20);
            //list.AddFirst(30); //30  20  10
            //list.Print();

            //list.AddLast(40);//30  20  10  40
            //list.AddLast(50);// 30  20  10  40  50
            //list.Print();
            //Console.WriteLine("Index of 20: " + list.IndexOf(20));
            //Console.WriteLine("Index of 40: " + list.IndexOf(40));
            //Console.WriteLine("Index of 60: " + list.IndexOf(60));

            //list.RemoveFirst(); //20  10  40  50

            //int[] array = list.ToArray();
            //Console.WriteLine("Array from the list: " + string.Join(" ", array));

            //list.RemoveLast();
            //list.Print();

            //Console.ReadKey();
            #endregion

            #region 2ra grupa
            MyLinkedList list = new MyLinkedList();

            list.AddFirst(10);
            list.AddFirst(20);
            list.AddFirst(30);  //30  20  10
            list.Print();
            Console.WriteLine("Index of: {0} -> {1}", 20,list.IndexOf(20));

            list.AddLast(40); //30  20  10  40
            list.AddLast(50); //30  20  10  40  50
            list.Print();

            Console.WriteLine("List size: " + list.Size);
            list.RemoveFirst(); //20  10  40  50
            Console.WriteLine("List after removing first element:"  );
            list.Print();
            list.RemoveLast();
            Console.WriteLine("List after removing last element:");
            list.Print();

            Console.WriteLine("Index of: {0} -> {1}", 40, list.IndexOf(40));
            Console.WriteLine("Index of: {0} -> {1}", 400, list.IndexOf(400));
            Console.WriteLine("The list using ToArray method:");
            Console.WriteLine(string.Join(" ", list.ToArray()));
            
            Console.ReadKey();
            #endregion
        }
    }
}
