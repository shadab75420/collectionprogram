using System;
using System.Collections.Generic;
internal class Program
{
    private static void Main(string[] args)
    {
        List<string> orders = new List<string>();
        Dictionary<int, string> customers = new Dictionary<int, string>();
        HashSet<string> categories = new HashSet<string>();
        Queue<string> orderQueue = new Queue<string>();
        Stack<string> statusStack = new Stack<string>();


        //adding customers 
        customers.Add(1, "Aman");
        customers.Add(2, "parth");
        customers.Add(3, "Aditya");

        //adding orders
        orders.Add("order1");
        orders.Add("order2");

        //Add Categories

        categories.Add("fruits");
        categories.Add("groceries");
        categories.Add("Electronics");

        //Add to queue

        orderQueue.Enqueue("oreder1");
        orderQueue.Enqueue("oreder2");

        //status Tracking

        statusStack.Push("Placed");
        statusStack.Push("Shipped");
        statusStack.Push("Delivered");


        //Display Order 

        Console.WriteLine("Orders");
        foreach (var o in orders)
            Console.WriteLine(o);

        Console.WriteLine("\nCustomers:");
        foreach (var c in customers)
            Console.WriteLine(c.Key + " - " + c.Value);

        // Process Orders

        Console.WriteLine("\nProcessing Orders:");
        while (orderQueue.Count > 0)
            Console.WriteLine(orderQueue.Dequeue());

        // Display Status History

        Console.WriteLine("\nOrder Status (Latest First):");
        foreach (var s in statusStack)
            Console.WriteLine(s);

        // Display Categories

        Console.WriteLine("\nCategories:");
        foreach (var cat in categories)
            Console.WriteLine(cat);

        //RemoveOrder

        orders.Remove("order1");

    }
}