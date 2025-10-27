namespace Sistema;

public class Presupuestos
{
    public int idPresupuesto { get; set; }
    public string? nombreDestinatario { get; set; }
    public DateOnly fechaCreacion { get; set; }
    public List<PresupuestosDetalle> detalle { get; set; }

    // Contructores
    public Presupuestos(int idPresupuesto, string? nombreDestinatario, DateOnly fechaCreacion, List<PresupuestosDetalle> detalle)
    {
        this.idPresupuesto = idPresupuesto;
        this.nombreDestinatario = nombreDestinatario;
        this.fechaCreacion = fechaCreacion;
        this.detalle = detalle;
    }

    public Presupuestos() { }

    // Metodos
    
    /* MontoPresupuestos
       MontoPresupuestos con Iva =  21
       CantidadProductos contar total */
}