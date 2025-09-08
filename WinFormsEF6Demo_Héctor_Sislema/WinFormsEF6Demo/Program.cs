using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsEF6Demo.Data;
using WinFormsEF6Demo.Models;
using WinFormsEF6Demo.Utils;

namespace WinFormsEF6Demo
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicializar EF y preparar la base de datos
            using (var db = new AppDb())
            {
                // Inicializar EF (no crea tablas porque SetInitializer es null)
                db.Database.Initialize(false);

                // Abrir la conexión
                var conn = db.Database.Connection;
                if (conn.State == System.Data.ConnectionState.Closed)
                    conn.Open();

                // Contar usuarios de manera segura
                int usuarios = 0;
                try
                {
                    usuarios = db.Usuarios.Count();
                }
                catch
                {
                    usuarios = 0; // Si la tabla no existe aún
                }

                // Mostrar info de conexión
                MessageBox.Show($"Servidor: {conn.DataSource}\nBD: {conn.Database}\nUsuarios: {usuarios}");

                // Crear usuario admin si no hay ninguno
                if (usuarios == 0)
                {
                    db.Usuarios.Add(new Usuario
                    {
                        Login = "admin",
                        PasswordHash = PasswordHasher.Hash("123"),
                        Estado = "A"
                    });
                    db.SaveChanges();
                }
            }

            // Ejecutar el formulario de login
            Application.Run(new Forms.FormLogin());
        }
    }
}

