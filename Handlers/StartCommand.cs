using System.Reflection.Metadata;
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

        await send.SendMessageAsync((int)message.Chat.Id, message.From.FirstName, $"Добро пожаловать {message.From.FirstName}!\nЯ бот созданный командой по разработке: Название будет потом\nОни специализируются на разработке различных телеграм ботов.");
    }
}