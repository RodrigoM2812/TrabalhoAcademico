using Academico.Models;

namespace Academico.Repositories
{
    public class InMemoryInstituicaoRepository : IInstituicaoRepository
    {
        private readonly List<Instituicao> _instituicoes = new List<Instituicao>();
        private int _nextId = 1;
        private readonly object _lock = new object();

        public InMemoryInstituicaoRepository()
        {
            _instituicoes.Add(new Instituicao
            {
                InstituicaoID = _nextId++,
                Nome = "Instituição Exemplo",
                Endereco = "Rua Exemplo, 123"
            });
        }

        public Task<IEnumerable<Instituicao>> GetAll(CancellationToken cancellationToken = default)
        {
            IEnumerable<Instituicao> result;
            lock (_lock)
            {
                result = _instituicoes.Select(i => i).ToList();
            }
            return Task.FromResult(result);
        }

        public Task<Instituicao?> GetById(int id, CancellationToken cancellationToken = default)
        {
            Instituicao? instituicao;
            lock (_lock)
            {
                instituicao = _instituicoes.FirstOrDefault(i => i.InstituicaoID == id);
            }
            return Task.FromResult(instituicao);
        }

        public Task Create(Instituicao instituicao, CancellationToken cancellationToken = default)
        {
            lock (_lock)
            {
                instituicao.InstituicaoID = _nextId++;
                _instituicoes.Add(instituicao);
            }
            return Task.CompletedTask;
        }

        public Task Edit(Instituicao instituicao, CancellationToken cancellationToken = default)
        {
            lock (_lock)
            {
                var existing = _instituicoes.FirstOrDefault(i => i.InstituicaoID == instituicao.InstituicaoID);
                if (existing != null)
                {
                    existing.Nome = instituicao.Nome;
                    existing.Endereco = instituicao.Endereco;
                }
            }
            return Task.CompletedTask;
        }

        public Task Delete(int id, CancellationToken cancellationToken = default)
        {
            lock (_lock)
            {
                var instituicao = _instituicoes.FirstOrDefault(i => i.InstituicaoID == id);
                if (instituicao != null)
                    _instituicoes.Remove(instituicao);
            }
            return Task.CompletedTask;
        }

        public Task<bool> Exists(int id, CancellationToken cancellationToken = default)
        {
            bool exists;
            lock (_lock)
            {
                exists = _instituicoes.Any(i => i.InstituicaoID == id);
            }
            return Task.FromResult(exists);
        }
    }
}
