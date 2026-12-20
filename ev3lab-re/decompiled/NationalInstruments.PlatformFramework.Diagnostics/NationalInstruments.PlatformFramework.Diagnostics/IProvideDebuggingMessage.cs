using System.IO;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public interface IProvideDebuggingMessage
{
	void Log(Stream source);
}
