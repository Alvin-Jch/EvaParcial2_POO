using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EvaParcial2_POO.Datos
{
    public class Conexion
    {
        private static readonly string cn = "Server=localhost;Port=3306;Database=db_alquiler_autos;User=root;Password=Admin06@lvin;";
        public static AlquilerAutosContext CrearContexto()
        {
            var opciones = new DbContextOptionsBuilder<AlquilerAutosContext>();

            opciones.UseMySql(
                cn,
                ServerVersion.AutoDetect(cn)
            );

            return new AlquilerAutosContext(opciones.Options);
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (var contexto = CrearContexto())
                {
                    return contexto.Database.CanConnect();
                }
            }
            catch
            {
                return false;
            }
        }
    }
}