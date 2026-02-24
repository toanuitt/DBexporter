using System;
using System.Collections.Generic;
using System.Text;

namespace DBExporter.DatabaseWriter.Abstractions
{
    public interface IDataWriterFactory
    {
        IDataWriter GetDataWriter();
    }
}
