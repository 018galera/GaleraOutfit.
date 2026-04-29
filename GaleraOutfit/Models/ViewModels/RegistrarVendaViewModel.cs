using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GaleraOutfit.Models.ViewModels
{
    public class RegistrarVendaViewModel
    {
        [Required(ErrorMessage = "Selecione um produto.")]
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "Selecione uma variação.")]
        public int ProdutoVariacaoId { get; set; }

        [Required(ErrorMessage = "Informe a quantidade.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe uma quantidade válida.")]
        public int Quantidade { get; set; } = 1;

        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }

        public List<SelectListItem> Produtos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Variacoes { get; set; } = new List<SelectListItem>();
    }
}