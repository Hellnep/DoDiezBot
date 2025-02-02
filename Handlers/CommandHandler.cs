using Telegram.Bot.Types;

public class CommandHandler {
    private readonly Dictionary<string, Func<Message, Task>> _commands;

    public CommandHandler() {
        _commands = new Dictionary<string, Func<Message, Task>> {
            // { "/start", HandleStartCommand },
            // { "/help", HandleStopCommand },
            // { "/settings", HandleSettingsCommand },
        };
    }

    public async Task HandleCommand(Message message) {
        var command = message.Text.Split(' ')[0].ToLower();
        if(_commands.TryGetValue(command, out var handler)) {
            await handler(message);
        }
    }
}