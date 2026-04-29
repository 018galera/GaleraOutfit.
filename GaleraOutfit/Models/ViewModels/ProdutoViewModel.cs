using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GaleraOutfit.Models.ViewModels
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do produto.")]
        [Display(Name = "Nome do Produto")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a descrição curta.")]
        [Display(Name = "Descrição Curta")]
        public string DescricaoCurta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a descrição completa.")]
        [Display(Name = "Descrição Completa")]
        public string DescricaoCompleta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o preço.")]
        [Display(Name = "Preço")]
        [DataType(DataType.Currency)]
        public decimal Preco { get; set; }

        [Display(Name = "Preço Promocional")]
        [DataType(DataType.Currency)]
        public decimal? PrecoPromocional { get; set; }

        [Display(Name = "Em Destaque")]
        public bool Destaque { get; set; }

        [Display(Name = "Em Oferta")]
        public bool Oferta { get; set; }

        [Display(Name = "Produto Ativo")]
        public bool Ativo { get; set; } = true;

        [Required(ErrorMessage = "Informe o gênero.")]
        [Display(Name = "Gênero")]
        public string Genero { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione a categoria.")]
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }

        [Display(Name = "Imagem do Produto")]
        public IFormFile? ImagemArquivo { get; set; }

        [Display(Name = "Imagem Atual")]
        public string? ImagemAtualUrl { get; set; }

        public List<SelectListItem> Categorias { get; set; } = new();

        // ======================= NOVAS PROPRIEDADES PARA VARIAÇÕES E ESTOQUE =======================

        [Display(Name = "Variações do Produto")]
        public List<ProdutoVariacaoViewModel> Variacoes { get; set; } = new();
    }

    // ViewModel para as variações do produto
    public class ProdutoVariacaoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a cor.")]
        [Display(Name = "Cor")]
        public string Cor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o tamanho.")]
        [Display(Name = "Tamanho")]
        public string Tamanho { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a quantidade em estoque.")]
        [Display(Name = "Estoque")]
        [Range(0, 9999, ErrorMessage = "Estoque deve ser entre 0 e 9999")]
        public int Estoque { get; set; }

        [Display(Name = "SKU")]
        public string? SKU { get; set; }
    }
}