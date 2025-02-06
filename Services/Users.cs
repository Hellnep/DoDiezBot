using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Telegram.Bot;
using Telegram.Bot.Types;

#pragma warning disable CS8618  // Разыменование вероятной пустой ссылки.

namespace _DataUsers {
    public enum Permission { 
        Client,
        Admin
    }

    public class About {
        public string NickName { get; set; }

        public string FirstName { get; set; }

        public Permission Permission { get; set; }
    }

    public class Data {
        public long ID { get; set; }

        public About AboutUser{ get; set; }

    }

    public class Users(Message message) {

        string fileName = @"Q:\Programming\Project b0.1\Data\Users.json";

        private async Task Write(JsonSerializerOptions options) {
            // Массив будущих данных
            List<Data>? datas = new List<Data>{};
            List<Data>? currect = new List<Data>();

            // Проверка на присутствие файла.
            await Task.Run(() => {
                try {
                    // Добавляем в массив данные последнего написавшего пользователя.
                    currect.Add(new Data { 
                        ID = message.From.Id,
                        AboutUser = new About {
                            NickName = "@" + message.From.Username,
                            FirstName = message.From.FirstName,
                            Permission = Permission.Client
                        }
                    });

                    // В случае, если не находим указанный файл - создаём его, и добавляем только что написавшего пользователя. 
                    if(!File.Exists(fileName)) {
                        using (var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                            JsonSerializer.Serialize(fileStream, currect, options);
                        }
                    } else {    // Иначе, просто считываем данные из файла в массив.
                        using (var fileRead = File.OpenRead(fileName)) {
                            using (var streamReader = new StreamReader(fileName)) {
                                string fileData = streamReader.ReadToEnd();

                                datas = JsonSerializer.Deserialize<List<Data>>(fileData);
                            }
                        }

                        if(!ExistsUser(datas, message.From.Id)) {
                            datas.Add(new Data {
                                ID = message.From.Id,
                                AboutUser = new About {
                                    NickName = "@" + message.From.Username,
                                    FirstName = message.From.FirstName,
                                    Permission = Permission.Client
                                }
                            });
                        }
                        

                        using (var fileWrite = File.OpenWrite(fileName)) {
                            string jsonTemp = JsonSerializer.Serialize(datas, options);
                            byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonTemp);

                            fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                        }
                    }
                } catch(Exception ex) {
                        Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
                }
            });
        }

        // Проверка на присутствие пользователя в массиве данных.
        private bool ExistsUser(List<Data> datas, long id) {
            foreach(Data data in datas) {
                if(data.ID == id) return true;
            }

            return false;
        }

        public async Task GetPermission() {
            var options = new JsonSerializerOptions {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            await Write(options);
        }
    }
}