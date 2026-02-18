using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PeterO.Cbor;

class Program
{
    static int Main(string[] args)
    {
        string? inputFile = null;

        for (int i = 0; i < args.Length; i++)
        {
            if ((args[i] == "--input" || args[i] == "-i") && i + 1 < args.Length)
            {
                inputFile = args[i + 1];
                i++;
            }
        }

        if (inputFile == null)
        {
            Console.Error.WriteLine("Usage: decode-cbor --input <path-to-json-file>");
            Console.Error.WriteLine("       decode-cbor -i <path-to-json-file>");
            return 1;
        }

        if (!File.Exists(inputFile))
        {
            Console.Error.WriteLine($"Error: file not found: {inputFile}");
            return 1;
        }

        string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\"));
        string outputDir = Path.Combine(projectRoot, "decode");
        Directory.CreateDirectory(outputDir);

        string inputFileName = Path.GetFileNameWithoutExtension(inputFile);
        string outputFile = Path.Combine(outputDir, $"{inputFileName}_decode.json");

        Console.WriteLine($"Reading: {inputFile}");
        string jsonContent = File.ReadAllText(inputFile, Encoding.UTF8);

        if (!jsonContent.TrimStart().StartsWith("["))
        {
            jsonContent = "[" + jsonContent.TrimEnd().TrimEnd(',') + "]";
        }

        JArray records = JArray.Parse(jsonContent);
        Console.WriteLine($"Records found: {records.Count}");

        for (int i = 0; i < records.Count; i++)
        {
            var record = records[i] as JObject;
            if (record == null)
                continue;

            var rawDataBase64 = record["rawData"]?.ToString();
            if (string.IsNullOrEmpty(rawDataBase64))
            {
                Console.WriteLine($"Record {i + 1}: rawData is missing, skipping");
                continue;
            }

            byte[] bytes = Convert.FromBase64String(rawDataBase64);
            CBORObject cbor = CBORObject.DecodeFromBytes(bytes, new CBOREncodeOptions("resolvereferences=true"));

            string cborJson = cbor.ToJSONString();
            JToken decodedData = JToken.Parse(cborJson);

            record["rawData"] = decodedData;
            Console.WriteLine($"Record {i + 1}: decoded successfully");
        }

        string outputJson = records.ToString(Formatting.Indented);
        File.WriteAllText(outputFile, outputJson, Encoding.UTF8);
        Console.WriteLine($"\nOutput: {outputFile}");
        return 0;
    }
}
