using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EvaParcial2_POO.Datos.Entidades;

[Table("clientes")]
[Index("Cedula", Name = "Cedula", IsUnique = true)]
public partial class Cliente
{
    [Key]
    public int IdCliente { get; set; }

    [StringLength(15)]
    public string Cedula { get; set; } = null!;

    [StringLength(100)]
    public string Nombres { get; set; } = null!;

    [StringLength(100)]
    public string Apellidos { get; set; } = null!;

    [StringLength(15)]
    public string Telefono { get; set; } = null!;

    [StringLength(100)]
    public string? Correo { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    [StringLength(15)]
    public string Estado { get; set; } = null!;

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}
