using DictionaryApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DictionaryApp.Services
{
    public class DictionaryService
    {
        private List<DictionaryEntry> _entries = new List<DictionaryEntry>();
        private string _filePath = "";

        public void CreateDictionary(string name)
        {
            _filePath = $"{name}.txt";
            if (!File.Exists(_filePath))
                File.Create(_filePath).Close();

            Load();
        }

        public void AddWord(string word, string translation)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == word);

            if (entry == null)
            {
                entry = new DictionaryEntry { Word = word };
                _entries.Add(entry);
            }

            if (!entry.Translations.Contains(translation))
                entry.Translations.Add(translation);

            Save();
        }

        public void ReplaceWord(string oldWord, string newWord)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == oldWord);
            if (entry != null)
                entry.Word = newWord;

            Save();
        }

        public void ReplaceTranslation(string word, string oldTr, string newTr)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == word);
            if (entry != null && entry.Translations.Contains(oldTr))
            {
                entry.Translations.Remove(oldTr);
                entry.Translations.Add(newTr);
            }

            Save();
        }

        public void DeleteWord(string word)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == word);
            if (entry != null)
                _entries.Remove(entry);

            Save();
        }

        public void DeleteTranslation(string word, string translation)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == word);

            if (entry != null && entry.Translations.Count > 1)
            {
                entry.Translations.Remove(translation);
                Save();
            }
            else
            {
                Console.WriteLine("Cannot delete last translation!");
            }
        }

        public void FindWord(string word)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == word);

            if (entry != null)
                Console.WriteLine(entry);
            else
                Console.WriteLine("Word not found");
        }

        public void ExportWord(string word)
        {
            var entry = _entries.FirstOrDefault(e => e.Word == word);

            if (entry != null)
            {
                File.WriteAllText($"{word}_export.txt", entry.ToString());
                Console.WriteLine("Exported!");
            }
        }

        private void Save()
        {
            File.WriteAllLines(_filePath,
                _entries.Select(e => $"{e.Word}|{string.Join(",", e.Translations)}"));
        }

        private void Load()
        {
            _entries.Clear();

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                var parts = line.Split('|');

                if (parts.Length == 2)
                {
                    _entries.Add(new DictionaryEntry
                    {
                        Word = parts[0],
                        Translations = parts[1].Split(',').ToList()
                    });
                }
            }
        }
    }
}
