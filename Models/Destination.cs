using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AvioCompany.Models;

[Index("City", Name = "IX_Destinations", IsUnique = true)]
public partial class Destination
{
    [Key]
    public int DestinationId { get; set; }

    [StringLength(50)]
    public string City { get; set; } = null!;

    [InverseProperty("Arrival")]
    public virtual ICollection<Flight> FlightArrivals { get; set; } = new List<Flight>();

    [InverseProperty("Department")]
    public virtual ICollection<Flight> FlightDepartments { get; set; } = new List<Flight>();
}
