using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.Compiler;

public interface IAssignClumpsToGlobs
{
	void AssignClumpsToGlobs(IList<Clump> diagramClumps);
}
