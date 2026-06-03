using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaleraOutfit.Models
{
    public class CupomDesconto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o código do cupom")]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tipo de Desconto")]
        public string TipoDesconto { get; set; } = "Porcentagem";

        [Required]
        [Range(0, 100, ErrorMessage = "Valor inválido")]
        [Display(Name = "Valor do Desconto")]
        public decimal ValorDesconto { get; set; }

        [Display(Name = "Valor Mínimo")]
        public decimal? ValorMinimo { get; set; }

        [Display(Name = "Data de Início")]
        [DataType(DataType.Date)]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de Expiração")]
        [DataType(DataType.Date)]
        public DateTime? DataExpiracao { get; set; }

        [Display(Name = "Quantidade Disponível")]
        public int QuantidadeDisponivel { get; set; } = 1;

        [Display(Name = "Usos por Usuário")]
        public int UsosPorUsuario { get; set; } = 1;

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        [StringLength(200)]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        public int UsosTotal { get; set; } = 0;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public virtual ICollection<CupomUso> Usos { get; set; } = new List<CupomUso>();
    }

    public class CupomUso
    {
        [Key]
        public int Id { get; set; }

        public int CupomId { get; set; }
        public virtual CupomDesconto? Cupom { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public virtual ApplicationUser? Usuario { get; set; }

        public int PedidoId { get; set; }
        public virtual Pedido? Pedido { get; set; }

        public DateTime DataUso { get; set; } = DateTime.Now;
        public decimal ValorDescontoAplicado { get; set; }
    }
}