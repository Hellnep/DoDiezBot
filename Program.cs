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

            public UpdateHandler(ITelegramBotClient botClient) {
                _botClient = botClient;
            }

            public async Task HandleUpdateAsync(ITelegramBotClient botClient,Update update, CancellationToken cancellationToken) {
                if(update.Message is not { } message) return;
                
                // Место под обработку сообщений.
                try {
                    switch(update.Type) {
                        case UpdateType.Message:
                            await HandleMessageAsync(update.Message);
                            break;
                    }
                } catch (Exception ex) {
                    await HandleErrorAsync(botClient, ex, cancellationToken);
                }
            }

            private async Task HandleMessageAsync(Message message) {
                var text = message.Text;
                var chatId = message.Chat.Id;

                var commandHandler = new CommandHandler(_botClient, message);
                var permissionUsers = new Users(message);

                permissionUsers.GetPermission();
                
                Console.WriteLine($"{DateTime.Now:T} FROM {message.From.Username}: {text}");

                if(text.StartsWith("/")) {
                    await commandHandler.HandleCommand(message);
                    return;
                } else { // Эхо бот
                    await _botClient.SendMessage( 
                        chatId: chatId,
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

                // await LogError(ErrorMessage);

                // if(exception is ApiRequestException apiException && apiException.ErrorCode == 429) {
                //     await HandleRareLimiting(apiException);
                // }
            }
        }

        static async Task Main() {
            /*Во многих статьях не указывается это. 
            Есть такая проблемма, что везде нужно использовать .GetMeAsync
            Но с какой то версией, этот метод убрали. Теперь только .GetMe
            */
            var appSettings = new _AppSettings.Settings();

            /*Асинхронный метод молучения данных из файла настройки, лежаший в корне приложения.
            Токен точно также может будет задавать как через файл настройки, так и если не будет токена,
            можно реализовать запрос токена через консоль.
            */
            

            // Инициализация клиента.
            using var cts = new CancellationTokenSource();
            var botClient = new TelegramBotClient(appSettings.GetToken());
            var updateHandler = new UpdateHandler(botClient);
            var menuButtom = new SetBotMenu();

            menuButtom.defaultMenu(botClient);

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