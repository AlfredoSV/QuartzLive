using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Models;

public partial class LogEntry
{
    [Key]
    public int? Id { get; set; }

    public string? Message { get; set; }

    public DateTime? TimeStamp { get; set; }
}
