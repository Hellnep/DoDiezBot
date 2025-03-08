using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

/*
Модель данных, представляющих собой файл хранящий ключ-ответ сообщения.

Внутри файла будет храниться массив данных, которые будут представлены в виде ключ-значение,
где значения представляют собой ответы на различные сообщения пользователей.
*/

namespace Answer {
    public class Answer {
        private static Dictionary <string, string>? answer = new  Dictionary <string, string> ();

        string fileName = @$"{Program.directoryInfo}\Data\answer.json";

        private readonly JsonSerializerOptions options = new JsonSerializerOptions {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        public Answer() {
            Read();
            
            // Первоначальный набор строк для ответа.
            if(!answer.ContainsKey("Расскажи о себе")) answer.Add("Расскажи о себе", "Я бот помощник в ваших различных мелких задачах. У меня не так много функций которыми я могу похвастаться, но я постоянно совершенствуюсь. И скоро вы увидите что я, становлюсь всё лучше и лучше!");
            if(!answer.ContainsKey("About")) answer.Add("About", "Ссылка");
            if(!answer.ContainsKey("Groups")) answer.Add("Groups", "А вот и список твоих групп:");
            if(!answer.ContainsKey("Start")) answer.Add("Start", "Я бот созданный командой по разработке: *ДоДиезДев*. Давай же с чего нибудь да начнём же!\nЗадавай свой вопрос.");

            Write();
        } 
        private void Write() {
            try {
                using(var fileWrite = File.OpenWrite(fileName)) {
                    string jsonSerializer = JsonSerializer.Serialize(answer, options);
                    byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                    fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }

        private void Read() {
            try {
                if(!File.Exists(fileName)) {
                    using(var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                        JsonSerializer.Serialize(fileStream, answer, options);
                    }
                } else {
                    using(var fileRead = File.OpenRead(fileName)) {
                        using(var streamReader = new StreamReader(fileRead)) {
                            answer = JsonSerializer.Deserialize<Dictionary<string, string>>(streamReader.ReadToEnd(), options);
                        }
                    }
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }
        
        public string Get(string key) {
            if(answer.ContainsKey(key)) return answer[key];
            else return "Извините, но я не понимаю данный набор слов.";
        }
    }
}