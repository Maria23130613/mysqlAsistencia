using MySqlConnector;
using System.Data;

namespace mysqlAsistencia.Clases
{
    internal class Datos
    {
        string cadenaConexion = "server=localhost;user=luis;pwd=joseluis;Database=escolar";
        MySqlConnection conexion;

        private void Conectar()
        {
            try
            {
                conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void Desconectar()
        {
            try
            {
                if (conexion != null)
                {
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public DataSet ejecutar(string comando)
        {
            DataSet ds = new DataSet();

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    MySqlDataAdapter da = new MySqlDataAdapter(comando, conexion);
                    da.Fill(ds);
                }

                return ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR SQL: " + ex.Message);
                return new DataSet();
            }

        }

        public bool ejecutarComando(String comando)
        {
            try
            {
                Conectar();
                MySqlCommand cmd = new MySqlCommand(comando, conexion);
                cmd.ExecuteNonQuery();
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

        }
    }
}

