using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Customers;
using Telegram.Bot;
using Telegram.Bot.Types;

/*
Выполнение синхронизации ролей и подсказок команд пользователей.
В зависимости от того, какая роль у пользователя, такие команды бот и отобразит пользователю.

Для того чтобы, постоянно не обращаться к файлу с командами, программа во время инициализации переменной
проводит чтение файла, и с записью информации с файла в глобальную переменную.

В последующем, эта переменная используется для установки команд пользователям в зависимости от их уровня доступа.
*/

public class Commands {
    // Объявление глобальных переменных.
    private readonly JsonSerializerOptions options = new JsonSerializerOptions {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    // Передача прав работы с ботом. 
    private readonly ITelegramBotClient botClient;

    // Инициализация списка прав, для последующей с ней работы. 
    private string fileName = @$"{Program.directoryInfo}\Data\command.json";

    public Dictionary<Access, List<BotCommand>>? allCommands = new Dictionary<Access, List<BotCommand>>{};

    // Инициализация класса, и глобальных переменных
    public Commands(ITelegramBotClient _botClient) {
        botClient = _botClient;

        Read();         // Предварительное чтение данных из файла.

        if(!allCommands.ContainsKey(Access.Customer)) { // Если первоначальная команда не найдена, бот создаёт свою собственную.
            allCommands[Access.Customer] = new List<BotCommand> {
                new BotCommand{
                    Command = "/start",
                    Description = "Начало общения"
                }
            };

            Write();    // Запись данных в файл.
        }
    }

    // Установка команд для пользователя по его ID. 
    public void Set(long userId, Access access) {
        var parametrs = new BotCommandScopeChat {
            ChatId = userId
        };

        botClient.SetMyCommands(
            commands: allCommands[access], 
            scope: parametrs
        );
    }

    // Запись данных в файл.
    private void Write() {
        try {
            using(var fileWrite = File.OpenWrite(fileName)) {
                string jsonSerializer = JsonSerializer.Serialize(allCommands, options);
                byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }

    // Чтение данных из файла.
    public void Read() {
        try {
            if(!File.Exists(fileName)) {
                using(var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                    JsonSerializer.Serialize(fileStream, allCommands, options);
                }
            } else {
                using(var fileRead = File.OpenRead(fileName)) {
                    using(var streamReader = new StreamReader(fileRead)) {
                        allCommands = JsonSerializer.Deserialize<Dictionary<Access, List<BotCommand>>>(streamReader.ReadToEnd(), options);
                    }
                }
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }
}