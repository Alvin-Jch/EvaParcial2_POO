using EvaParcial2_POO.Datos;
using EvaParcial2_POO.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace EvaParcial2_POO.Negocio.Vehiculos
{
    public class VehiculoDatos
    {
        public List<Vehiculo> Listar()
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Vehiculos.ToList();
            }
        }

        public Vehiculo? ConsultarPorId(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Vehiculos.Find(id);
            }
        }

        public bool ExistePlaca(string placa, int idExcluir = 0)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Vehiculos.Any(v =>
                    v.Placa == placa &&
                    v.IdVehiculo != idExcluir);
            }
        }

        public void Registrar(Vehiculo vehiculo)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Vehiculos.Add(vehiculo);
                contexto.SaveChanges();
            }
        }

        public void Actualizar(Vehiculo vehiculo)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Vehiculos.Update(vehiculo);
                contexto.SaveChanges();
            }
        }

        public bool TieneContratos(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Contratos
                    .Any(c => c.IdVehiculo == id);
            }
        }

        public void Eliminar(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                var vehiculo = contexto.Vehiculos.Find(id);

                if (vehiculo != null)
                {
                    contexto.Vehiculos.Remove(vehiculo);
                    contexto.SaveChanges();
                }
            }
        }
    }
}