using Academico.Models;
using Academico.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers
{
    public class InstituicaoController : Controller
    {
        private readonly IInstituicaoRepository _instituicaoRepository;

        public InstituicaoController(IInstituicaoRepository repository)
        {
            _instituicaoRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<IActionResult> Index()
        {
            var instituicoes = await _instituicaoRepository.GetAll();
            return View(instituicoes);
        }

        public IActionResult Create()
        {
            return View(new Instituicao());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Instituicao instituicao)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _instituicaoRepository.Create(instituicao);
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Não foi possível inserir os dados.");
            }
            return View(instituicao);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var instituicao = await _instituicaoRepository.GetById(id.Value);
            if (instituicao == null) return NotFound();
            return View(instituicao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InstituicaoID", "Nome", "Endereco")] Instituicao instituicao)
        {
            if (id != instituicao.InstituicaoID) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _instituicaoRepository.Edit(instituicao);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _instituicaoRepository.Exists(instituicao.InstituicaoID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(instituicao);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var instituicao = await _instituicaoRepository.GetById(id.Value);
            if (instituicao == null) return NotFound();
            return View(instituicao);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var instituicao = await _instituicaoRepository.GetById(id.Value);
            if (instituicao == null) return NotFound();
            return View(instituicao);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _instituicaoRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}