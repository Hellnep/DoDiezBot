using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using ConversationContext;

/*
Основной класс бота, содержащий запуск программы, создание и проверка нужных папок,
получение обновлений от бота, обработка сообщений пользователей, обработка консольных
команд.
*/
public class Program {
    public static DirectoryInfo directoryInfo = new DirectoryInfo(Directory.GetCurrentDirectory());

    public static Commands _botcommands;
    
    static async Task Main() {
        /*
        Проверка на наличие нужных папок.
        Если таковые не имеются, программа создаёт их.

        Также уточнение - поскольку полчуние субдерикторий не реализовано,
        реализацию получения доступа к папкам и файлом осуществлять дописанием пути:

        Пример: $"{Bot.directoryInfo}\Data\command.json";
        */ 
        try {
            if(!Directory.Exists(directoryInfo + "Configuration")) directoryInfo.CreateSubdirectory("Configuration");
            if(!Directory.Exists(directoryInfo + "Data")) directoryInfo.CreateSubdirectory("Data");
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }

        // Инициализация различных настроек, переменных хранящих данные.    Различные инициализации:
        using var cts = new CancellationTokenSource();
        var settings = new Settings.Get();                                  // Настроек бота.
        var botClient = new TelegramBotClient(settings.Token());            // Самого Бота.
        var staff = new Staff();                                            // Переменной хранящей администрацию и модерацию.
        var groups = new Groups.Group();
        var context = new ContextMessage();                                 // Контекст сообщений.
        var updateHandler = new UpdateHandler(botClient, context, staff, groups);   // Обработчик сообщений.
        
        // Инициализация клиента.
        var me = await botClient.GetMe();
        Console.WriteLine($"{DateTime.Now:T} SERVER: Бот {me.Username} успешно запущен.");

        /*
        Настройка получаемых типов сообщений, от сообщений до вступления в группу различных пользователей.

        Важное уточнение, добавляя сюда новый тип обработки, необходимо его настраивать выше в UpdateHandler.
        */
        var receiverOptions = new ReceiverOptions {
            AllowedUpdates = new[] {
                UpdateType.Message,
                UpdateType.CallbackQuery,
                UpdateType.MessageReaction,
                UpdateType.InlineQuery,
                UpdateType.ChatMember
            }
        };

        /*
        Асинхронный метод молучения данных из файла настройки, лежаший в корне приложения.
        Токен точно также может будет задавать как через файл настройки, так и если не будет токена,
        можно реализовать запрос токена через консоль.
        */
        await Task.WhenAll(     // Выполняем сразу две операции - здесь выполняем чтение команд с консоли.
            botClient.ReceiveAsync(
                updateHandler.HandleUpdateAsync,
                updateHandler.HandleErrorAsync,
                receiverOptions,
                cancellationToken: cts.Token
            ),
            botClient.SendMessage(  // Уведомление в личные сообщения о запуске бота.
                chatId: 1005077911,
                text: $"Бот запущен."
            ), 
            Task.Run(() => {    // Выполняем ввод команд с консоли.
                while(true) {
                    string console = Convert.ToString(Console.ReadLine());
                    
                    if(!string.IsNullOrEmpty(console) && console.StartsWith('/')) { // Если введенная строка начинается со слеша, то выполняем команды согласно контексту введенного сообщения.
                        /* 
                        Делис введенную строку на две составляющие: 
                        1. Команда пользователя
                        2. Атрибут

                        Атрибут может быть как имя пользователя, так и дополнительная надстрока.
                        */
                        string[] console_text = console.Split(' ', '\n');
                        
                        switch(console_text[0]){
                            case "/admin":
                                if(console_text.Length > 1) staff.Give(console_text[1], console_text[0].Split('/')[1]);
                                else Console.WriteLine($"{DateTime.Now:T} SERVER: Неверно введена команда. Введите следующим образом: /admin username");

                                break;
                            case "/moderator":
                                if(console_text.Length > 1) staff.Give(console_text[1], console_text[0].Split('/')[1]);
                                else Console.WriteLine($"{DateTime.Now:T} SERVER: Неверно введена команда. Введите следующим образом: /moderator username");

                                break;
                            case "/revoke":
                                if(console_text.Length > 1) staff.Revoke(console_text[1]);
                                else Console.WriteLine($"{DateTime.Now:T} SERVER: Неверно введена команда. Введите следующим образом: /revoke username");

                                break;
                            case "/update":
                                if(console_text.Length > 1) {
                                    switch(console_text[1]){
                                        case "command":
                                            _botcommands.Read();

                                            Console.WriteLine($"{DateTime.Now:T} SERVER: Данные команд обновлены.");

                                            break;
                                    }
                                } else Console.WriteLine($"{DateTime.Now:T} SERVER: Неверно выбраны данные для обновления!\nДля обновления доступны следующие данные:\n1. Команды пользователей - command");
            
                                break;
                            default: 
                                Console.WriteLine($"{DateTime.Now:T} SERVER: Команда не обнаружена");
                                break;
                        }
                    } else {
                        Console.WriteLine($"{DateTime.Now:T} SERVER: Команда не обнаружена");
                    }
                }
            })
        );
    }
}