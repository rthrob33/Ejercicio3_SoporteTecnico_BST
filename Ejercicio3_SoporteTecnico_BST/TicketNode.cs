public class TicketNode
{
    public int Key;
    public Ticket Value;
    public TicketNode Left;
    public TicketNode Right;

    public TicketNode(int key, Ticket value)
    {
        Key = key;
        Value = value;
    }
}
