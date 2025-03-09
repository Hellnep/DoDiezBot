using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

/*
Работа с базой данных пользователей. Данная база должна хранить минимум информации о пользователей.

Для работы с данными пользователями, инициализируется массив информации,
где данные хранятся в виде ключ - ID пользователя, значение - данные пользователей:
    - его никнейм
    - уровень доступа

Никнейм получается из присылаемых сообщений пользоввателем. Уровень доступа устанавливается всегда по
умолчанию. Уровень доступа можно изменить двумя способами:
    1) Перезаписать файл json, но данные обновятся только после перезагрузки
    2) Используя команду в командной строке

Перезаписывая уровень доступа пользовеля с помощью команды, уровень доступа меняется как в глобальной
переменной, так и в самом файле. А так же, меняется там, где была инициализирована переменная.
*/

namespace Users {
    // Список прав пользователей.
    public enum Access {
        Customer,
        Moderator,
        Administrator
    }

    public class AboutGroups {
        public string Title { get; set; }

        public ChatMemberStatus Status { get; set; }

        public bool Notification { get; set; }
    }

    // Данные записываемые как информация о пользователе. 
    public class About {
        public string? Nickname { get; set; }   // Имя пользователя.

        public bool Notification { get; set; }  // Уведомление пользователя.
        
        public Access Access { get; set; }      // Права пользователя, хранящиеся в виде цифр.

        public Dictionary<long, AboutGroups> Chats { get; set; }  // Группы пользователя.
    }

    // Класс функций.
    public class User {
        // Создание глобальных переменных.
        public Dictionary<long, About>? customers = new Dictionary<long, About>();

        public readonly Rights Set;     // Инициализация переменной с дополнительными функциями.

        private readonly JsonSerializerOptions options = new JsonSerializerOptions {       // Инициализация переменной, хранящей в себе настройки для json конвертации.
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // Ссылка на место хранения файла. 
        string fileName = @$"{Program.directoryInfo}\Data\users.json";

        // Вызов функции, для создания переменных. 
        public User() { Read(); }

        // Запись данных в файл.
        public void Write() {
            try {
                using(var fileWrite = File.Create(fileName)) {   // Записываем данные в файл.
                    string jsonSerializer = JsonSerializer.Serialize(customers, options);
                    byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                    fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }

        // Перезагрука функции записи, с дополнительными свойствами. 
        public void Write(long userId, string userName) {
            try {
                if(!customers.ContainsKey(userId)) 
                    customers.Add(
                        userId, 
                        new About { 
                            Nickname = userName, 
                            Access = Access.Customer,
                            Chats = new Dictionary<long, AboutGroups> {}
                        }
                    );

                using(var fileWrite = File.Create(fileName)) {   // Записываем данные в файл.
                    string jsonSerializer = JsonSerializer.Serialize(customers, options);
                    byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                    fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }

        // Перезагрука функции записи, с дополнительными свойствами. В данном случае, доп. свойства эта id чата группы.
        public void Write(long userId, string userName, ChatFullInfo chatFullInfo, ChatMember chatMember) {
            try {
                // Проверка на содержание пользователя в файле.
                if(!customers.ContainsKey(userId)) 
                    customers.Add(
                        userId,
                        new About {
                            Nickname = userName,
                            Access = Access.Customer,
                            Chats = new Dictionary<long, AboutGroups> { {
                                chatFullInfo.Id,
                                new AboutGroups {
                                        Title = chatFullInfo.Title,
                                        Status = chatMember.Status
                                    }
                                }
                            }
                        }
                    );
                else if(!customers[userId].Chats.ContainsKey(chatFullInfo.Id)) {
                    customers[userId].Chats.Add(
                        chatFullInfo.Id,
                        new AboutGroups {
                            Title = chatFullInfo.Title,
                            Status = chatMember.Status
                        }
                    );
                }

                using(var fileWrite = File.Create(fileName)) {   // Записываем данные в файл.
                    string jsonSerializer = JsonSerializer.Serialize(customers, options);
                    byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                    fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }

        // Чтение данных из файла, с последующим сохранением данных в глобальную переменную.
        public void Read() {
            try {
                if(!File.Exists(fileName)) {    // Если файл не найден - создаём его.
                    using(var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                        JsonSerializer.Serialize(fileStream, customers, options);               // Преобразуем данные с в формат json.
                    }
                } else {    // Читаем данные из файла.
                    using(var fileRead = File.OpenRead(fileName)) {
                        using(var streamReader = new StreamReader(fileRead)) {
                            customers = JsonSerializer.Deserialize<Dictionary<long, About>>(streamReader.ReadToEnd(), options);    // Преобразуем текст документа в переменные.
                        }
                    }
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }

        // Создаём под класс с методами, и передаём в него настройки а также переменные из родительского класса. Всё что меняется тут, меняется и в родительском классе.
        public class Rights : User {
            public void Administrator(string username) {    // Выдача прав администратора.
                try {
                    foreach(var customer in customers) {    // В массиве пользователей проверяем пользователя на соответствие имени, и если совпало - выдаём ему права.
                        if(customer.Value.Nickname == username && customer.Value.Access != Access.Administrator) customer.Value.Access = Access.Administrator;
                        Write();
                    }
                } catch(Exception ex) {
                    Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
                }
            }

            public void Moderator(string username) {    // Выдача прав модератора.
                try {
                    foreach(var customer in customers) {    // В массиве пользователей проверяем пользователя на соответствие имени, и если имя совпало - выдаём ему права.
                        if(customer.Value.Nickname == username && customer.Value.Access != Access.Moderator) 
                            customer.Value.Access = Access.Moderator;

                        Write();
                    }
                } catch(Exception ex) {
                    Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
                }
            }

            public void Revoke(string username) {   // Устанавливаем первоначальные права.
                try {
                    foreach(var customer in customers) {    // В массиве пользователей проверяем пользователя на соответствие имени, и согласно этому, выдаём ему права.
                        if(customer.Value.Nickname == username && customer.Value.Access != Access.Customer) 
                            customer.Value.Access = Access.Customer;

                        Write();
                    }
                } catch(Exception ex) {
                    Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
                }
            }
        }

        public class Chats : User {
            public Dictionary<long, AboutGroups> Groups(long userId) {
                foreach(var customer in customers) {
                    if(customer.Key == userId && customer.Value.Chats != null) return customer.Value.Chats;
                }

                return null;
            }

            public bool ChangeNotife(long userId, long chatId) {
                if(customers.ContainsKey(userId) && customers[userId].Chats.ContainsKey(chatId)) {
                    if(customers[userId].Chats[chatId].Status == ChatMemberStatus.Creator || customers[userId].Chats[chatId].Status == ChatMemberStatus.Administrator)
                        customers[userId].Chats[chatId].Notification = !customers[userId].Chats[chatId].Notification;

                        Write();
                } else
                    return customers[userId].Chats[chatId].Notification;

                return false;
            }
        }
    }
}