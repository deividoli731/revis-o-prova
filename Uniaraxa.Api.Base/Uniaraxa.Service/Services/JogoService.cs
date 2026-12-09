
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class JogoService(IJogoRepository repository) : IJogoService
{
    public IEnumerable<Jogo> GetAll() => repository.GetAll();

    public Jogo? GetById(int id) => repository.GetById(id);

    public IEnumerable<Jogo> GetByGenero(string genero)
        => repository.GetByGenero(genero);

    public IEnumerable<Jogo> GetAtivos() => repository.GetAtivos();

    public void Add(Jogo jogo)
    {
        Validar(jogo);

        if (repository.GetByTitulo(jogo.Titulo) != null)
            throw new ArgumentException("Já existe um jogo com esse título.");

        repository.Add(jogo);
    }

    public bool Update(int id, Jogo jogo)
    {
        if (repository.GetById(id) == null)
            return false;

        Validar(jogo);

        var existente = repository.GetByTitulo(jogo.Titulo);

        if (existente != null && existente.Id != id)
            throw new ArgumentException("Já existe um jogo com esse título.");

        jogo.Id = id;
        repository.Update(jogo);
        return true;
    }

    public bool Delete(int id)
    {
        if (repository.GetById(id) == null)
            return false;

        repository.Delete(id);
        return true;
    }

    private void Validar(Jogo jogo)
    {
        if (string.IsNullOrWhiteSpace(jogo.Titulo))
            throw new ArgumentException("O título é obrigatório.");

        if (string.IsNullOrWhiteSpace(jogo.Genero))
            throw new ArgumentException("O gênero é obrigatório.");

        if (jogo.AnoLancamento <= 0)
            throw new ArgumentException("Ano de lançamento inválido.");

        if (string.IsNullOrWhiteSpace(jogo.Desenvolvedora))
            throw new ArgumentException("A desenvolvedora é obrigatória.");

        if (jogo.Preco < 0)
            throw new ArgumentException("O preço não pode ser negativo.");
    }
}
