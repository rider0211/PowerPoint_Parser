using System.Collections.Generic;
using System.IO;

namespace LargeNumberCsvSum.Services
{
    public class CsvNumberSource : INumberSource
    {
        private readonly string _filePath;

        public CsvNumberSource(string filePath)
        {
            _filePath = filePath;
        }

        public IEnumerable<string> ReadNumbers()
        {
            using (var reader = new StreamReader(_filePath))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Return raw line — cleaning happens in LargeNumberSummer
                    yield return line;
                }
            }
        }
    }
}
