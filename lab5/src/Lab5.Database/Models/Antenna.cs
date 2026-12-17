using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

public sealed class Antenna
{
    public uint Band {get;set;}
    [Range(-100, 0)]
    public int GainDbi {get;set;}
}