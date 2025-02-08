using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Telegram.Bot.Types;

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

        private Data Check(JsonSerializerOptions options) {
            // Массив будущих данных
            List<Data>? datas = new List<Data>{};
            List<Data>? currect = new List<Data>();

            // Проверка на присутствие файла.
            try {
                // В случае, если не находим указанный файл - создаём его, и добавляем только что написавшего пользователя. 
                if(!File.Exists(fileName)) {
                    // Добавляем в массив данные последнего написавшего пользователя.
                    currect.Add(new Data { 
                        ID = message.From.Id,
                        AboutUser = new About {
                            NickName = message.From.Username,
                            FirstName = message.From.FirstName,
                            Permission = Permission.Client
                        }
                    });
                    
                    // Создаём файл и записываем в него данные ранее написавшего пользователя.
                    using (var fileStream = new FileStream(fileName, FileMode.OpenOrCreate)) {
                        JsonSerializer.Serialize(fileStream, currect, options);
                        
                        return currect[0];
                    }
                } else {    // Иначе, просто считываем данные из файла в массив.
                    using (var fileRead = File.OpenRead(fileName)) {
                        using (var streamReader = new StreamReader(fileName)) {
                            string fileData = streamReader.ReadToEnd();

                            datas = JsonSerializer.Deserialize<List<Data>>(fileData);
                        }
                    }

                    // Проверяем на существование в базе данных, пользователя. Если пользователь отсутствует - добавляем. 
                    if(!ExistsUser(datas, message.From.Id)) {
                        datas.Add(new Data {
                            ID = message.From.Id,
                            AboutUser = new About {
                                NickName = message.From.Username,
                                FirstName = message.From.FirstName,
                                Permission = Permission.Client
                            }
                        });
                    } else {
                        foreach(Data data in datas) {   // Проверка на соответствие актуальных данных пользователя.
                            if(data.ID == message.From.Id) {
                                if(!(data.AboutUser.NickName == message.From.Username)) data.AboutUser.NickName = message.From.Username;
                                if(!(data.AboutUser.FirstName == message.From.FirstName)) data.AboutUser.FirstName = message.From.FirstName;
                            }
                        }
                    }
                    
                    // Запись изменений в документ. 
                    using (var fileWrite = File.OpenWrite(fileName)) {
                        string jsonTemp = JsonSerializer.Serialize(datas, options);
                        byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonTemp);

                        fileWrite.Write(jsonBytes, 0, jsonBytes.Length);
                    }

                    return datas.Find(x => x.ID == message.From.Id);
                }
            } catch(Exception ex) {
                Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
                return null;
            }
        }

        // Проверка на присутствие пользователя в массиве данных.
        private bool ExistsUser(List<Data> datas, long id) {
            foreach(Data data in datas) {
                if(data.ID == id) return true;
            }

            return false;
        }

        // Выполнение получение прав определенного пользователя.
        public async Task<Permission> GetPermission() {
            Permission permission = Permission.Client;
            
            var options = new JsonSerializerOptions {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            Data? datas = await Task.Run(() => Check(options));

            if(datas.ID == message.From.Id) {
                permission = datas.AboutUser.Permission;
            }

            return permission;
        }
    }
}