using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using ConversationContext;
using Telegram.Bot.Types.ReplyMarkups;
using Groups;

#pragma warning disable CS8602
#pragma warning disable CS8604

/*
Выполнение обработки сообщений, в зависимости от типа сообщения.

Каждое действие пользователя имеет различные характеристики, от сообщений в Type.Message,
до нажатия кнопок в Type.CallbackQuery.
*/
public class UpdateHandler {
    private static ITelegramBotClient _botClient;

    private readonly static Answer.Answer _answers = new Answer.Answer();

    public static Commands _botcommands;
    
    private readonly Staff _staff;

    private readonly Group _groups;

    private ContextMessage _context;

    // Инициализация переменных. 
    public UpdateHandler(ITelegramBotClient? botClient, ContextMessage? context, Staff staff, Group groups) {
        _botClient = botClient;

        _context = context;

        _staff = staff;

        _groups = groups;

        _botcommands = new Commands(botClient);
    }

    /*
    Асинхронная функция обновления состояния различных параметров бота.
    Для большей гибкости, предполагается в будушем использовать перегрузки. 
    */
    private async Task CasheUpdateAsync(Update update) {
        Users.User _customer = new Users.User();

        await Task.Run(() => {
            switch(update.Type) {
                case UpdateType.Message:
                    switch(update.Message.Chat.Type) {
                        case ChatType.Private:
                            _customer.Write(
                                update.Message.From.Id, 
                                update.Message.From.Username
                            );

                            _botcommands.Set(
                                update.Message.Chat.Id, 
                                update.Message.Chat.Type, 
                                _staff.WhichAccess(update.Message.From.Id)
                            );

                            break;
                        case ChatType.Group:
                            _customer.Write(
                                update.Message.From.Id, 
                                update.Message.From.Username,
                                _botClient.GetChat(update.Message.Chat.Id).Result, 
                                _botClient.GetChatMember(update.Message.Chat.Id, update.Message.From.Id).Result
                            );
                            
                            break;
                    }
                    _groups.Write(
                        _botClient.GetChat(update.Message.Chat.Id).Result, 
                        _botClient.GetChatMember(update.Message.Chat.Id, update.Message.From.Id).Result
                    );

                    break;

                case UpdateType.CallbackQuery:
                    switch(update.CallbackQuery.Message.Chat.Type) {
                        case ChatType.Private:
                            _customer.Write(
                                update.CallbackQuery.Message.Chat.Id, 
                                update.CallbackQuery.Message.Chat.Username
                            );

                            _botcommands.Set(
                                update.CallbackQuery.Message.Chat.Id, 
                                update.CallbackQuery.Message.Chat.Type, 
                                _staff.WhichAccess(update.CallbackQuery.Message.Chat.Id)
                            );

                            break;
                        case ChatType.Group:
                            _customer.Write(
                                update.CallbackQuery.Message.Chat.Id, 
                                update.CallbackQuery.Message.Chat.Username,
                                _botClient.GetChat(update.Message.Chat.Id).Result,
                                _botClient.GetChatMember(update.Message.Chat.Id, update.Message.From.Id).Result
                            );
                            
                            break;
                    }
                    _groups.Write(
                        _botClient.GetChat(update.Message.Chat.Id).Result, 
                        _botClient.GetChatMember(update.Message.Chat.Id, update.Message.From.Id).Result
                    );

                    break;
            }
        });
    }

    // Асинхронная обработка сообщений пользователей.
    public async Task HandleUpdateAsync(ITelegramBotClient botClient,Update update, CancellationToken cancellationToken) {
        try {
            switch(update.Type) {
                case UpdateType.Message:
                    await Task.WhenAll (
                        HandleMessageAsync(update.Message),
                        CasheUpdateAsync(update)
                    );
                    break;
                case UpdateType.CallbackQuery:
                    await Task.WhenAll(
                        HandleCallbackQueryAsync(update.CallbackQuery),
                        CasheUpdateAsync(update)
                    );
                    break;
                case UpdateType.MessageReaction:
                    await Task.WhenAll(
                        HandleMessageReactionAsync(update.MessageReaction),
                        CasheUpdateAsync(update)
                    );
                    break;
            }
        } catch (Exception ex) {
            await HandleErrorAsync(botClient, ex, cancellationToken);
        }
    }
    
    // Загатовка под реакции.
    private async Task HandleMessageReactionAsync(MessageReactionUpdated messageReaction) {
        
    }

