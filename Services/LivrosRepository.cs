using BibliotecaMongo.Models;
using MongoDB.Driver;

namespace BibliotecaMongo.Services;

public class LivrosRepository
{
    private readonly IMongoCollection<Livro> _collection;

    public LivrosRepository(BibliotecaMongo.Data.MongoContext ctx)
    {
        _collection = ctx.Livros;
    }

    public async Task<List<Livro>> GetAllAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var filter = string.IsNullOrWhiteSpace(search)
            ? Builders<Livro>.Filter.Empty
            : Builders<Livro>.Filter.Or(
                Builders<Livro>.Filter.Regex(l => l.Titulo, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                Builders<Livro>.Filter.ElemMatch(l => l.Autores, a => a.Nome.ToLower().Contains(search.ToLower()))
              );

        return await _collection.Find(filter)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<Livro?> GetByIdAsync(string id) =>
        await _collection.Find(l => l.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Livro livro) =>
        await _collection.InsertOneAsync(livro);

    public async Task UpdateAsync(string id, Livro livro)
    {
        livro.Id = id;
        await _collection.ReplaceOneAsync(l => l.Id == id, livro);
    }

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(l => l.Id == id);
}
