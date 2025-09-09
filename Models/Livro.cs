using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BibliotecaMongo.Models;

public class Livro
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("Titulo")]
    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [BsonElement("AnoPublicacao")]
    [Range(1500, 2100, ErrorMessage = "Ano inválido")]
    public int AnoPublicacao { get; set; }

    [BsonElement("Autores")]
    [MinLength(1, ErrorMessage = "Informe pelo menos um autor")]
    public List<Autor> Autores { get; set; } = new();
}
