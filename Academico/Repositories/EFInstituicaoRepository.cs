using Academico.Data;
using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories
{
    public class EFInstituicaoRepository : IInstituicaoRepository
    {
        private readonly EducacionalContext _context;

        public EFInstituicaoRepository(EducacionalContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Instituicao>> GetAll(CancellationToken cancellationToken = default)
        {
            return await _context.Instituicoes.OrderBy(i => i.Nome).ToListAsync(cancellationToken);
        }

        public async Task<Instituicao?> GetById(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Instituicoes.FirstOrDefaultAsync(i => i.InstituicaoID == id, cancellationToken);
        }

        public async Task Create(Instituicao instituicao, CancellationToken cancellationToken = default)
        {
            _context.Add(instituicao);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task Edit(Instituicao instituicao, CancellationToken cancellationToken = default)
        {
            _context.Update(instituicao);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task Delete(int id, CancellationToken cancellationToken = default)
        {
            var instituicao = await GetById(id, cancellationToken);
            if (instituicao != null)
            {
                _context.Instituicoes.Remove(instituicao);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> Exists(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Instituicoes.AnyAsync(i => i.InstituicaoID == id, cancellationToken);
        }
    }
}
