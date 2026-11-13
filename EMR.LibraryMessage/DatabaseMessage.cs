using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.LibraryMessage
{
    public class DatabaseMessage
    {
        // ConcurrentDictionary: nhiều luồng nền (email, Firebase, thông báo bệnh nhân ký...) cùng lấy message lần đầu.
        // Bản cũ gọi Dictionary.Add ngoài lock nên ném "An item with the same key has already been added" và trả message null.
        private static readonly ConcurrentDictionary<Message.LanguageEnum, ConcurrentDictionary<Message.Enum, Message>> dicMultiLanguage = new ConcurrentDictionary<Message.LanguageEnum, ConcurrentDictionary<Message.Enum, Message>>();

        public static Message Get(string languageName, Message.Enum enumBC)
        {
            Message.LanguageEnum languageEnum = Message.GetLanguageEnum(languageName);
            ConcurrentDictionary<Message.Enum, Message> dic = dicMultiLanguage.GetOrAdd(languageEnum, l => new ConcurrentDictionary<Message.Enum, Message>());
            return dic.GetOrAdd(enumBC, e => new Message(languageEnum, e));
        }
    }
}
