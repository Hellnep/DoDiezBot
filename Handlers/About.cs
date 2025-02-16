using Telegram.Bot;
public class About {
    private ITelegramBotClient _botClient;

    public About(ref ITelegramBotClient botClient) {
        _botClient = botClient;
    }

    public async Task HandleAboutCommandAsync(long id, string name) {
        await _botClient.SendMessage(
            chatId: id,  
            text: "Наша задача строиться на создание различных телеграм ботов, под каждого нашего клиента"
        );
    }
}