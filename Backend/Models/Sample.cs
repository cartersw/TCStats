using System;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Sample
{
    public int Id {get; set;}
    [Required]
    [MaxLength(30)]
    public string Name {get; set;} = string.Empty;
}

