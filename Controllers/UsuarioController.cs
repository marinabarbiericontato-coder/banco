using Microsoft.AspNetCore.Mvc;
using Projeto_BancoDados.Models;
using Projeto_BancoDados.Repository.Contract;

namespace Projeto_BancoDados.Controllers
{
    public class UsuarioController : Controller
    {
        private IUsuarioRepository _usuarioRepository;

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public IActionResult Index()
        {
            return View(_usuarioRepository.ObterTodosUsuarios());
        }

        [HttpGet]
        public IActionResult CadastrarUsuario()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CadastrarUsuario(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _usuarioRepository.CadastrarUsuario(usuario);

            }
            return RedirectToAction(nameof(Index));
        }
    }
}
