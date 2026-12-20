using System;
using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Envoys;

public delegate void PromptForStorageNameComplete(IEnumerable<FileStreamInfo> files, Exception errorInfo);
