using Microsoft.Extensions.Options;
using MongoDB.Driver;
using BibliotecaMongo.Models;

namespace BibliotecaMongo.Data;

public class MongoContext
{
    private readonly IMongoDatabase _db;
    public IMongoCollection<Livro> Livros { get; }

    public MongoContext(IOptions<MongoDbOptions> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        _db = client.GetDatabase(options.Value.DatabaseName);
        Livros = _db.GetCollection<Livro>(options.Value.BooksCollectionName);
    }
}
