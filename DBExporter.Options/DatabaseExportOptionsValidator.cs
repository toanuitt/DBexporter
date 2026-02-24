using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace DBExporter.Options
{
    public class DatabaseExportOptionsValidator : IDatabaseExportOptionsValidator
    {
        public void Validate(DatabaseExportOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (!(string.IsNullOrWhiteSpace(options.DatabaseOptions.SelectQuery) ^ string.IsNullOrWhiteSpace(options.DatabaseOptions.TableNames)))
            {
                throw new ArgumentException("Only SelectQuery or TableNames can be set");
            }
            
        }
        
        public static readonly DatabaseExportOptionsValidator Instance = new();
    }
}
