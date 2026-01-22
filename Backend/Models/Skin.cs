using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Skin
{
    public int Id { get; set; }
    [Required]
    public string SkinName { get; set; } = string.Empty;
    [Required]
    [MaxLength(11)]
    public double FloatValue { get; set; }
    public int SkinCollectionId { get; set; }
    //public SkinCollection? SkinCollection { get; set; }
    public int RarityId { get; set; }
    //public Rarity? Rarity { get; set; }
    
}   
