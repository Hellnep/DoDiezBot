using Telegram.Bot;
using Telegram.Bot.Types;

public class MyGroups {
    private ITelegramBotClient _botClient;
    
    public  MyGroups(in ITelegramBotClient botClient) {
        _botClient = botClient;
    }

    public async Task HandleMyGroupsCommand(Message message) {
        
    }
}