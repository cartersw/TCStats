using System;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Rarity
{
public int Id { get; set; }
[Required]
public string Name { get; set; } = string.Empty;
}
