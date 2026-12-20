using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IScriptSupport
{
	void InitScriptEngine(IFrontPanelRunTimeSupport support);

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Keep interface simple")]
	object CompileScript(string expression, out string errorMessage);

	string ExecuteScript(string expression);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "TODO")]
	string ParseUnhandledException(Exception e, string expression);
}
