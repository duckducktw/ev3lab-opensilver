using System;
using System.IO;

namespace NationalInstruments.SourceModel.Envoys;

public delegate void OpenStreamComplete(Stream stream, Exception errorInfo);
