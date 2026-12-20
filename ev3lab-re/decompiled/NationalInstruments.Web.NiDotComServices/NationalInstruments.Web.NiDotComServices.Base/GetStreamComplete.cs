using System;
using System.IO;

namespace NationalInstruments.Web.NiDotComServices.Base;

public delegate void GetStreamComplete(Stream stream, Exception exception);
