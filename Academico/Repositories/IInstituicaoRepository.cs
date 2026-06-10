using Academico.Models;

namespace Academico.Repositories
{
    public interface IInstituicaoRepository
    {
        Task<IEnumerable<Instituicao>> GetAll(CancellationToken cancellationToken = default);

        Task<Instituicao?> GetById(int id, CancellationToken cancellationToken = default);

        Task Create(Instituicao instituicao, CancellationToken cancellationToken = default);

        Task Edit(Instituicao instituicao, CancellationToken cancellationToken = default);

        Task Delete(int id, CancellationToken cancellationToken = default);

        Task<bool> Exists(int id, CancellationToken cancellationToken = default);
    }
}
