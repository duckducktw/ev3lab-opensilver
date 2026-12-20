using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public interface INestedDiagramFrame
{
	NestedDiagram Diagram { get; }

	void SetNewRect(Rect r);
}
