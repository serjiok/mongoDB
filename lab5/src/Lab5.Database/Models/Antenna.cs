using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

public sealed class Antenna
{
    
    [BsonElement("band")]
    public int Band {get;set;}
    [Range(-100, 60)]
    
    [BsonElement("gainDbi")]
    public int GainDbi {get;set;}
}