using GaleraOutfit.Data;
using GaleraOutfit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GaleraOutfit.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task EntrarNoCanalPrivado(string canal)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, canal);
        }

        public async Task EnviarMensagemPrivada(string canal, string remetenteId, string remetenteNome, string destinatarioId, string mensagem)
        {
            if (string.IsNullOrWhiteSpace(mensagem))
                return;

            var chatMensagem = new ChatMensagem
            {
                RemetenteId = remetenteId,
                DestinatarioId = destinatarioId,
                Mensagem = mensagem.Trim(),
                Lida = false,
                DataEnvio = DateTime.Now
            };

            _context.ChatMensagens.Add(chatMensagem);
            await _context.SaveChangesAsync();

            await Clients.Group(canal).SendAsync(
                "ReceberMensagemPrivada",
                remetenteId,
                remetenteNome,
                chatMensagem.Mensagem,
                chatMensagem.DataEnvio.ToString("HH:mm"));
        }
    }
}