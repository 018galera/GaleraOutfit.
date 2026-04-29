namespace GaleraOutfit.Models
{
    public class ChatMensagem
    {
        public int Id { get; set; }

        public string RemetenteId { get; set; } = string.Empty;
        public ApplicationUser? Remetente { get; set; }

        public string DestinatarioId { get; set; } = string.Empty;
        public ApplicationUser? Destinatario { get; set; }

        public string Mensagem { get; set; } = string.Empty;
        public bool Lida { get; set; } = false;

        public DateTime DataEnvio { get; set; } = DateTime.Now;
    }
}