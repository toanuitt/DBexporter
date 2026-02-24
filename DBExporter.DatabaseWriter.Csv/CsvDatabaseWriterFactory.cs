using DBExporter.DatabaseWriter.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBExporter.DatabaseWriter.Csv
{
    public class CsvDatabaseWriterFactory : IDataWriterFactory
    {
        public CsvDatabaseWriterFactory()
        {
        }

        public IDataWriter GetDataWriter()
        {
            return new CsvDataWriter();
        }
    }
}
