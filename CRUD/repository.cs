using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace CRUD;

/// <summary>
/// Repositorio base: centraliza la creación de comandos y la ejecución
/// de procedimientos almacenados para evitar duplicar conexiones.
/// </summary>
public abstract class repository
{
    private readonly string cadenaConexion;

    protected repository(IConfiguration configuration)
    {
        cadenaConexion = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'ConexionPAEC'.");
    }

    private SqlCommand CrearComando(
        SqlConnection conexion,
        string procedimiento,
        SqlParameter[] parametros)
    {
        var comando = new SqlCommand(procedimiento, conexion)
        {
            CommandType = CommandType.StoredProcedure
        };

        if (parametros.Length > 0)
            comando.Parameters.AddRange(parametros);

        return comando;
    }

    protected void EjecutarConsulta(string procedimiento, params SqlParameter[] parametros)
    {
        using var conexion = new SqlConnection(cadenaConexion);
        using var comando = CrearComando(conexion, procedimiento, parametros);
        conexion.Open();
        comando.ExecuteNonQuery();
    }

    protected DataTable ObtenerRegistros(string procedimiento, params SqlParameter[] parametros)
    {
        using var conexion = new SqlConnection(cadenaConexion);
        using var comando = CrearComando(conexion, procedimiento, parametros);
        using var adaptador = new SqlDataAdapter(comando);
        var tabla = new DataTable();
        adaptador.Fill(tabla);
        return tabla;
    }
}
