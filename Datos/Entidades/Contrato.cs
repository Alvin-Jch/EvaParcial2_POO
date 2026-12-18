using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EvaParcial2_POO.Datos.Entidades;

[Table("contratos")]
[Index("IdCliente", Name = "FK_Contrato_Cliente")]
[Index("IdVehiculo", Name = "FK_Contrato_Vehiculo")]
public partial class Contrato
{
    [Key]
    public int IdContrato { get; set; }

    public int IdCliente { get; set; }

    public int IdVehiculo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaRegistro { get; set; }

    [Precision(10, 2)]
    public decimal PrecioPorDia { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [ForeignKey("IdCliente")]
    [InverseProperty("Contratos")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdVehiculo")]
    [InverseProperty("Contratos")]
    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;

    [InverseProperty("IdContratoNavigation")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
