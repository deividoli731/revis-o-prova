
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoService
{
    IEnumerable<Jogo> GetAll();
    Jogo? GetById(int id);
    IEnumerable<Jogo> GetByGenero(string genero);
    IEnumerable<Jogo> GetAtivos();
    void Add(Jogo jogo);
    bool Update(int id, Jogo jogo);
    bool Delete(int id);
}
