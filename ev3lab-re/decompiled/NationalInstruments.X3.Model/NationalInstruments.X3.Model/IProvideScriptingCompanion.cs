using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.X3.Model;

public interface IProvideScriptingCompanion
{
	VirtualInstrument ScriptingCompanion { get; }

	void EnsureScriptingCompanionExists();

	void ScriptCompanionVI();
}
