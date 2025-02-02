using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

public class Send {
    private readonly ITelegramBotClient _botClient;

    // Для того чтобы в отдалённой функции использовать _botCliend, его необходимо передать рекурсией.
    public Send(ITelegramBotClient botClient) {
        _botClient = botClient;
    }

    // Ожидается, что это станет универсальным способос отправки сообщений. 
    public async Task SendMessageAsync(int id, string? firstName, string text,IReplyMarkup ikm)
    {
        Console.WriteLine($"[SERVER][USER:{id} ({firstName})] {text}");
        await _botClient.SendMessage(id, text, replyMarkup: ikm);
    }

    public async Task SendMessageAsync(int id, string? firstName, string text)
    {
        Console.WriteLine($"[SERVER][USER:{id} ({firstName})] {text}");
        await _botClient.SendMessage(id, text);
    }
}