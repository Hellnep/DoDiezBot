using _AppSettings;
using Telegram.Bot;

namespace _MenuButtom {
    public class SetBotMenu {
        private readonly ITelegramBotClient botClient;

        public void defaultMenu(ITelegramBotClient botClient) {
            var appSettings = new Settings();

            botClient.SetMyCommands(
                appSettings.GetMenu()
            );
        }
    }
}