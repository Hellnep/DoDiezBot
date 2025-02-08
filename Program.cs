using System.Runtime.CompilerServices;
using _DataUsers;
using _MenuButtom;
using Microsoft.VisualBasic;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

// Работа с конфигурацией: appsettings.json
namespace TelegramBot {
    // Для работы контекста, реализован список с сохраняемыми данными.
    public class ConversationContext {
        public class dataContext {
            public string? text { get; set;}

            public int id { get; set; }
        }
        private readonly Dictionary<long, Stack<dataContext>> _idMessages;

        // Инициализируем переменную.
        public ConversationContext() {
            _idMessages = new Dictionary<long, Stack<dataContext>>();
        }

        // Заталкиваем данные в переменную.
        public void PushContext(long chatId, dataContext data) {
            if(!_idMessages.ContainsKey(chatId)) _idMessages[chatId] = new Stack<dataContext>();

            _idMessages[chatId].Push(data);
        }

        // Получаем айди сообщения с последующим удалением. 
        public int PopIdMessage(long chatId) {
            if(_idMessages.TryGetValue(chatId, out var Id) && Id.Count > 0) return Id.Pop().id;

            return 0;
        }
        
        // Получаем айди сообщения. 
        public int PeekIdMessage(long chatId) {
            if(_idMessages.TryGetValue(chatId, out var Id) && Id.Count > 0) return Id.Peek().id;

            return 0;
        }
    }

    // Основной класс бота.
    public class Bot {
        private readonly ITelegramBotClient _botClient;

        private readonly ReceiverOptions _receiverOptions;

        public Bot(_AppSettings.Settings config) {
            _botClient = new TelegramBotClient(config.GetToken());
            _receiverOptions = new ReceiverOptions();
        }

        // Обработка сообщений.
        public class UpdateHandler {
            private readonly ITelegramBotClient _botClient;

            private ConversationContext _context;

            public UpdateHandler(ITelegramBotClient botClient, ConversationContext context) {
                _botClient = botClient;
                _context = context;
            }

            public async Task HandleUpdateAsync(ITelegramBotClient botClient,Update update, CancellationToken cancellationToken) {
                // Место под обработку сообщений.
                try {
                    switch(update.Type) {
                        case UpdateType.Message:
                            // Создание временной переменной для отправки данных в "контекст".
                            var getData = new ConversationContext.dataContext() {
                                text = update.Message.Text,
                                id = update.Message.MessageId
                            };
                            
                            _context.PushContext(
                                chatId: update.Message.From.Id,
                                data: getData
                            );

                            await HandleMessageAsync(update.Message);
                            break;
                        case UpdateType.CallbackQuery:
                            await HandleCallbackQueryAsync(update.CallbackQuery);
                            break;
                    }
                } catch (Exception ex) {
                    await HandleErrorAsync(botClient, ex, cancellationToken);
                }
            }

            private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery) {
                var aboutBot = new AboutBot(_botClient);
                
                Console.WriteLine($"{DateTime.Now:T} {callbackQuery.From.Username} PRESS BUTTOM {callbackQuery.Data}");

                switch(callbackQuery.Data) {
                    case "About":
                        // Удаление последнего сообщения.
                        await _botClient.DeleteMessage(
                            chatId: callbackQuery.From.Id,
                            messageId: _context.PopIdMessage(callbackQuery.From.Id)
                        );

                        await aboutBot.HandleAboutCommandAsync(callbackQuery);
                        break;
                }
            }

            private async Task HandleMessageAsync(Message message) {
                var commandHandler = new CommandHandler(_botClient, message);
                var setBotMenu = new SetBotMenu();

                await setBotMenu.defaultMenu(_botClient, message);
                
                Console.WriteLine($"{DateTime.Now:T} FROM {message.From.Username}: {message.Text}");

                if(message.Text.StartsWith("/")) {
                    await commandHandler.HandleCommand(message);
                    return;
                } else { // Эхо бот
                    await _botClient.SendMessage( 
                        chatId: message.From.Id,
                        text: $"Я не понимаю данный набор слов."
                    );
                }
            }

            public async Task HandleErrorAsync(ITelegramBotClient botClient,Exception exception, CancellationToken cancellationToken) {
                var ErrorMessage = exception switch {
                    ApiRequestException apiRequestException
                        => $"Telegram API Error:\n{apiRequestException.ErrorCode}\n{apiRequestException.Message}",

                    _ => exception.ToString()
                };

                await Task.Run(() => { Console.WriteLine($"{DateTime.Now:T} SERVER: {ErrorMessage}"); });

                // if(exception is ApiRequestException apiException && apiException.ErrorCode == 429) {
                //       await HandleRareLimiting(apiException);
                // }
            }
        }

        static async Task Main() {
            /*Во многих статьях не указывается это. 
            Есть такая проблемма, что везде нужно использовать .GetMeAsync
            Но с какой то версией, этот метод убрали. Теперь только .GetMe
            */
            var appSettings = new _AppSettings.Settings();
            var context = new ConversationContext();

            /*Асинхронный метод молучения данных из файла настройки, лежаший в корне приложения.
            Токен точно также может будет задавать как через файл настройки, так и если не будет токена,
            можно реализовать запрос токена через консоль.
            */
            

            // Инициализация клиента.
            using var cts = new CancellationTokenSource();
            var botClient = new TelegramBotClient(appSettings.GetToken());
            var updateHandler = new UpdateHandler(botClient, context);
            var menuButtom = new SetBotMenu();

            var me = await botClient.GetMe();
            Console.WriteLine($"{DateTime.Now:T} SERVER: Бот {me.Username} успешно запущен.");

            // Настройка обработчиков сообщений.
            var receiverOptions = new ReceiverOptions {
                AllowedUpdates = new[] {
                    UpdateType.Message,
                    UpdateType.CallbackQuery,
                    UpdateType.InlineQuery
                }
            };

            // Приём обновлений.
            await botClient.ReceiveAsync(
                updateHandler.HandleUpdateAsync,
                updateHandler.HandleErrorAsync,
                receiverOptions,
                cancellationToken: cts.Token
            );
        }
    }
}