using Customers;

/*
Функция чтения пользователей из файла с определенными параметрами, и хранение их в глобальной переменной.

Данная функция осуществляет чтение customers.json, и отбор пользователей осуществляется по заданным
критериям. В данном случае, пользователи отбирается по значению Enum в Customers, хранящий в себе статусы
пользователей.

В случае, когда пользователь имеет нужное перечисление, программа записывает его ID в глобальную переменную Staff
дабы, в любом месте программы, без чтения файла можно было получить ответ о том, является ли запрашиваемый пользователь
клиентом, модератором или администратором.

Так же, класс Staff предоставляет возможность записывать новых пользователей в переменную или же, удалять их. Запись или удаление
осуществляется так же и с записью в файле, что позволяет поддерживать актуальное состояние информации о доступе пользователя.
*/ 
public class Staff {
    private Dictionary<Access, List<long>> Staffs { get; set; } = new Dictionary<Access, List<long>>();

    public Staff() { Set(); }

    public void Set() {  
        Customers.Customers users = new Customers.Customers();

        foreach(var user in users.customers) {
            if(!Staffs.ContainsKey(Access.Administrator)) 
                if(user.Value.Access == Access.Administrator) Staffs.Add(Access.Administrator, new List<long> { user.Key });
            else if (user.Value.Access == Access.Administrator) Staffs[Access.Administrator].Add(user.Key);

            if(!Staffs.ContainsKey(Access.Moderator)) 
                if(user.Value.Access == Access.Moderator) Staffs.Add(Access.Moderator, new List<long> { user.Key });
            else if (user.Value.Access == Access.Moderator) Staffs[Access.Moderator].Add(user.Key);
        }
    }

    // Проверка пользователя на нахождение в одном из списков пользователей. 
    public Access WhichAccess(long userId) {
        if(Staffs.ContainsKey(Access.Administrator) && Staffs[Access.Administrator].Contains(userId)) return Access.Administrator;
        if(Staffs.ContainsKey(Access.Moderator) && Staffs[Access.Moderator].Contains(userId)) return Access.Moderator; 

        return Access.Customer;
    }

    // Проверка на существование данного пользователя в списке пользователей. 
    private bool Check(ref Customers.Customers.Rights datas, ref string username) {
        foreach(var data in datas.customers) {
            if(data.Value.Nickname == username) return true;
        }

        return false;
    }

    // Согласно введённой команде, выдаём нужный уровень доступа. 
    public void Give(string username, string access) {
        // Инициализация переменной для получения данных из файла с последующей записью данных.
        Customers.Customers.Rights set = new Customers.Customers.Rights();

        // Проверяем команду на соответствие одной из ниже. 
        try {
            switch(access) {
                case "admin":
                    if(Check(ref set, ref username)) {
                        // Осуществляет проверку на существование конкретного списка. Если список отсутствует - создаёт его.
                        if(!Staffs.ContainsKey(Access.Administrator)) Staffs.Add(Access.Administrator, new List<long> {});
                        
                        foreach(var user in set.customers) {
                            if(user.Value.Nickname == username && !Staffs[Access.Administrator].Contains(user.Key)) {
                                Staffs[Access.Administrator].Add(user.Key);

                                set.Administrator(user.Value.Nickname);

                                Console.WriteLine($"{DateTime.Now:T} SERVER: Пользователю {username} присвоен уровень доступа {access}");

                                break;
                            } else if(user.Value.Nickname == username && user.Value.Access == Access.Administrator) {   // Если пользователь уже обладает данным уровнем прав, выводим сообщение.
                                Console.WriteLine($"{DateTime.Now:T} SERVER: Пользователь {username} уже обладает данным уровнем доступа");

                                break;
                            }
                        } 
                    } else {
                        Console.WriteLine($"{DateTime.Now:T} SERVER: Данный пользователь не найден.");
                    }
                    

                    break;
                case "moderator":
                    if(Check(ref set, ref username)) {
                        // Осуществляет проверку на существование конкретного списка. Если список отсутствует - создаёт его.
                        if(!Staffs.ContainsKey(Access.Moderator)) Staffs.Add(Access.Moderator, new List<long> {});

                        foreach (var user in set.customers) {
                            if(user.Value.Nickname == username && !Staffs[Access.Moderator].Contains(user.Key)) {
                                Staffs[Access.Moderator].Add(user.Key);

                                set.Moderator(user.Value.Nickname);

                                Console.WriteLine($"{DateTime.Now:T} SERVER: Пользователю {username} выданы права {access}");

                                break;
                            } else if(user.Value.Nickname == username && user.Value.Access == Access.Moderator) {       // Если пользователь уже обладает данным уровнем прав, выводим сообщение.
                                Console.WriteLine($"{DateTime.Now:T} SERVER: Пользователь {username} уже обладает данным уровнем доступа");

                                break;
                            }
                        }
                    } else {
                        Console.WriteLine($"{DateTime.Now:T} SERVER: Данный пользователь не найден.");
                    }
                    
                    break;
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }

    // Отнимает права у пользователей.
    public void Revoke(string username) {
        // Инициализация переменной для получения данных из файла с последующей записью данных.
        Customers.Customers.Rights set = new Customers.Customers.Rights();

        // Проверка на соответствие пользователя списку. В случае, если пользователь обладает определенным уровнем доступа - ставит ему первоначальный доступ.
        try {
            foreach (var user in set.customers) { // Проверяем каждого пользователя на соответствие username.
                if(user.Value.Nickname == username) {   // Если имя пользователя совпадает и уровень доступа не такой какой необходим, то выполняем дальнейший код.
                    if(Staffs.ContainsKey(Access.Administrator) && Staffs[Access.Administrator].Contains(user.Key)) {
                        Staffs[Access.Administrator].Remove(user.Key);

                        set.Revoke(user.Value.Nickname);
                    } else if(Staffs.ContainsKey(Access.Moderator) && Staffs[Access.Moderator].Contains(user.Key)) {
                        Staffs[Access.Moderator].Remove(user.Key);

                        set.Revoke(user.Value.Nickname);
                    }
                    Console.WriteLine($"{DateTime.Now:T} SERVER: Пользователю {username} присвоен стандартный уровень доступа");
                } else if(user.Value.Nickname == username && user.Value.Access == Access.Customer) {                // Если пользователь уже обладает данным уровнем прав, выводим сообщение.
                    Console.WriteLine($"{DateTime.Now:T} SERVER: Пользователь {username} уже обладает данным уровнем доступа");
                }
            }
        } catch(Exception ex) {
            Console.WriteLine($"{DateTime.Now:T} SERVER: {ex.Message}");
        }
    }
}