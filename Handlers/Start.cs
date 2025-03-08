using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Enums;

public class Start {
    private ITelegramBotClient _botClient;

    public Start(in ITelegramBotClient botClient) {
        _botClient = botClient;
    }
    public async Task HandleStartCommand(Message message) {
        var ink = new InlineKeyboardMarkup(
            new[] {
                InlineKeyboardButton.WithCallbackData("О нас", "About")
            }
        );

        // Создание кнопок вместо экранной клавиатуры. 
        var rpk = new ReplyKeyboardMarkup {
            Keyboard = new[] {      // Строка кнопок.
                new[] {             // Ряд кнопок.
                    new KeyboardButton {
                        Text = "Расскажи о себе",
                    },
                    new KeyboardButton {
                        Text = "Кто тебя создал?"
                    }
                }
            },
            OneTimeKeyboard = true,
            ResizeKeyboard = true
        };
        
        // Отправка сообщений в обработку.
        await _botClient.SendMessage(
            chatId: message.Chat.Id, 
            text: $"Приветствую {message.From.FirstName}! {new Answer.Answer().Get("Start")}",
            replyMarkup: rpk,
            parseMode: ParseMode.Markdown  // Подключение стиль форматирования текста.
        );
    }
}