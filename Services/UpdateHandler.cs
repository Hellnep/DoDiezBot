using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using ConversationContext;
using Telegram.Bot.Types.ReplyMarkups;
using Groups;

/*
Выполнение обработки сообщений, в зависимости от типа сообщения.

Каждое действие пользователя имеет различные характеристики, от сообщений в Type.Message,
до нажатия кнопок в Type.CallbackQuery.
*/
public class UpdateHandler {
    private static ITelegramBotClient _botClient;

    private readonly static Answer.Answer answer = new Answer.Answer();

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
        Users.Customers _customer = new Users.Customers();

        await Task.Run(() => {
            _botcommands.Set(update.Message.Chat.Id, update.Message.Chat.Type, _staff.WhichAccess(update.Message.From.Id));

            switch(update.Message.Chat.Type) {
                case ChatType.Private:
                    _customer.Write(update.Message.From.Id, update.Message.From.Username);

                    break;
                case ChatType.Group:
                    _customer.Write(update.Message.From.Id, update.Message.From.Username, update.Message.Chat.Id);
                    
                    break;
            }
            _groups.Write(update.Message);
            _context.PushContext(
                chatId: update.Message.From.Id,
                new MessageInfo {
                    message = update.Message.Text,
                    id = update.Message.Id
                }
            );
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
    При создании кнопок, необходимо указывать как сам текст в кнопке, так и *кодовое* слово.

    Нажатие кнопки пользователем, отправляет кодовое слово программе и выполняет определенное действие.
    */
    private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery) {
        var about = new About(ref _botClient);

        switch(callbackQuery.Data) {
            case "About":
                // Обработка получения нажатия на кнопку. 
                await Task.WhenAll(
                    /*
                    Обработка в многопотоке функционала.
                    */                      
                );
                break;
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
        var commandHandler = new CommandHandler(ref _botClient,ref message, _staff.WhichAccess(message.From.Id));
        var rpk = new ReplyKeyboardRemove();

        if(message.Text.StartsWith("/")) {
            await commandHandler.HandleCommand(message);
            return;
        } else {
            if(message.Text.ToString() == _context.PeekMessageText(message.From.Id)) {
                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: answer.Get(message.Text),
                    parseMode: ParseMode.Markdown
                );
            } else {
                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "Не понимаю, о чём вы",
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