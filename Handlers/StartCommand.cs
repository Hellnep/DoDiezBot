using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

public class StartCommand {
    private readonly ITelegramBotClient _botClient;

    public StartCommand(ITelegramBotClient botClient) {
        _botClient = botClient;
    }
    public async Task HandleStartCommand(Message message) {
        var send = new Send(_botClient);

        var ink = new InlineKeyboardMarkup(
            new[] {
                InlineKeyboardButton.WithCallbackData("О нас", "About")
            }
        );

        await send.SendMessageAsync(
            id: (int)message.Chat.Id, 
            userName: message.From.Username, 
            text: $"Добро пожаловать @{message.From.Username}! Я бот созданный командой по разработке: Название будет потом. Они специализируются на разработке различных телеграм ботов.", ikm: ink
        );
    }
}