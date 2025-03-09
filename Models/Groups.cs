using System.ComponentModel;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Groups {
    public class DescriptionUsers {
        public string FirstName { get; set; }

        public ChatMemberStatus Status { get; set; }
    }

    public class DescriptionGroup {
        public string Title { get; set; }

        public string Description { get; set; }

        public Dictionary<long, DescriptionUsers> Users { get; set;}
    }
    
    public class Group {
        public Dictionary<long, DescriptionGroup>? groups = new Dictionary<long, DescriptionGroup>();

        private string fileName = @$"{Program.directoryInfo}\Data\groups.json";

        private readonly JsonSerializerOptions options = new JsonSerializerOptions {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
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

        public void Write(ChatFullInfo chatFullInfo, ChatMember chatMember) {
            try {
                if(chatFullInfo.Type == ChatType.Group && !groups.ContainsKey(chatFullInfo.Id)) { 
                    groups.Add(
                        chatFullInfo.Id,
                        new DescriptionGroup {
                            Title = chatFullInfo.Title,
                            Description = chatFullInfo.Description,
                            Users = new Dictionary<long, DescriptionUsers> { {
                                chatMember.User.Id,
                                new DescriptionUsers {
                                        FirstName = chatMember.User.FirstName,
                                        Status = chatMember.Status
                                    }
                                }
                            }
                        }
                    );
                } else if(!groups[chatFullInfo.Id].Users.ContainsKey(chatMember.User.Id)) {
                    groups[chatFullInfo.Id].Users.Add(
                        chatMember.User.Id,
                        new DescriptionUsers {
                            FirstName = chatMember.User.FirstName,
                            Status = chatMember.Status
                        }
                    );
                }

                using(var fileWrite = File.Create(fileName)) {   // Записываем данные в файл.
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
                            groups = JsonSerializer.Deserialize<Dictionary<long, DescriptionGroup>>(streamReader.ReadToEnd());
                        }
                    }
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
            }
        }
    }

}