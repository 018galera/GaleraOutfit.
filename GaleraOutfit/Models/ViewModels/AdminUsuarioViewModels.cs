using System.ComponentModel.DataAnnotations;

namespace GaleraOutfit.Models.ViewModels
{
    public class UsuarioRoleViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public int Pontos { get; set; }
        public decimal VendasMes { get; set; }
        public decimal MetaMensal { get; set; }
        public List<string> Roles { get; set; } = new();
        public bool EhFuncionario { get; set; }
    }

    public class EditarUsuarioViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public int Pontos { get; set; }
        public decimal MetaMensal { get; set; }
        public decimal VendasMes { get; set; }
        public List<string> SelectedRoles { get; set; } = new();
        public List<string> TodasRoles { get; set; } = new();
    }

    public class CriarFuncionarioViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o nome completo")]
        [Display(Name = "Nome Completo")]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        [Display(Name = "Senha")]
        public string Senha { get; set; } = string.Empty;

        [Display(Name = "Pontos Iniciais")]
        public int Pontos { get; set; } = 0;

        [Display(Name = "Meta Mensal (R$)")]
        public decimal MetaMensal { get; set; } = 10000;

        [Display(Name = "Cargos")]
        public List<string> SelectedRoles { get; set; } = new();

        public List<string> TodasRoles { get; set; } = new();
    }
}