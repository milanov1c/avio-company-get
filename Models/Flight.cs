using AvioCompany.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvioCompany.Models;

public partial class Flight
{
    [Key]
    [Column("FlightID")]
    public int FlightId { get; set; }

    [Required(ErrorMessage = "Flight date is required")]
    [Column(TypeName = "datetime")]
    public DateTime FlightDate { get; set; }

    [Required(ErrorMessage = "Number of stops is required")]
    public int NumberOfStops { get; set; }

    [Required(ErrorMessage = "Total seats is required")]
    public int TotalSeats { get; set; }

    public int AvailableSeats { get; set; }

    public bool IsActive { get; set; }

    [BindNever]
    public int? AgentId { get; set; }

    [Required(ErrorMessage = "Departure is required")]
    public int? DepartmentId { get; set; }

    [Required(ErrorMessage = "Arrival is required")]
    public int? ArrivalId { get; set; }

    [ForeignKey("AgentId")]
    [InverseProperty("Flights")]
    public virtual User? Agent { get; set; } = null!;

    [ForeignKey("ArrivalId")]
    [InverseProperty("FlightArrivals")]
    public virtual Destination? Arrival { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("FlightDepartments")]
    public virtual Destination? Department { get; set; } = null!;

    [InverseProperty("Flight")]
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
