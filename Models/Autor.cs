using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace BibliotecaMongo.Models;

public class Autor
{
    [BsonElement("Nome")]
    [Required(ErrorMessage = "O nome do autor é obrigatório")]
    public string Nome { get; set; } = string.Empty;

    [BsonElement("Nacionalidade")]
    [Required(ErrorMessage = "A nacionalidade é obrigatória")]
    public string Nacionalidade { get; set; } = string.Empty;
}
