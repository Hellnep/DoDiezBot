using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

/*
Настройки пользователя, с возможностью будущей кастомизацией.

При включении программы, первым делом, программа проверяет наличие appsettings.
Если файл отсутствует, то создаёт его, и записывает переменные со значением null.

Если token имеет значение null, то программа спразу же спросит пользователя ввести токен.
Токен будет спрашиваться то тех пор, пока пользователь его не вернёт.
*/ 

public class Settings {
    // Инициализация переменной хранящей путь до файла.
    private readonly string fileName = @$"{Program.directoryInfo}\Configuration\appsettings.json";

    // Инициализация переменной хранящей настроки для сериализации в файл json.
    private readonly JsonSerializerOptions options;

    // Настройки, которые передаются в файл. 
    private class Parametrs {
        public string Token { get; set; }
        public string ApiUrl { get; set; } 
    }

    // Инициализация переменной.
    private Parametrs parametrs = new Parametrs();

    // Инициализация переменной с настройками.
    public Settings() {
        options = new JsonSerializerOptions { 
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        Read();
    }

    public void Write() {
        try {
            using(var fileWrite = File.OpenWrite(fileName)) {
                string jsonSerializer = JsonSerializer.Serialize(parametrs, options);
                byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }

    public void Read() {
        try {
            if(!File.Exists(fileName)) {
                using(var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                    JsonSerializer.Serialize(fileStream, parametrs, options);
                }
            } else {
                using(var fileRead = File.OpenRead(fileName)) {
                    using(var streamReader = new StreamReader(fileRead)) {
                        string tempParametrs = streamReader.ReadToEnd();

                        parametrs = JsonSerializer.Deserialize<Parametrs>(tempParametrs, options);
                    }
                }
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }

    public class Get : Settings {
        public string Token() {
            do {
                if(string.IsNullOrEmpty(parametrs.Token)) {
                    Console.WriteLine($"{DateTime.Now:T} SERVER: Введите токен бота -> ");

                    parametrs.Token = Convert.ToString(Console.ReadLine());
                    Write();
                } 

                return parametrs.Token;
            } while(string.IsNullOrEmpty(parametrs.Token));
        }
    }
}