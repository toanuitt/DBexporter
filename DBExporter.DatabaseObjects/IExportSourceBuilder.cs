using System;
using System.Collections.Generic;
using System.Text;

namespace DBExporter.DatabaseObjects
{
    public interface IExportSourceBuilder
    {
        ExportSource Build(string selectQuery);
    }
}
