/*
Создание переменной для сохранения ID сообщений присланных пользователем.

Работа с сообщениями происходит при инициализации глобальной переменой,
в которую производится запись по ключу - ID пользователя,
значений - ID сообщения и текст самого сообщения.
*/ 

namespace ConversationContext {
    // Для работы контекста, реализован список с сохраняемыми данными.
    public class MessageInfo {
        public string? message { get; set;}

        public int id { get; set; }
    }
    
    public class ConversationContext {
        private readonly Dictionary<long, Stack<MessageInfo>> messageId;

        // Инициализируем переменную.
        public ConversationContext() {
            messageId = new Dictionary<long, Stack<MessageInfo>>();
        }

        // Заталкиваем данные в переменную.
        public void PushContext(long chatId, MessageInfo data) {
            if(!messageId.ContainsKey(chatId)) messageId[chatId] = new Stack<MessageInfo>();

            messageId[chatId].Push(data);
        }

        // Получаем айди сообщения с последующим удалением. 
        public int PopMessageId(long chatId) {
            if(messageId.TryGetValue(chatId, out var Id) && Id.Count > 0) return Id.Pop().id;

            return 0;
        }
        
        // Получаем айди сообщения. 
        public int PeekMessageId(long chatId) {
            if(messageId.TryGetValue(chatId, out var Id) && Id.Count > 0) return Id.Peek().id;

            return 0;
        }

        // Получаем текст сообщения с последующим удалением. 
        public string PopMessageText(long chatId) {
            if(messageId.TryGetValue(chatId, out var Id) && Id.Count > 0) return Id.Pop().message;

            return null;
        }
        
        // Получаем текст сообщения. 
        public string PeekMessageText(long chatId) {
            if(messageId.TryGetValue(chatId, out var Id) && Id.Count > 0) return Id.Peek().message;

            return null;
        }
    }
}