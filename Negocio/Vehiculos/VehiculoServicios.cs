using EvaParcial2_POO.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace EvaParcial2_POO.Negocio.Vehiculos
{
    public class VehiculoServicios
    {
        private readonly VehiculoDatos datos = new VehiculoDatos();

        public List<Vehiculo> Listar()
        {
            return datos.Listar();
        }

        public Vehiculo? ConsultarPorId(int id)
        {
            return datos.ConsultarPorId(id);
        }

        public string Registrar(Vehiculo vehiculo)
        {
            if (string.IsNullOrWhiteSpace(vehiculo.Placa) ||
                string.IsNullOrWhiteSpace(vehiculo.Marca) ||
                string.IsNullOrWhiteSpace(vehiculo.Modelo))
            {
                return "Complete los campos obligatorios.";
            }

            if (vehiculo.Anio < 1900)
            {
                return "Ingrese un año valido.";
            }

            if (vehiculo.PrecioPorDia <= 0)
            {
                return "El precio por dia debe ser mayor a cero.";
            }

            if (datos.ExistePlaca(vehiculo.Placa))
            {
                return "La placa ya se encuentra registrada.";
            }

            datos.Registrar(vehiculo);

            return "Vehiculo registrado correctamente.";
        }

        public string Actualizar(Vehiculo vehiculo)
        {
            if (vehiculo.IdVehiculo <= 0)
                return "Seleccione un vehiculo valido.";

            if (string.IsNullOrWhiteSpace(vehiculo.Placa) ||
                string.IsNullOrWhiteSpace(vehiculo.Marca) ||
                string.IsNullOrWhiteSpace(vehiculo.Modelo))
            {
                return "Complete los campos obligatorios.";
            }

            if (vehiculo.Anio < 1900)
                return "Ingrese un año valido.";

            if (vehiculo.PrecioPorDia <= 0)
                return "El precio por dia debe ser mayor a cero.";

            if (datos.ExistePlaca(vehiculo.Placa, vehiculo.IdVehiculo))
                return "La placa ya pertenece a otro vehiculo.";

            if (datos.ConsultarPorId(vehiculo.IdVehiculo) == null)
                return "El vehiculo no existe.";

            datos.Actualizar(vehiculo);

            return "Vehiculo actualizado correctamente.";
        }

        public string Eliminar(int id)
        {
            if (datos.ConsultarPorId(id) == null)
                return "El vehiculo no existe.";

            if (datos.TieneContratos(id))
                return "No se puede eliminar porque tiene contratos asociados.";

            datos.Eliminar(id);

            return "Vehiculo eliminado correctamente.";
        }
    }
}