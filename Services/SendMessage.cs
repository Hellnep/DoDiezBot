using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

public class Send {
    private readonly ITelegramBotClient _botClient;

    // Для того чтобы в отдалённой функции использовать _botCliend, его необходимо передать рекурсией.
    public Send(ITelegramBotClient botClient) {
        _botClient = botClient;
    }

    // Стандартный способ отправки сообщений пользователю. 
    public async Task SendMessageAsync(int id, string? userName, string text) {
        Console.WriteLine($"{DateTime.Now:T} FROM SERVER TO {userName}: {text}");

        await _botClient.SendMessage(
            chatId: id,
            text: text
        );
    }

    // Перегрузка один: Отправка сообщений пользовалю с кнопками.
    public async Task SendMessageAsync(int id, string? userName, string text, IReplyMarkup ikm) {
        Console.WriteLine($"{DateTime.Now:T} FROM SERVER TO {userName}: {text}");

        await _botClient.SendMessage(
            chatId: id, 
            text: text, 
            replyMarkup: ikm
        );
    }
}