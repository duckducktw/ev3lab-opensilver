using System;
using System.IO;

namespace NationalInstruments.X3.Model;

public delegate void ExportComplete(bool success, Exception errorInfo, string fileNameIfSingleImageSoundFile, MemoryStream memoryStream);
