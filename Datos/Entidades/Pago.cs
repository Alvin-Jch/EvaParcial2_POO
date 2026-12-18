using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EvaParcial2_POO.Datos.Entidades;

[Table("pagos")]
[Index("IdContrato", Name = "FK_Pago_Contrato")]
public partial class Pago
{
    [Key]
    public int IdPago { get; set; }

    public int IdContrato { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaPago { get; set; }

    [Precision(10, 2)]
    public decimal Monto { get; set; }

    [StringLength(30)]
    public string MetodoPago { get; set; } = null!;

    [StringLength(100)]
    public string? Referencia { get; set; }

    [StringLength(15)]
    public string Estado { get; set; } = null!;

    [ForeignKey("IdContrato")]
    [InverseProperty("Pagos")]
    public virtual Contrato IdContratoNavigation { get; set; } = null!;
}
