using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DAL
{
    public class Usuario_Mapper
    {
        Acceso acceso = new Acceso();

        /* Método Credenciales
         * Este método valida las credenciales de un usuario contra los datos 
         * almacenados en la base de datos, utilizando el sp_ValidarCredenciales.
         * Se reciben como entrada los datos del usuario (nombre y contraseña) 
         * encapsulados en un objeto USUARIO.Se crea el parámetros SQL 
         * correspondiente al nombre del usuario y se pasa al procedimiento almacenado.
         * Se abre la conexión a la base de datos y se ejecuta la consulta 
         * mediante el método LeerBase, que devuelve un DataTable.
         * Si el DataTable contiene exactamente una fila, significa que
         * ese usuario existe y falta validar la contraseña.En ese caso, se 
         * valida la contraseña ingresada por el usuario con la traida de la BD.
         * Si la validacion es correcta se construye y retorna un nuevo objeto USUARIO 
         * con los datos recuperados de la base de datos.Si no se encuentra ninguna
         * coincidencia, el método retorna null, indicando que las credenciales son inválidas.
        */
        public BE.Usuario ObtenerUsuarioPorCredenciales(BE.Usuario usuario)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.Crear_Parametro("@usuario_nombre", usuario.Nombre));
            parametros.Add(acceso.Crear_Parametro("@password", usuario.Password));

            acceso.AbrirConexion();
            DataTable tabla = acceso.LeerBase("SP_Usuario_ValidarCredenciales", parametros);
            acceso.CerrarConexion();

            if (tabla.Rows.Count == 1)
            {
                usuario.ID = Convert.ToInt32(tabla.Rows[0]["ID_Usuario"]);
                return usuario;
            }
            else
            {
                return null;
            }
        }
    }
}