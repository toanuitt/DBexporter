using DBExporter.DatabaseObjects;
using System;
using System.Collections.Generic;
using System.Text;


namespace DBExporter.DatabaseWriter.Abstractions
{
    public interface IDataWriter
    {
        void WriteData(ExportSource database, Stream stream);
    }
}
