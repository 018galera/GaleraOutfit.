using GaleraOutfit.Models;
using GaleraOutfit.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GaleraOutfit.Controllers
{
    public class AuthController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult EscolherLogin()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LoginCliente()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginCliente(string email, string senha)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null || !await _userManager.IsInRoleAsync(user, "Cliente"))
                {
                    TempData["Erro"] = "Conta de cliente não encontrada.";
                    return View();
                }

                var resultado = await _signInManager.PasswordSignInAsync(email, senha, false, false);

                if (!resultado.Succeeded)
                {
                    TempData["Erro"] = "E-mail ou senha inválidos.";
                    return View();
                }

                TempData["Sucesso"] = "Login de cliente realizado com sucesso.";
                return RedirectToAction("Catalogo", "Produto");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao realizar login: {ex.Message}";
                return View();
            }
        }

        [HttpGet]
        public IActionResult LoginFuncionario()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginFuncionario(string email, string senha)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null || !await _userManager.IsInRoleAsync(user, "Funcionario"))
                {
                    TempData["Erro"] = "Conta de funcionário não encontrada.";
                    return View();
                }

                var resultado = await _signInManager.PasswordSignInAsync(email, senha, false, false);

                if (!resultado.Succeeded)
                {
                    TempData["Erro"] = "E-mail ou senha inválidos.";
                    return View();
                }

                TempData["Sucesso"] = "Login de funcionário realizado com sucesso!";
                return RedirectToAction("Dashboard", "Funcionario");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao realizar login: {ex.Message}";
                return View();
            }
        }

        [HttpGet]
        public IActionResult LoginAdmin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginAdmin(string email, string senha)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    TempData["Erro"] = "Conta de administrador não encontrada.";
                    return View();
                }

                var resultado = await _signInManager.PasswordSignInAsync(email, senha, false, false);

                if (!resultado.Succeeded)
                {
                    TempData["Erro"] = "E-mail ou senha inválidos.";
                    return View();
                }

                TempData["Sucesso"] = "Login de administrador realizado com sucesso.";
                return RedirectToAction("Dashboard", "Admin");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao realizar login: {ex.Message}";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var usuarioExistente = await _userManager.FindByEmailAsync(model.Email);

                if (usuarioExistente != null)
                {
                    ModelState.AddModelError(string.Empty, "Já existe uma conta com esse e-mail.");
                    return View(model);
                }

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NomeCompleto = model.NomeCompleto,
                    EmailConfirmed = true,
                    Pontos = 0,
                    EhFuncionario = false
                };

                var result = await _userManager.CreateAsync(user, model.Senha);

                if (!result.Succeeded)
                {
                    foreach (var erro in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, erro.Description);
                    }
                    return View(model);
                }

                await _userManager.AddToRoleAsync(user, "Cliente");
                await _signInManager.SignInAsync(user, false);

                TempData["Sucesso"] = "Conta criada com sucesso!";

                // CORREÇÃO: Redireciona para o Catálogo (não Produto/Catalogo)
                return RedirectToAction("Catalogo", "Produto");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Erro ao criar conta: {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult EsqueciSenha()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EsqueciSenha(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    TempData["Erro"] = "Nenhuma conta encontrada com esse e-mail.";
                    return View(model);
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                TempData["Sucesso"] = $"Token gerado com sucesso: {token}";
                return View(new ForgotPasswordViewModel());
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao gerar token: {ex.Message}";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();

                foreach (var cookie in Request.Cookies.Keys)
                {
                    Response.Cookies.Delete(cookie);
                }

                HttpContext.Session.Clear();

                TempData["Sucesso"] = "Logout realizado com sucesso!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao fazer logout: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Sair()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();

            foreach (var cookie in Request.Cookies.Keys)
            {
                Response.Cookies.Delete(cookie);
            }

            TempData["Sucesso"] = "Logout realizado com sucesso!";
            return RedirectToAction("Index", "Home");
        }
    }
}