using EvaParcial2_POO.Datos;
using EvaParcial2_POO.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace EvaParcial2_POO.Negocio.Contratos
{
    public class ContratoDatos
    {
        public List<Contrato> Listar()
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Contratos
                    .Include(c => c.IdClienteNavigation)
                    .Include(c => c.IdVehiculoNavigation)
                    .ToList();
            }
        }
        public List<Contrato> ListarPorCliente(int idCliente)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Contratos
                    .Include(c => c.IdVehiculoNavigation)
                    .Include(c => c.IdClienteNavigation)
                    .Where(c => c.IdCliente == idCliente)
                    .ToList();
            }
        }
        public Contrato? ConsultarPorId(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Contratos.Find(id);
            }
        }

        public void Registrar(Contrato contrato)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Contratos.Add(contrato);
                contexto.SaveChanges();
            }
        }

        public void Actualizar(Contrato contrato)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Contratos.Update(contrato);
                contexto.SaveChanges();
            }
        }

        public bool ExisteCruceFechas(
            int idVehiculo,
            DateOnly fechaInicio,
            DateOnly fechaFin,
            int idExcluir = 0)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Contratos.Any(c =>
                    c.IdVehiculo == idVehiculo &&
                    c.IdContrato != idExcluir &&
                    c.Estado != "CANCELADO" &&
                    fechaInicio <= c.FechaFin &&
                    fechaFin >= c.FechaInicio);
            }
        }

        public void Eliminar(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                var contrato = contexto.Contratos.Find(id);

                if (contrato != null)
                {
                    contexto.Contratos.Remove(contrato);
                    contexto.SaveChanges();
                }
            }
        }
        public bool TienePagos(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Pagos.Any(p => p.IdContrato == id);
            }
        }
    }
}
