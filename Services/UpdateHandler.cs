using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using ConversationContext;
using Telegram.Bot.Types.ReplyMarkups;
using System.Net;
using Telegram.Bot.Args;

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

    private ConversationContext.ConversationContext _context;

    // Инициализация переменных. 
    public UpdateHandler(ITelegramBotClient botClient, ConversationContext.ConversationContext context, Staff staff) {
        _botClient = botClient;
        _context = context;
        _staff = staff;
        _botcommands = new Commands(botClient);
    }

    /*
    Асинхронная функция обновления состояния различных параметров бота.
    Для большей гибкости, предполагается в будушем использовать перегрузки. 
    */
    private async Task CasheUpdateAsync(long userId, string? username, int messageId, string? messageText) {
        Customers.Customers _customer = new Customers.Customers();

        await Task.Run(() => {
            _botcommands.Set(userId, _staff.WhichAccess(userId));
            _customer.Write(userId, username);
            _context.PushContext(
                chatId: userId,
                new MessageInfo {
                    message = messageText,
                    id = messageId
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
                        CasheUpdateAsync(
                            userId: update.Message.From.Id,
                            username: update.Message.From.Username,
                            messageId: update.Message.Id,
                            messageText: update.Message.Text
                        )
                    );
                    break;
                case UpdateType.CallbackQuery:
                    await Task.WhenAll(
                        HandleCallbackQueryAsync(update.CallbackQuery),
                        CasheUpdateAsync(
                            userId: update.CallbackQuery.From.Id,
                            username: update.CallbackQuery.From.Username,
                            messageId: update.CallbackQuery.Message.Id,
                            messageText: update.CallbackQuery.Id
                        )
                    );
                    break;
                case UpdateType.MessageReaction:
                    await Task.WhenAll(
                        HandleMessageReactionAsync(update.MessageReaction),
                        CasheUpdateAsync(
                            userId: update.MessageReaction.User.Id,
                            username: update.MessageReaction.User.Username,
                            messageId: update.MessageReaction.MessageId,
                            messageText: null
                        )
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
                    _botClient.DeleteMessage(   // Удаление последнего сообщения.
                        chatId: callbackQuery.From.Id,
                        messageId: _context.PopMessageId(callbackQuery.From.Id)
                    ),
                    _botClient.AnswerCallbackQuery(
                        callbackQueryId: callbackQuery.Id
                    ),
                    about.HandleAboutCommandAsync(
                        id: callbackQuery.From.Id,
                        name: callbackQuery.From.Username
                    )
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
            if(!(message.Text.ToString() == _context.PeekMessageText(message.From.Id))) {
                await _botClient.SendMessage(
                    chatId: message.From.Id,
                    text: answer.Get(message.Text),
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