using Microsoft.Data.Sqlite;
using MVC.Interfaces;
using EspacioUsuario;

public class UsuarioRepository : IUserRepository
{
    private string stringConnection = @"Data Source = C:\Users\santy\Desktop\Taller_TP8\Tienda.db;Cache=Shared";

    public Usuario GetUser(string usuario, string password)
    {
        Usuario user = null;
        string sql = "SELECT Id, Nombre, User, Pass, Rol FROM Usuarios WHERE User = @user AND Pass = @pass";

        using (var connection = new SqliteConnection(stringConnection))
        {
            connection.Open();
            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user", usuario);
                command.Parameters.AddWithValue("@pass", password);

                // --- AGREGAR ESTO PARA VER EN CONSOLA ---
                Console.WriteLine($"[DEBUG] Buscando Usuario: '{usuario}' con Pass: '{password}'");
                // ----------------------------------------

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.WriteLine("[DEBUG] ¡Usuario ENCONTRADO en la BD!"); // Si sale esto, el repo anda bien
                        user = new Usuario
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString(),
                            User = reader["User"].ToString(),
                            Pass = reader["Pass"].ToString(),
                            Rol = reader["Rol"].ToString()
                        };
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Usuario NO encontrado (reader.Read dio false).");
                    }
                }
            }
        }
        return user;
    }
}