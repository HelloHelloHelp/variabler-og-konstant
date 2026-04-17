using System;
using System.IO;
using System.Text.Json;

namespace variabler_og_konstant
{
    internal readonly struct PAR
    {
        public int PensionsAlder { get; }
        public class PensionsData
        {
            public Pensionsalder Pensionsalder { get; set; }
        }

        public class Pensionsalder
        {
            public int alder { get; set; }
        }
        private PAR(int pensionsAlder) => PensionsAlder = pensionsAlder;

        public static PAR LoadFromFile(string path = "PA.json")
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Pension file not found", path);

            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<PensionsData>(json, options);

            int pensionsalder = data?.Pensionsalder?.alder ?? 0;
            return new PAR(pensionsalder);
        }

        public static int PensionsAlderFromFile(string path = "PA.json") =>
            LoadFromFile(path).PensionsAlder;

        public override string ToString() => PensionsAlder.ToString();
    }
}