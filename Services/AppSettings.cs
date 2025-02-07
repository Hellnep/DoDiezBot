using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Telegram.Bot.Types;

namespace _AppSettings{    
    public class Settings {
        class ArrayRoles {
            public _DataUsers.Permission Permission { get; set; }

            public List<BotCommand> Commands { get; set; }  
        }

        class Data {
            public string BotToken { get; set; }

            public string ApiUrl { get; set; }

            public List<ArrayRoles> Roles { get; set; }
        }

        string fileName = @"Q:\Programming\Project b0.1\Configuration\appsettings.json";

        // Функция проверки атрибутов AppSettings.json
        private Data Check(JsonSerializerOptions options) {
            try {
                // Конструкция данных получаемых чтением файла AppSettings.json
                Data data = Read(options);

                // Проверка на пустоту полученных данных.
                if(data.BotToken == null) {
                        Console.Write($"{DateTime.Now:T} SERVER: Токен бота отсутствует. Введите токен: ");

                        // Ввод данных в конструкцию.
                        data.BotToken = Convert.ToString(Console.ReadLine());
                }

                // Запись данных в файл с последующей передачи конструкции.
                using (var fileWrite = File.OpenWrite(fileName)) {
                    // Преобразовываем конструкцию обратно в JSON.
                    string jsonTemp = JsonSerializer.Serialize(data, options);
                    byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonTemp);

                    fileWrite.Write(jsonBytes, 0, jsonBytes.Length);

                    return data;
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");

                return Check(options);
            }
        }

        private Data Read(JsonSerializerOptions options) {
            Data? data = null;
            // Проверка на существование файла. В данном случае, если файла нету.
            if(!File.Exists(fileName)) {
                try {
                    // Создание примера загрузки для серилизации.
                    var jsonData = new Data {
                        BotToken = null,
                        ApiUrl = null,
                        Roles = new List<ArrayRoles>() {
                            new ArrayRoles {
                                Permission = _DataUsers.Permission.Client,
                                Commands = new List<BotCommand>() {
                                    new BotCommand() {
                                        Command = "/start",
                                        Description = "Начало чего-то нового!"
                                    }
                                }
                            }
                        }
                    };

                    // Создаём файл и записываем в него пустые примеры.
                    using (var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                        JsonSerializer.Serialize(fileStream, jsonData, options);

                        Console.WriteLine($"{DateTime.Now:T} SERVER: Создание настроек завершено успешно.");

                        return data;
                    }
                } catch(Exception ex) {
                    Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");

                    return null;
                }
            } else {    // Файл есть. Его необходимо считать.
                using (var fileRead = File.OpenRead(fileName)) {
                    using (var streamReader = new StreamReader(fileName)) {
                        string jsonTemp = streamReader.ReadToEnd();

                        data = JsonSerializer.Deserialize<Data>(jsonTemp);

                        return data;
                    }
                }
            }
        }

        // Функция на получение токена бота из AppSettings.
        public string GetToken() {
            // Общая функция для работы с Json настроек.
            var options = new JsonSerializerOptions { 
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };
            
            Data? data = Check(options);

            return data.BotToken;
        }

        // Функция на получение пунктов меню.
        public List<BotCommand> GetMenu(_DataUsers.Permission en) {
            var options = new JsonSerializerOptions { 
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            Data? datas = Check(options);

            for(int i = 0; i < datas.Roles.Count(); i++) {
                if(en == datas.Roles[i].Permission) return datas.Roles[i].Commands;
            }

            return datas.Roles[0].Commands;
        }
    }
}