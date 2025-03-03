using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
public class About {
    private ITelegramBotClient _botClient;

    public About(ref ITelegramBotClient botClient) {
        _botClient = botClient;
    }

    public async Task HandleAboutCommandAsync(Message message) {
        var ink = new InlineKeyboardMarkup(
            new[] {
                InlineKeyboardButton.WithCallbackData("О нас", "About")
            }
        );

        var answer = new Answer.Answer();

        await _botClient.SendMessage(
            chatId: message.Chat.Id,  
            text: answer.Get("About"),
            replyMarkup: ink,
            parseMode: ParseMode.Markdown
        );
    }
}