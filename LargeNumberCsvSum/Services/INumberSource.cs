using System.Collections.Generic;

namespace LargeNumberCsvSum.Services
{
    public interface INumberSource
    {
        IEnumerable<string> ReadNumbers();
    }
}
