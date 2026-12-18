using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EvaParcial2_POO.Datos.Entidades;

[Table("vehiculos")]
[Index("Placa", Name = "Placa", IsUnique = true)]
public partial class Vehiculo
{
    [Key]
    public int IdVehiculo { get; set; }

    [StringLength(10)]
    public string Placa { get; set; } = null!;

    [StringLength(50)]
    public string Marca { get; set; } = null!;

    [StringLength(50)]
    public string Modelo { get; set; } = null!;

    public int Anio { get; set; }

    [StringLength(30)]
    public string? Color { get; set; }

    [Precision(10, 2)]
    public decimal PrecioPorDia { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [InverseProperty("IdVehiculoNavigation")]
    public virtual ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}
