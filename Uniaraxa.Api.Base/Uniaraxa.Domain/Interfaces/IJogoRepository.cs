
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    IEnumerable<Jogo> GetAll();
    Jogo? GetById(int id);
    IEnumerable<Jogo> GetByGenero(string genero);
    IEnumerable<Jogo> GetAtivos();
    Jogo? GetByTitulo(string titulo);
    void Add(Jogo jogo);
    void Update(Jogo jogo);
    void Delete(int id);
}
