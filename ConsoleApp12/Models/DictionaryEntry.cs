using System.Collections.Generic;
using System.Linq;

namespace DictionaryApp.Models
{
    public class DictionaryEntry
    {
        public string Word { get; set; } = string.Empty;
        public List<string> Translations { get; set; } = new List<string>();

        public override string ToString()
        {
            return $"{Word} -> {string.Join(", ", Translations)}";
        }
    }
}
