using BackTemplate.Net10.Interfaces;
using Telegram.Bot;

namespace BackTemplate.Net10.Services
{
    public class TgBotService : ITgBotService
    {
        private string token { get; } = "6253488372:AAErol__1y_u1U47ElEYXbyIUtnKzOK162s";
        private int chatId = -841144899;
        private TelegramBotClient client;

        public TgBotService()
        {
            client = new TelegramBotClient(token);
        }

        public async Task SendMessageAsync(string message)
        {
            await client.SendTextMessageAsync(chatId, message);
        }
    }
}
