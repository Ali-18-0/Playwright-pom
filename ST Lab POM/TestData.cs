// Student ID: FA23-BSCS-0084
using Newtonsoft.Json.Linq;

namespace ST_Lab_POM
{
    // Reads data.json from the build output folder (no hard-coded user path),
    // so the project runs on any PC.
    public static class TestData
    {
        private static readonly JObject _data = JObject.Parse(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "data.json")));

        public static string Get(string key) =>
            _data[key]?.ToString() ?? throw new KeyNotFoundException($"'{key}' not found in data.json");
    }
}
