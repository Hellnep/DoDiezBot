using System.ComponentModel;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Groups {
    public class Description {
        public string Title { get; set; }

        public bool NotificationUpdates { get; set; }

        public List<long> Users { get; set; }
    }
    
    public class Group {
        public Dictionary<long, Description>? groups = new Dictionary<long, Description>();

        private string fileName = @$"{Program.directoryInfo}\Data\groups.json";

        private readonly JsonSerializerOptions options = new JsonSerializerOptions {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        };

        public Group() { Read(); }

        public void Write() {
            try {
                using(var fileWrite = File.Create(fileName)) {   // Записываем данные в файл.
                    string jsonSerializer = JsonSerializer.Serialize(groups, options);
                    byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonSerializer);

                    fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                }
            } catch(Exception ex) { 
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }

        public void Write(Message message) {
            try {
                if(message.Chat.Type == ChatType.Group && !groups.ContainsKey(message.Chat.Id)) {
                    groups.Add(
                        message.Chat.Id,
                        new Description {
                            Title = message.Chat.Title,
                            NotificationUpdates = false,
                            Users = new List<long> {
                                message.From.Id
                            }
                        }
                    );
                } else if(message.Chat.Type == ChatType.Group && groups.ContainsKey(message.From.Id) && !groups[message.Chat.Id].Users.Contains(message.From.Id)) {
                    groups[message.From.Id].Users.Add(message.From.Id);
                }

                using(var fileWrite = File.OpenWrite(fileName)) {   // Записываем данные в файл.
                    string jsonSerializer = JsonSerializer.Serialize(groups, options);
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
                        JsonSerializer.Serialize(fileStream, groups, options);
                    }
                } else {
                    using(var fileRead = File.OpenRead(fileName)) {
                        using(var streamReader = new StreamReader(fileRead)) {
                            groups = JsonSerializer.Deserialize<Dictionary<long, Description>>(streamReader.ReadToEnd());
                        }
                    }
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }
    }

}