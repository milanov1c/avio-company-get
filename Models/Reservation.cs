using AvioCompany.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvioCompany.Models;

public partial class Reservation
{
    [Key]
    public int ReservationId { get; set; }

    public int UserId { get; set; }

    public int FlightId { get; set; }

    public int SeatCount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ReservationDate { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = null!;

    [ForeignKey("FlightId")]
    [InverseProperty("Reservations")]
    public virtual Flight Flight { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Reservations")]
    public virtual User User { get; set; } = null!;

    [NotMapped]
    public ReservationStatusEnum StatusEnum
    {
        get => Enum.Parse<ReservationStatusEnum>(Status);
        set => Status = value.ToString();
    }
}
