using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PostApp.Models;

namespace PostApp.Data
{
    public static class Database
    {
        private static string DB_FILE = "posts.json";

        public static List<Post> Load()
        {
            if (!File.Exists(DB_FILE))
                return new List<Post>();

            string json = File.ReadAllText(DB_FILE);
            return JsonSerializer.Deserialize<List<Post>>(json)
                   ?? new List<Post>();
        }

        public static void Save(List<Post> posts)
        {
            string json = JsonSerializer.Serialize(posts, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(DB_FILE, json);
        }
    }
}
