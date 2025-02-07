using _DataUsers;
using _AppSettings;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace _MenuButtom {
    public class SetBotMenu {
        private readonly ITelegramBotClient botClient;

        public void defaultMenu(ITelegramBotClient botClient, Message message) {
            var appSettings = new Settings();
            var options = new BotCommandScopeChat {
                ChatId = message.From.Id
            };

            var permission = new Users(message);

            botClient.SetMyCommands(
                appSettings.GetMenu(permission.GetPermission()),
                options
            );        
        }
    }
}