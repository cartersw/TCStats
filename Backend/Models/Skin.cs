using System;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Skin
{
    public int Id { get; set; }
    [Required]
    [MaxLength(11)]
    public double FloatValue { get; set; }
    [Required]
    public int Collection { get; set; }
}   
