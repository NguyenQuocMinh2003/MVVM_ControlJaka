using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UI_Jaka.Teach
{
    public static class TeachFileService
    {
        private static string BaseDir =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TeachData");

        private static string GetPath(string name) =>
            Path.Combine(BaseDir, $"{name}.json");

        // ================= SAVE =================
        public static void Save(string programName, IEnumerable<TeachPoint> points)
        {
            Directory.CreateDirectory(BaseDir);

            string json = JsonSerializer.Serialize(points,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(GetPath(programName), json);
        }

        // ================= LOAD =================
        public static List<TeachPoint> Load(string programName)
        {
            string path = GetPath(programName);
            if (!File.Exists(path))
                return new List<TeachPoint>();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<TeachPoint>>(json)
                   ?? new List<TeachPoint>();
        }

        // ================= LIST PROGRAMS =================
        public static List<string> ListPrograms()
        {
            Directory.CreateDirectory(BaseDir);

            return Directory.GetFiles(BaseDir, "*.json")
                            .Select(f => Path.GetFileNameWithoutExtension(f))
                            .OrderBy(n => n)
                            .ToList();
        }

        // ================= DELETE =================
        public static void Delete(string programName)
        {
            string path = GetPath(programName);
            if (File.Exists(path))
                File.Delete(path);
        }
    }
    //{
    //    private static readonly string TeachDir =
    //        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TeachData");

    //    static TeachFileService()
    //    {
    //        Directory.CreateDirectory(TeachDir);
    //    }

    //    public static void Save(string fileName, IEnumerable<TeachPoint> points)
    //    {
    //        string path = Path.Combine(TeachDir, fileName + ".json");

    //        var opt = new JsonSerializerOptions
    //        {
    //            WriteIndented = true
    //        };

    //        string json = JsonSerializer.Serialize(points, opt);
    //        File.WriteAllText(path, json);
    //    }

    //    public static List<TeachPoint> Load(string fileName)
    //    {
    //        string path = Path.Combine(TeachDir, fileName + ".json");
    //        if (!File.Exists(path))
    //            throw new FileNotFoundException(path);

    //        string json = File.ReadAllText(path);
    //        return JsonSerializer.Deserialize<List<TeachPoint>>(json);
    //    }

    //    public static IEnumerable<string> ListFiles()
    //    {
    //        return Directory.GetFiles(TeachDir, "*.json")
    //                        .Select(f => Path.GetFileNameWithoutExtension(f));
    //    }
    //}
}
