using EvaParcial2_POO.Datos.Entidades;
using EvaParcial2_POO.Negocio.Contratos;
using System;
using System.Collections.Generic;
using System.Text;

namespace EvaParcial2_POO.Negocio.Pagos
{
    public class PagoServicios
    {
        private readonly PagoDatos datos = new PagoDatos();
        private readonly ContratoDatos contratos = new ContratoDatos();

        public List<Pago> Listar()
        {
            return datos.Listar();
        }

        public Pago? ConsultarPorId(int id)
        {
            return datos.ConsultarPorId(id);
        }

        public List<Pago> ListarPorContrato(int idContrato)
        {
            return datos.ListarPorContrato(idContrato);
        }

        public string Registrar(Pago pago)
        {
            if (pago.IdContrato <= 0)
                return "Seleccione un contrato valido.";

            if (pago.Monto <= 0)
                return "El monto debe ser mayor a cero.";

            if (string.IsNullOrWhiteSpace(pago.MetodoPago))
                return "Ingrese el metodo de pago.";

            var contrato = contratos.ConsultarPorId(pago.IdContrato);

            if (contrato == null)
                return "El contrato no existe.";

            if (contrato.Estado == "CANCELADO")
                return "No se pueden registrar pagos en un contrato cancelado.";

            decimal totalPagado = datos.ObtenerTotalPagado(pago.IdContrato);

            if (totalPagado + pago.Monto > contrato.Total)
                return "El monto supera el saldo pendiente del contrato.";

            pago.FechaPago = DateTime.Now;
            pago.Estado = "PAGADO";

            datos.Registrar(pago);

            return "Pago registrado correctamente.";
        }

        public string Actualizar(Pago pago)
        {
            if (pago.IdPago <= 0)
                return "Seleccione un pago valido.";

            if (pago.IdContrato <= 0)
                return "Seleccione un contrato valido.";

            if (pago.Monto <= 0)
                return "El monto debe ser mayor a cero.";

            if (string.IsNullOrWhiteSpace(pago.MetodoPago))
                return "Ingrese el metodo de pago.";

            if (datos.ConsultarPorId(pago.IdPago) == null)
                return "El pago no existe.";

            var contrato = contratos.ConsultarPorId(pago.IdContrato);

            if (contrato == null)
                return "El contrato no existe.";

            if (contrato.Estado == "CANCELADO")
                return "No se pueden registrar pagos en un contrato cancelado.";

            decimal totalPagado = datos.ObtenerTotalPagado(
                pago.IdContrato,
                pago.IdPago
            );

            if (totalPagado + pago.Monto > contrato.Total)
                return "El monto supera el saldo pendiente del contrato.";

            pago.FechaPago = DateTime.Now;
            pago.Estado = "PAGADO";

            datos.Actualizar(pago);

            return "Pago actualizado correctamente.";
        }

        public string Eliminar(int id)
        {
            if (datos.ConsultarPorId(id) == null)
                return "El pago no existe.";

            datos.Eliminar(id);

            return "Pago eliminado correctamente.";
        }
    }
}