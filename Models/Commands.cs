using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Users;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

/*
Выполнение синхронизации ролей и подсказок команд пользователей.
В зависимости от того, какая роль у пользователя, такие команды бот и отобразит пользователю.

Для того чтобы, постоянно не обращаться к файлу с командами, программа во время инициализации переменной
проводит чтение файла, и с записью информации с файла в глобальную переменную.

В последующем, эта переменная используется для установки команд пользователям в зависимости от их уровня доступа.

Обязательно так же, стоит учитывать, что если определенного типа команд относящихся к какой либо группе команд, не будет в файле,
произойдёт ошибка. Заранее лучше позаботиться об инициализации команд для каждой группы.
*/

public class Commands {
    /*
    Поскольку Dictionary не может принять в качестве ключа перечисление Telegram.Bot.Types.Enums.ChatType,
    используется "копия" типов чата.
    */ 
    public enum TypeChat {
        Private,

        Group,

        Channel,

        Supergroup
    }

    // Объявление глобальных переменных.
    private readonly JsonSerializerOptions options = new JsonSerializerOptions {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    // Передача прав работы с ботом. 
    private readonly ITelegramBotClient botClient;

    // Инициализация списка прав, для последующей с ней работы. 
    private string fileName = @$"{Program.directoryInfo}\Data\command.json";

    public Dictionary<TypeChat, Dictionary<Access, List<BotCommand>>>? allCommands = new Dictionary<TypeChat, Dictionary<Access, List<BotCommand>>>{};

    // Инициализация класса, и глобальных переменных
    public Commands(ITelegramBotClient _botClient) {
        botClient = _botClient;

        Read();         // Предварительное чтение данных из файла.

        if(!allCommands.ContainsKey(TypeChat.Private)) {
            allCommands.Add(TypeChat.Private, new Dictionary<Access, List<BotCommand>> {});

            if(!allCommands[TypeChat.Private].ContainsKey(Access.Customer)) {
                allCommands[TypeChat.Private].Add(Access.Customer, new List<BotCommand> {
                    new BotCommand {
                        Command = "/start",
                        Description = "Начало общения!"
                    }, 
                    new BotCommand {
                        Command = "/groups",
                        Description = "Общие группы"
                    }
                });
            }     
        }

        if(!allCommands.ContainsKey(TypeChat.Group)) {
            allCommands.Add(TypeChat.Group, new Dictionary<Access, List<BotCommand>> {});

            if(!allCommands[TypeChat.Group].ContainsKey(Access.Customer)) {
                allCommands[TypeChat.Group].Add(Access.Customer, new List<BotCommand> {
                    new BotCommand {
                        Command = "/start",
                        Description = "Начало общения!"
                    } 
                });
            }     
        }

        Write();    // Запись данных в файл.
    }

    // Установка команд для пользователя по его ID. 
    public void Set(long userId, in ChatType chatType ,in Access access) {
        var parametrs = new BotCommandScopeChat {
            ChatId = userId
        };

        switch(chatType) {
            case ChatType.Private:
                botClient.SetMyCommands(
                    commands: allCommands[TypeChat.Private][access], 
                    scope: parametrs
                );
                break;
            case ChatType.Group:
                botClient.SetMyCommands(
                    commands: allCommands[TypeChat.Group][access], 
                    scope: parametrs
                );
                break;
            case ChatType.Channel:
                botClient.SetMyCommands(
                    commands: allCommands[TypeChat.Channel][access], 
                    scope: parametrs
                );
                break;
            case ChatType.Supergroup:
                botClient.SetMyCommands(
                    commands: allCommands[TypeChat.Supergroup][access], 
                    scope: parametrs
                );
                break;
        }
        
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
                        allCommands = JsonSerializer.Deserialize<Dictionary<TypeChat, Dictionary<Access, List<BotCommand>>>>(streamReader.ReadToEnd(), options);
                    }
                }
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }
}