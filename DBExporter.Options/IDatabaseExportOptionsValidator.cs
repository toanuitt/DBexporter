using System;
using System.Collections.Generic;
using System.Text;

namespace DBExporter.Options
{
    public interface IDatabaseExportOptionsValidator
    {
        void Validate(DatabaseExportOptions options);
    }
}
