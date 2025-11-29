using System;

public class TicketBST
{
    public TicketNode Root;

    public void Insert(int key, Ticket value)
    {
        Root = InsertRec(Root, key, value);
    }

    private TicketNode InsertRec(TicketNode node, int key, Ticket value)
    {
        if (node == null)
            return new TicketNode(key, value);

        if (key < node.Key)
            node.Left = InsertRec(node.Left, key, value);
        else if (key > node.Key)
            node.Right = InsertRec(node.Right, key, value);
        else
            node.Value = value; // actualización

        return node;
    }

    public void PreOrder() => PreOrderRec(Root);
    private void PreOrderRec(TicketNode n)
    {
        if (n == null) return;
        Console.Write($"[{n.Key}] ");
        PreOrderRec(n.Left);
        PreOrderRec(n.Right);
    }

    public void PostOrder() => PostOrderRec(Root);
    private void PostOrderRec(TicketNode n)
    {
        if (n == null) return;
        PostOrderRec(n.Left);
        PostOrderRec(n.Right);
        Console.Write($"[{n.Key}] ");
    }

    public void UpdateUrgency(int key, string nueva)
    {
        TicketNode n = Find(Root, key);
        if (n != null)
            n.Value.Urgencia = nueva;
    }

    private TicketNode Find(TicketNode node, int key)
    {
        if (node == null) return null;
        if (key == node.Key) return node;
        if (key < node.Key) return Find(node.Left, key);
        return Find(node.Right, key);
    }

    public void Delete(int key)
    {
        Root = DeleteRec(Root, key);
    }

    private TicketNode DeleteRec(TicketNode node, int key)
    {
        if (node == null) return null;

        if (key < node.Key)
            node.Left = DeleteRec(node.Left, key);
        else if (key > node.Key)
            node.Right = DeleteRec(node.Right, key);
        else
        {
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;

            TicketNode succ = Min(node.Right);
            node.Key = succ.Key;
            node.Value = succ.Value;
            node.Right = DeleteRec(node.Right, succ.Key);
        }

        return node;
    }

    private TicketNode Min(TicketNode node)
    {
        while (node.Left != null)
            node = node.Left;
        return node;
    }
}
