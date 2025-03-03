using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Groups {
    public class Description {
        public string Title { get; set; }

        public List<long> Users { get; set; }
    }
    
    public class Group() {
        private Dictionary<long, Description>? _groups = new Dictionary<long, Description>();

        private string fileName = @$"{Program.directoryInfo}\Data\groups.json";

        private readonly JsonSerializerOptions options = new JsonSerializerOptions {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        public void Write(in Message message) {
            try {
                if(message.Chat.Type == ChatType.Group && !_groups.ContainsKey(message.Chat.Id)) {
                    _groups.Add(
                        message.Chat.Id,
                        new Description {
                            Title = message.Chat.Title,
                            Users = new List<long> {
                                message.From.Id
                            }
                        }
                    );
                } else if(message.Chat.Type == ChatType.Group && _groups.ContainsKey(message.From.Id) && !_groups[message.Chat.Id].Users.Contains(message.From.Id)) {
                    _groups[message.From.Id].Users.Add(message.From.Id);
                }

                using(var fileWrite = File.OpenWrite(fileName)) {   // Записываем данные в файл.
                    string jsonSerializer = JsonSerializer.Serialize(_groups, options);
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
                        JsonSerializer.Serialize(fileStream, _groups, options);
                    }
                } else {
                    using(var fileRead = File.OpenRead(fileName)) {
                        using(var streamReader = new StreamReader(fileRead)) {
                            _groups = JsonSerializer.Deserialize<Dictionary<long, Description>>(streamReader.ReadToEnd(), options);
                        }
                    }
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }
    }

}