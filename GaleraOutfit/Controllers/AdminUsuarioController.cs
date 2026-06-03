using GaleraOutfit.Data;
using GaleraOutfit.Models;
using GaleraOutfit.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GaleraOutfit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUsuarioController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminUsuarioController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ======================= LISTAR USUÁRIOS =======================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var usuarios = await _userManager.Users.ToListAsync();
                var usuariosComRoles = new List<UsuarioRoleViewModel>();

                foreach (var user in usuarios)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    usuariosComRoles.Add(new UsuarioRoleViewModel
                    {
                        Id = user.Id,
                        Email = user.Email ?? "",
                        NomeCompleto = user.NomeCompleto,
                        Pontos = user.Pontos,
                        VendasMes = user.VendasMes,
                        MetaMensal = user.MetaMensal,
                        Roles = roles.ToList(),
                        EhFuncionario = user.EhFuncionario
                    });
                }

                return View(usuariosComRoles);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar usuários: {ex.Message}";
                return View(new List<UsuarioRoleViewModel>());
            }
        }

        // ======================= EDITAR USUÁRIO =======================
        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();

                var roles = await _userManager.GetRolesAsync(user);
                var todasRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

                var model = new EditarUsuarioViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "",
                    NomeCompleto = user.NomeCompleto,
                    Pontos = user.Pontos,
                    MetaMensal = user.MetaMensal,
                    VendasMes = user.VendasMes,
                    SelectedRoles = roles.ToList(),
                    TodasRoles = todasRoles
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao carregar usuário: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null) return NotFound();

                user.NomeCompleto = model.NomeCompleto;
                user.Pontos = model.Pontos;
                user.MetaMensal = model.MetaMensal;

                await _userManager.UpdateAsync(user);

                var rolesAtuais = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, rolesAtuais);
                await _userManager.AddToRolesAsync(user, model.SelectedRoles);

                TempData["Sucesso"] = "Usuário atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar usuário: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ======================= CRIAR FUNCIONÁRIO =======================
        [HttpGet]
        public async Task<IActionResult> CriarFuncionario()
        {
            var todasRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            var model = new CriarFuncionarioViewModel
            {
                TodasRoles = todasRoles,
                SelectedRoles = new List<string>()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarFuncionario(CriarFuncionarioViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.TodasRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                    return View(model);
                }

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("", "E-mail já cadastrado!");
                    model.TodasRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                    return View(model);
                }

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NomeCompleto = model.NomeCompleto,
                    EmailConfirmed = true,
                    Pontos = model.Pontos,
                    MetaMensal = model.MetaMensal,
                    VendasMes = 0,
                    EhFuncionario = model.SelectedRoles.Contains("Funcionario") || model.SelectedRoles.Contains("Admin")
                };

                var result = await _userManager.CreateAsync(user, model.Senha);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    model.TodasRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                    return View(model);
                }

                await _userManager.AddToRolesAsync(user, model.SelectedRoles);

                TempData["Sucesso"] = "Funcionário criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao criar funcionário: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ======================= RESETAR SENHA =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetarSenha(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var novaSenha = "Func123!";
                var result = await _userManager.ResetPasswordAsync(user, token, novaSenha);

                if (result.Succeeded)
                    TempData["Sucesso"] = $"Senha redefinida para: {novaSenha}";
                else
                    TempData["Erro"] = "Erro ao redefinir senha";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ======================= EXCLUIR USUÁRIO =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                    TempData["Sucesso"] = "Usuário excluído com sucesso!";
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["Erro"] = "Erro ao excluir usuário";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}