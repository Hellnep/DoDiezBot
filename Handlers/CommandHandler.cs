using System.Reflection.Metadata;
using _DataUsers;
using Telegram.Bot;
using Telegram.Bot.Types;

public class CommandHandler {
    private readonly Dictionary<string, Func<Message, Task>> _commands;

    private readonly ITelegramBotClient _botClient;

    /* Это пулл команд хранящиеся в боте. Как только обработчик сообщений поймёт
    что сообщение начинается с /, оно отправит сообщение сюда, для того чтобы соотнести
    сообщение и команду, и когда найдётся совпадение запуститься следующая функция по отправке
    сообщения.
    */
    public CommandHandler(ITelegramBotClient botClient, Message message) {
        // Получение списка пользователей и их последующая обработка.
        var permissionUsers = new Users(message);

        // Обработка команд.
        var _StartCommand = new StartCommand(botClient);
        var _AboutBot = new AboutBot(botClient);
        
        // Сравнение полученных прав и предоставление им определенных команд.
        switch(permissionUsers.GetPermission().Result) {
            case Permission.Client:
                _commands = new Dictionary<string, Func<Message, Task>> {
                    { "/start", _StartCommand.HandleStartCommand },
                    // { "/about", _AboutBot.HandleAboutCommand },
                    // { "/settings", HandleSettingsCommand },
                };
                break;
            case Permission.Admin:
                _commands = new Dictionary<string, Func<Message, Task>> {
                    { "/start", _StartCommand.HandleStartCommand },
                    // { "/help", HandleStopCommand },
                    // { "/settings", HandleSettingsCommand },
                };
                break;
        }
    }
    public async Task HandleCommand(Message message) {
        var command = message.Text.Split(' ')[0].ToLower();
        if(_commands.TryGetValue(command, out var handler)) {
            await handler(message);
        }
    }
}