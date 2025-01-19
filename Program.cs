using Telegram.Bot;
using Telegram.Bot.Types;

// Работа с конфигурацией: appsettings.json
public class BotConfiguration {
    public string BotToken { get; set; }
    public string ApiUrl { get; set; }
}

// Основной класс бота.
public class Bot {
    private readonly ITelegramBotClient _BotClient;

    public Bot(BotConfiguration config) {
        _BotClient = new TelegramBotClient(config.BotToken);
    }

    public async Task StartAsync() {
        /*Во многих статьях не указывается это. 
        Есть такая проблемма, что везде нужно использовать .GetMeAsync
        Но с какой то версией, этот метод убрали. Теперь только .GetMe
        */
        var me = await _BotClient.GetMe();
        Console.WriteLine($"Бот {me.Username} запущен");
    }
}
// Обработка сообщений.
public class UpdateHandler {
    private readonly ITelegramBotClient _BotClient;

    public UpdateHandler(ITelegramBotClient botClient) {
        _BotClient = botClient;
    }

    public async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken) {
        if(update.Message is not { } message) return;
        
        // Место под обработку сообщений
    }
}