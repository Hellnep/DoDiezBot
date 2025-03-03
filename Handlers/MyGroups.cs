using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Groups;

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
        Users.Customers.Information customers = new Users.Customers.Information();

        var bLines = new List<InlineKeyboardButton[]>();    // Строка кнопок отслылающих к группе.
        var bRow = new List<InlineKeyboardButton>();        // Ряд кнопок, отсылающих к группе.

        var ink = new InlineKeyboardMarkup(bLines);         // Инициализация переменной для работы с кнопками под сообщением.

        try {
            foreach(var userGroup in customers.Groups(message.From.Id)) {   // Считываем массив айди групп пользователя.
                foreach(var allGroup in group.groups) {                     // Считываем массив айди групп в которых состоит сам бот.
                    if(allGroup.Key == userGroup) {                         // Сверяем айди пользоватя и бота на совпадение.                                     
                        bRow.Add(InlineKeyboardButton.WithCallbackData(allGroup.Value.Title, allGroup.Key.ToString()));     //Если совпало, добавляем айди массиву кнопок.

                        if(bRow.Count == 3 || allGroup.Key == customers.Groups(message.From.Id).Last()) {                   // Если кнопок равно трём или же, мы попали на последнею кнопку.
                            bLines.Add(bRow.ToArray());                  // Добавляем ряд кнопок в основной массив кнопок.
                            bRow = new List<InlineKeyboardButton>();     // Перезаписываем массив ряда кнопок.
                        }
                    }
                }
            }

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
}