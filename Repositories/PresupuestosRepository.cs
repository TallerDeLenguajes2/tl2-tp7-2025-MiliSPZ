using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
namespace Sistema;

public class PresupuestosRepository
{
    string connectionString = "Data Source=Tienda.db";

    public bool createPresupuesto(Presupuestos presupuesto)
    {
        try
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) Values (@nombreDest, @fechaC)";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@nombreDest", presupuesto.nombreDestinatario);
                    command.Parameters.AddWithValue("@fechaC", presupuesto.fechaCreacion.ToString("yyyy-MM-dd"));

                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
        catch
        {
            return false;
        }
    }

    public List<Presupuestos> getPresupuestos()
    {
        var ListaPresupuestos = new List<Presupuestos>();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT * FROM Presupuestos";

            using (var command = new SqliteCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var presupuesto = new Presupuestos();
                        presupuesto.idPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                        presupuesto.nombreDestinatario = reader["NombreDestinatario"].ToString();

                        var iFecha = reader.GetOrdinal("FechaCreacion");
                        presupuesto.fechaCreacion = DateOnly.FromDateTime(reader.GetDateTime(iFecha));

                        ListaPresupuestos.Add(presupuesto);
                    }
                }
            }
        }

        return ListaPresupuestos;
    }

    // Obtener detalles de un Presupuesto por su ID. (recibe un Id y devuelve u Presupuesto con sus productos y cantidades)

    public Presupuestos getDetallesPresupuesto(int id)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT p.idPresupuesto, p.NombreDestinatario, p.FechaCreacion, pr.idProducto, pr.Descripcion, pr.Precio, pd.Cantidad FROM Presupuestos AS p INNER JOIN PresupuestosDetalle AS pd ON pd.idPresupuesto = p.idPresupuesto INNER JOIN Productos AS pr ON pr.idProducto = pd.idProducto WHERE p.idPresupuesto = @id;";
            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    var presupuestoEncontrado = new Presupuestos();
                    while (reader.Read())
                    {
                        presupuestoEncontrado.idPresupuesto = Convert.ToInt32(reader["idProducto"]);
                        presupuestoEncontrado.nombreDestinatario = reader["NombreDestinatario"].ToString();

                        var iFecha = reader.GetOrdinal("FechaCreacion");
                        presupuestoEncontrado.fechaCreacion = DateOnly.FromDateTime(reader.GetDateTime(iFecha));

                        presupuestoEncontrado.detalle = new List<PresupuestosDetalle>();

                        var prod = new Productos
                        {
                            idProducto = reader.GetInt32(reader.GetOrdinal("idProducto")),
                            descripcion = reader["ProductoDescripcion"]?.ToString(),
                            precio = Convert.ToInt32(reader["ProductoPrecio"])
                        };

                        presupuestoEncontrado.detalle.Add(new PresupuestosDetalle
                        {
                            producto = prod,
                            cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad"))
                        });
                    }

                    return presupuestoEncontrado;
                }

            }

        }
    }

    // ---- súper simple: guardo el detalle a agregar ----
    private int _prodId = 0;
    private int _cant   = 0;
    private bool _ready = false;

    // Seteás el producto y la cantidad a agregar
    public void SetDetalle(int productId, int cantidad)
    {
        _prodId = productId;
        _cant   = cantidad;
        _ready  = true;
    }

    // Cumple la consigna: recibe SOLO el Id del presupuesto
    public bool AgregarProducto(int idPresupuesto)
    {
        if (!_ready) return false; // nada seteado

        using var cn = new SqliteConnection(connectionString);
        cn.Open();

        // Si ya existe la línea, suma cantidad; si no, inserta
        const string sql = @"
            INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad)
            VALUES (@idp, @prod, @cant)
            ON CONFLICT(idPresupuesto, idProducto) DO UPDATE SET
              Cantidad = Cantidad + excluded.Cantidad;";

        using var cmd = new SqliteCommand(sql, cn);
        cmd.Parameters.AddWithValue("@idp", idPresupuesto);
        cmd.Parameters.AddWithValue("@prod", _prodId);
        cmd.Parameters.AddWithValue("@cant", _cant);

        var ok = cmd.ExecuteNonQuery() > 0;

        // limpio el “pendiente”
        _ready = false;
        _prodId = 0;
        _cant = 0;

        return ok;
    }

    public bool deleteProducto(int id)
    {
        try
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM Presupuestos WHERE isPresupuesto = @id";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
        catch
        {

            return false;
        }
    }
}