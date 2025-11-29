using System;
using System.Net.Sockets;

class Program
{
    static void Main(string[] args)
    {
        TicketBST tree = new TicketBST();

        tree.Insert(100, new Ticket("Juan", "Red", "Media"));
        tree.Insert(55, new Ticket("Ana", "Software", "Alta"));
        tree.Insert(120, new Ticket("Luis", "Hardware", "Baja"));
        tree.Insert(30, new Ticket("Pedro", "Red", "Media"));
        tree.Insert(75, new Ticket("Maria", "Software", "Alta"));
        tree.Insert(110, new Ticket("Carlos", "Red", "Baja"));
        tree.Insert(130, new Ticket("Lucia", "Hardware", "Alta"));
        tree.Insert(75, new Ticket("Maria", "Software", "Urgente")); // actualización
        tree.Insert(60, new Ticket("Mario", "Red", "Media"));

        Console.WriteLine("Preorden:");
        tree.PreOrder();

        Console.WriteLine("\nPostorden:");
        tree.PostOrder();

        tree.UpdateUrgency(75, "Crítica");

        Console.WriteLine("\nÁrbol tras actualizar urgencia del 75:");
        tree.PreOrder();

        tree.Delete(110);

        Console.WriteLine("\nÁrbol tras eliminar ticket 110:");
        tree.PreOrder();
    }
}
