using System;

namespace NationalInstruments.Web.NiDotComServices;

public delegate void ServiceComplete<T>(T result, Exception error);
