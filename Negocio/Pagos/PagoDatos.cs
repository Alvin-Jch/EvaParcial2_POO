using EvaParcial2_POO.Datos;
using EvaParcial2_POO.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace EvaParcial2_POO.Negocio.Pagos
{
    public class PagoDatos
    {
        public List<Pago> Listar()
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Pagos
                    .Include(p => p.IdContratoNavigation)
                    .ToList();
            }
        }

        public Pago? ConsultarPorId(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Pagos.Find(id);
            }
        }

        public List<Pago> ListarPorContrato(int idContrato)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Pagos
                    .Where(p => p.IdContrato == idContrato)
                    .ToList();
            }
        }

        public decimal ObtenerTotalPagado(int idContrato, int idExcluir = 0)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Pagos
                    .Where(p =>
                        p.IdContrato == idContrato &&
                        p.Estado == "PAGADO" &&
                        p.IdPago != idExcluir)
                    .Sum(p => (decimal?)p.Monto) ?? 0;
            }
        }

        public void Registrar(Pago pago)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Pagos.Add(pago);
                contexto.SaveChanges();
            }
        }

        public void Actualizar(Pago pago)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Pagos.Update(pago);
                contexto.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                var pago = contexto.Pagos.Find(id);

                if (pago != null)
                {
                    contexto.Pagos.Remove(pago);
                    contexto.SaveChanges();
                }
            }
        }
    }
}