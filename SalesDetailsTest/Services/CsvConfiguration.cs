using CsvHelper.Configuration;
using System.Globalization;

namespace SalesDetailsTest.Services
{
    internal class CsvConfiguration
    {
        private CultureInfo invariantCulture;

        public CsvConfiguration(CultureInfo invariantCulture)
        {
            this.invariantCulture = invariantCulture;
        }

        public bool HasHeaderRecordv { get; set; }
        public TrimOptions TrimOptions { get; set; }
        public object MissingFieldFound { get; set; }
        public object BadDataFound { get; set; }
    }
}