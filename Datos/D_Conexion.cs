
using System;
using MySql.Data.MySqlClient;

namespace Datos
{
    public class D_Conexion
    {
        private static readonly string CadenaConexion =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=db_Rastro;" +
            "Uid=app_rastro;" +
            "Pwd=APP_r@stro;";

        public static MySqlConnection CrearConexion()
        {
            return new MySqlConnection(CadenaConexion);
        }
    }
}
