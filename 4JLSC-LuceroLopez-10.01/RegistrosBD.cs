using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using _4JLSC_LuceroLopez_10._01.Core;
using System.Runtime.Remoting.Messaging;
using System.Windows.Forms;

namespace _4JLSC_LuceroLopez_10._01.Infrastructure
{
    public class RegistroBD
    {
        private readonly string conexionString;
        public RegistroBD(string connectionString)
        {
            conexionString = connectionString;
        }
    public List<Registro> GetRegistro()
    {
            const string sql = @"
                SELECT Id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero
                FROM registro
                ORDER BY Id DESC;";
            var lista = new List<Registro>();
            using (var connection = new MySqlConnection(conexionString))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Registro
                        {
                            Id = reader.GetInt32("ID"),
                            Nombre = reader.GetString("Nombre"),
                            Apellidos = reader.GetString("Apellidos"),
                            Estatura = reader.GetFloat("Estatura"),
                            Edad = reader.GetInt32("Edad"),
                            Telefono = reader.GetInt64("Telefono"),
                            Genero = reader.GetString("Genero")
                        });
                    }
                }
            }
            return lista;
        }

        //Buscar por Nombre, Apellidos o Telefono
        public List<Registro> BuscarUsuarios(string filtro)
        {
            string sql = @"SELECT Id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero
                         FROM registro
                         WHERE Nombre LIKE @Filtro OR Apellidos LIKE @Filtro OR Telefono LIKE @Filtro
                         ORDER BY Id DESC;";
            var lista = new List<Registro>();

            using (var connection = new MySqlConnection(conexionString))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Filtro", $"%{filtro}%");
                connection.Open();
            
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new Registro
                    {
                        Id = reader.GetInt32("Id"),
                        Nombre = reader.GetString("Nombre"),
                        Apellidos = reader.GetString("Apellidos"),
                        Estatura = reader.GetFloat("Estatura"),
                        Edad = reader.GetInt32("Edad"),
                        Telefono = reader.GetInt64("Telefono"),
                        Genero = reader.GetString("Genero")
                    });
                }
            }
            }
            return lista;
        }
    }
}






