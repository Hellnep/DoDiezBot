using _DataUsers;
using _AppSettings;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

// Установка пользовательского меню команд, согласно роли пользователя.
namespace _MenuButtom {
    public class SetBotMenu {
        private readonly ITelegramBotClient botClient;

        public async Task defaultMenu(ITelegramBotClient botClient, Message message) {
            // Переменная хранящая настройки для SetMyCommands.
            var options = new BotCommandScopeChat {
                ChatId = message.From.Id
            };

            // Инициализируем методы.
            var appSettings = new Settings();
            var users = new Users(message);

            // Получив права пользователя, устанавливаем описание согласно его правам доступа.
            await botClient.SetMyCommands(
                appSettings.GetMenu(users.GetPermission().Result),
                options
            );        
        }
    }
}