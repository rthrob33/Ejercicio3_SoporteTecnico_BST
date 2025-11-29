public class Ticket
{
    public string Usuario { get; set; }
    public string Categoria { get; set; }
    public string Urgencia { get; set; }

    public Ticket(string usuario, string categoria, string urgencia)
    {
        Usuario = usuario;
        Categoria = categoria;
        Urgencia = urgencia;
    }

    public override string ToString()
    {
        return $"{Usuario} - {Categoria} - {Urgencia}";
    }
}
