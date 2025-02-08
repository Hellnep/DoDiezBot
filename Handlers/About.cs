using Telegram.Bot;
using Telegram.Bot.Types;
public class AboutBot {
    private readonly ITelegramBotClient _botClient;

    public AboutBot(ITelegramBotClient botClient) {
        _botClient = botClient;
    }

    public async Task HandleAboutCommandAsync(CallbackQuery callbackQuery) {
        var send = new Send(_botClient);

        await _botClient.AnswerCallbackQuery(
            callbackQueryId: callbackQuery.Id
        );

        await send.SendMessageAsync(
            (int)callbackQuery.From.Id, 
            callbackQuery.From.Username, 
            "Наша задача строиться на создание различных телеграм ботов, под каждого нашего клиента"
        );
    }
}