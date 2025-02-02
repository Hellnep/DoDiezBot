using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.VisualBasic;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

// Работа с конфигурацией: appsettings.json
namespace TelegramBot {
    public class BotData {
        public string BotToken { get; set; }
        public string ApiUrl { get; set; }

        string fileName = @"Q:\Programming\Project b0.1\Configuration\appsettings.json";

        public BotData() {
            BotToken = "7851551531:AAHuQqg6bdQ7w9VCJFbMa4xOk48G9DxF-DI";
            ApiUrl = "https://api.telegram.org";

            CreateConfigFile();
        }

        private void CreateConfigFile() {
            if(!File.Exists(fileName)) {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(this, options);

                File.WriteAllText(fileName, json);
                Console.WriteLine("Config file created successfully.");
            } else {
                Console.WriteLine("Config file already exists.");
            }
        }
    }

    // Основной класс бота.
    public class Bot {
        private readonly ITelegramBotClient _botClient;

        private readonly ReceiverOptions _receiverOptions;

        public Bot(BotData config) {
            _botClient = new TelegramBotClient(config.BotToken);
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

                var commandHandler = new CommandHandler(_botClient);

                Console.WriteLine($"[FROM USER:{chatId} ({message.Chat.FirstName})] {text}");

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
            var botData = new BotData();

            /*Асинхронный метод молучения данных из файла настройки, лежаший в корне приложения.
            Токен точно также может будет задавать как через файл настройки, так и если не будет токена,
            можно реализовать запрос токена через консоль.
            */
            

            // Инициализация клиента.
            using var cts = new CancellationTokenSource();
            var botClient = new TelegramBotClient(botData.BotToken);
            var updateHandler = new UpdateHandler(botClient);
            
            var me = await botClient.GetMe();
            Console.WriteLine("Бот запущен ", me.FirstName);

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