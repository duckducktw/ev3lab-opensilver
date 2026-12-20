using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IViewStructure : IViewNode, IViewConnectable, IViewElement
{
	double InnerBorderThickness { get; set; }

	Thickness OuterBorderThickness { get; set; }

	IEnumerable<NestedDiagram> VisibleNestedDiagrams { get; }

	NestedDiagram PrimaryNestedDiagram { get; }

	IBorderNodeGuide GetGuide(BorderNode borderNode);
}
