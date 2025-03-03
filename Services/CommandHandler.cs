using Customers;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

/* 
Это пулл команд хранящиеся в боте. Как только обработчик сообщений поймёт
что сообщение начинается с /, оно отправит сообщение сюда, для того чтобы соотнести
сообщение и команду, и когда найдётся совпадение запуститься следующая функция по отправке
сообщения.
*/
public class CommandHandler {
    private readonly Dictionary<string, Func<Message, Task>> _commands;

    
    public CommandHandler(ref ITelegramBotClient botClient, ref Message message, Access access) {
        // Обработка команд.
        var start = new Start(ref botClient);
        var about = new About(ref botClient);
        
        // Сравнение полученных прав и предоставление им определенных команд.
        switch(access) {
            default: 
                _commands = new Dictionary<string, Func<Message, Task>> {
                    { "/start", start.HandleStartCommand },
                    { "/about", about.HandleAboutCommandAsync },
                    // { "/settings", HandleSettingsCommand },
                };
                break;
            case Access.Administrator:
                _commands = new Dictionary<string, Func<Message, Task>> {
                    // { "/start", _StartCommand.HandleStartCommand },
                    // { "/about", _AboutBot.HandleAboutCommand },
                    // { "/settings", HandleSettingsCommand },
                };
                break;
        }
    }
    public async Task HandleCommand(Message message) {
        string command = message.Text.Split(' ')[0].ToLower();

        /*
        Обработка команд в зависимости от типа чата, будь то приватный чат,
        группа или супер группа.
        */
        switch(message.Chat.Type) {
            case ChatType.Private:
                if(_commands.TryGetValue(command, out var handler)) {
                    await handler(message);
                }
                break;
            case ChatType.Group:
                string command_group = command.Split('@')[0].ToLower();
                if(_commands.TryGetValue(command_group, out var handle)) {
                    await handle(message);
                }
                break;
        }
        
    }
}