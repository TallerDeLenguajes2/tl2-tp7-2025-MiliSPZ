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
    
    
}