using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Groups;
using ConversationContext;

/*
Команда, отображающая список групп, в которых состоит И бот, И пользователь.
*/
public class MyGroups {
    private ITelegramBotClient _botClient;

    private Group group = new Group();                  // Получение списка групп.
    
    public  MyGroups(in ITelegramBotClient botClient) { // Инициализация функции.
        _botClient = botClient;
    }

    public async Task HandleMyGroupsCommand(Message message) {
        Users.User.Chats customers = new Users.User.Chats();

        var bLines = new List<InlineKeyboardButton[]>();    // Строка кнопок отслылающих к группе.
        var bRow = new List<InlineKeyboardButton>();        // Ряд кнопок, отсылающих к группе.

        try {
            foreach(var userGroup in customers.Groups(message.Chat.Id)) {   // Считываем массив айди групп пользователя.
                foreach(var allGroup in group.groups) {                     // Считываем массив айди групп в которых состоит сам бот.
                    if(allGroup.Key == userGroup.Key) {                         // Сверяем айди пользоватя и бота на совпадение.                                     
                        bRow.Add(InlineKeyboardButton.WithCallbackData(allGroup.Value.Title, allGroup.Key.ToString()));     //Если совпало, добавляем айди массиву кнопок.

                        if(bRow.Count == 3 || allGroup.Key == customers.Groups(message.From.Id).Keys.Last()) {                   // Если кнопок равно трём или же, мы попали на последнею кнопку.
                            bLines.Add(bRow.ToArray());                  // Добавляем ряд кнопок в основной массив кнопок.
                            bRow = new List<InlineKeyboardButton>();     // Перезаписываем массив ряда кнопок.
                        }
                    }
                }
            }

            var ink = new InlineKeyboardMarkup(bLines);         // Инициализация переменной для работы с кнопками под сообщением.
            
            // Отправляем соответствующие сообщение пользователю.
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: new Answer.Answer().Get("Groups"),
                replyMarkup: ink,
                parseMode: ParseMode.Markdown
            );
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }

    public async Task HandleMyGroupsCommand(Group groups, Message message, string contextText, ContextMessage context) {
        switch(message.Text) {
            case "Включи уведомления для группы":
                new Users.User.Chats().ChangeNotife(
                    userId: message.From.Id,
                    chatId: Convert.ToInt64(contextText)
                );

                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "Уведомления включены",
                    replyMarkup: new ReplyKeyboardRemove()
                );

                break;
            case "Отключи уведомления для группы":
                new Users.User.Chats().ChangeNotife(
                    userId: message.From.Id,
                    chatId: Convert.ToInt64(contextText)
                );

                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "Уведомления отключены",
                    replyMarkup: new ReplyKeyboardRemove()
                );

                break;
            case "Отправь следующий текст":
                context.PushContext(
                    message.Chat.Id,
                    new MessageInfo {
                        message = contextText,
                        id = message.Id
                    }
                );

                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "Введите текст для отправки",
                    replyMarkup: new ReplyKeyboardRemove()
                );

                break;
            default:
                await Task.WhenAll(
                    _botClient.SendMessage(
                        chatId: contextText,
                        text: $"{message.Text}\n\n{message.Chat.Username}",
                        replyMarkup: new ReplyKeyboardRemove()
                    ),
                    _botClient.SendMessage(
                        chatId: message.Chat.Id,
                        text: "Сообщение доставлено",
                        replyMarkup: new ReplyKeyboardRemove()
                    )
                );
                break;
        }
    }
}