    /*
    Обработка нажатий кнопок пользователем.
    */
    private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery) {
        try {
            switch(callbackQuery.Message.Chat.Type) {                                           // В зависимости с какого чата пришло сообщение, будет обрабатываться контекст.
                case ChatType.Private:
                    if(_context.PeekMessageText(callbackQuery.Message.Chat.Id) == "/groups") {  // Контекст работы с командой /groups
                        foreach(var group in new Users.User.Chats().Groups(callbackQuery.From.Id)) {                                  // Перебираем массив групп
                            if(group.Key.ToString() == callbackQuery.Data) {                    // Если группа совпала, с полученным сообщением
                                if(group.Value.Notification) {
                                    var ink = new ReplyKeyboardMarkup() {
                                        Keyboard = new[] {
                                            new[] {
                                                new KeyboardButton {
                                                    Text = "Отключи уведомления для группы"
                                                }
                                            },
                                            new[] {
                                                new KeyboardButton {
                                                    Text = "Отправь следующий текст"
                                                }
                                            }
                                        },
                                        OneTimeKeyboard = true,
                                        ResizeKeyboard = true
                                    };

                                    _context.PushContext(   // Сохраняем в контекст айди группы, для будущей с ней работы.
                                        chatId: callbackQuery.Message.Chat.Id,
                                        new MessageInfo {
                                            message = callbackQuery.Data,
                                            id = callbackQuery.Message.Id
                                        }
                                    );

                                    await _botClient.SendMessage(
                                        chatId: callbackQuery.Message.Chat.Id,
                                        text: $"Что именно вас интересует в *{group.Value.Title}*?",
                                        replyMarkup: ink,
                                        parseMode: ParseMode.Markdown
                                    );
                                } else {
                                    var ink = new ReplyKeyboardMarkup() {
                                        Keyboard = new[] {
                                            new[] {
                                                new KeyboardButton {
                                                    Text = "Включи уведомления для группы"
                                                }
                                            },
                                            new[] {
                                                new KeyboardButton {
                                                    Text = "Отправь следующий текст"
                                                }
                                            }
                                        },
                                        OneTimeKeyboard = true,
                                        ResizeKeyboard = true
                                    };
                                    
                                    _context.PushContext(   // Сохраняем в контекст айди группы, для будущей с ней работы.
                                        chatId: callbackQuery.Message.Chat.Id,
                                        new MessageInfo {
                                            message = callbackQuery.Data,
                                            id = callbackQuery.Message.Id
                                        }
                                    );

                                    await _botClient.SendMessage(
                                        chatId: callbackQuery.Message.Chat.Id,
                                        text: $"Что именно вас интересует в *{group.Value.Title}*?",
                                        replyMarkup: ink,
                                        parseMode: ParseMode.Markdown
                                    );
                                }
                            }
                        }
                    }
                    break;
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }

    /*
    Обработчик сообщений пользователя.

    В случае, когда сообщение начинается с косой черты /, программа запускается HandleCommand
    на проверку соответствия текстового сообщения с командой.

    В ином случае, идём сравнение текста с аналогичным в программе.

    Задача: реализовать проверку текста из сообщений, при помощи сравнения из спика, дабы избежать множественной
    писанины текста в коде программы.
    */  
    private async Task HandleMessageAsync(Message message) {
        var commandHandler = new CommandHandler(ref _botClient, ref message, _staff.WhichAccess(message.From.Id));

        if(message.Text.StartsWith("/")) {
            _context.PushContext(   // Для работы с контекстом, сохраняем команду в контекст.
                message.Chat.Id, 
                new MessageInfo {
                    message = message.Text,
                    id = message.Id
                }
            );
            
            await commandHandler.HandleCommand(message);
        } else {
            string? temp = null;

            // Присвоение контекстного сообщение не отсносящегося к командам.
            if(!_context.PeekMessageText(message.Chat.Id).StartsWith("/") && _context.PeekMessageText(message.Chat.Id) != null) temp = _context.PopMessageText(message.Chat.Id);

            // Обработка сообщений, диалог которых начался с определенной команды. 
            if(_context.PeekMessageText(message.Chat.Id).StartsWith("/") && _context.PeekMessageText(message.Chat.Id) != null) {
                switch(_context.PeekMessageText(message.Chat.Id)) {
                    case "/groups":
                        await new MyGroups(_botClient).HandleMyGroupsCommand(_groups, message, temp, _context);

                        break;
                    case "/start": 
                        await _botClient.SendMessage(
                            chatId: message.Chat.Id,
                            text: _answers.Get(message.Text),
                            replyMarkup: new ReplyKeyboardRemove(),
                            parseMode: ParseMode.Markdown
                        );

                        break;
                }
            } else {
                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "Тык",
                    replyMarkup: new ReplyKeyboardRemove(),
                    parseMode: ParseMode.Markdown
                );
            }
        }         
    }

    // Обработчик ошибок.
    public async Task HandleErrorAsync(ITelegramBotClient botClient,Exception exception, CancellationToken cancellationToken) {
        var ErrorMessage = exception switch {
            ApiRequestException apiRequestException
                => $"Telegram API Error:\n{apiRequestException.ErrorCode}\n{apiRequestException.Message}",

            _ => exception.ToString()
        };

        await Task.Run(() => { Console.WriteLine($"{DateTime.Now:T} SERVER: {ErrorMessage}"); });

        if(exception is ApiRequestException apiException && apiException.ErrorCode == 429) {
            await HandleRateLimiting(apiException);
        }
    }

    /*
    Проверяет на количество получаемых запросов.
    Если количество запросов превышено, то останавливает работу, и создаёт задержку в его работе, равную
    определенному интервалу. В ином случае, интервал устаналивается по умолчанию - 5 секунд.
    */ 
    private async Task HandleRateLimiting(ApiRequestException apiException) {
        if(apiException.Data.Contains("ResponseHeaders")) {
            var headers = apiException.Data["ResponseHeaders"] as Dictionary<string, string>;

            if(headers != null) {
                int retryAfter;
                if(int.TryParse(headers["Retry-After"], out retryAfter)) {
                    Console.WriteLine($"Rate limit hit. Retrying after {retryAfter} seconds");
                    await Task.Delay(TimeSpan.FromSeconds(retryAfter));
                } else {
                    Console.WriteLine("Rate limit hit. Retrying after default delay");
                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
            }
        }
    }
}