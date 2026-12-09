
using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository(DbContext context) : IJogoRepository
{
    public IEnumerable<Jogo> GetAll()
    {
        using var db = context.CreateConnection();
        return db.Query<Jogo>("SELECT * FROM Jogo");
    }

    public Jogo? GetById(int id)
    {
        using var db = context.CreateConnection();
        return db.QueryFirstOrDefault<Jogo>(
            "SELECT * FROM Jogo WHERE Id = @Id", new { Id = id });
    }

    public IEnumerable<Jogo> GetByGenero(string genero)
    {
        using var db = context.CreateConnection();
        return db.Query<Jogo>(
            "SELECT * FROM Jogo WHERE Genero = @Genero",
            new { Genero = genero });
    }

    public IEnumerable<Jogo> GetAtivos()
    {
        using var db = context.CreateConnection();
        return db.Query<Jogo>("SELECT * FROM Jogo WHERE Ativo = 1");
    }

    public Jogo? GetByTitulo(string titulo)
    {
        using var db = context.CreateConnection();
        return db.QueryFirstOrDefault<Jogo>(
            "SELECT * FROM Jogo WHERE LOWER(Titulo) = LOWER(@Titulo)",
            new { Titulo = titulo });
    }

    public void Add(Jogo jogo)
    {
        using var db = context.CreateConnection();
        db.Execute(@"
            INSERT INTO Jogo
            (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES
            (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo)",
            jogo);
    }

    public void Update(Jogo jogo)
    {
        using var db = context.CreateConnection();
        db.Execute(@"
            UPDATE Jogo SET
            Titulo = @Titulo,
            Genero = @Genero,
            AnoLancamento = @AnoLancamento,
            Desenvolvedora = @Desenvolvedora,
            Preco = @Preco,
            Ativo = @Ativo
            WHERE Id = @Id", jogo);
    }

    public void Delete(int id)
    {
        using var db = context.CreateConnection();
        db.Execute("DELETE FROM Jogo WHERE Id = @Id", new { Id = id });
    }
}
