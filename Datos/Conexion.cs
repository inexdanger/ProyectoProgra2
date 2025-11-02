using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class Conexion
    {
         private SqlConnection db_conexion = new SqlConnection("Server=localhost;Database=Ferreteria502;Uid=admin;Pwd=root;");
 
        public SqlConnection MtdAbrirConexion()
        {
            if (db_conexion.State == System.Data.ConnectionState.Closed)
            {
                db_conexion.Open();
            }

            return db_conexion;
        }

         public SqlConnection MtdCerrarConexion()
        {
            if (db_conexion.State == System.Data.ConnectionState.Open)
            {
                db_conexion.Close();
            }

            return db_conexion;
        }
    }
}
