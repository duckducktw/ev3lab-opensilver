using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class FlatSequenceDiagram : NestedDiagram
{
	public override bool Resizable => true;

	public override bool ShouldDiagramWidthResizeMoveElement => FlatSequence.NestedDiagrams[0] == this;

	public FlatSequence FlatSequence
	{
		get
		{
			if (Parent is FlatSequence)
			{
				return (FlatSequence)Parent;
			}
			return null;
		}
	}

	public FlatSequenceDiagram()
	{
		Width = 140.0;
	}

	protected override void OnDeleting()
	{
		List<BorderNode> list = (from t in Structure.BorderNodes.SelectMany((BorderNode b) => b.BorderNodeTerminals)
			where t.Diagram == this
			select t.BorderNode).ToList();
		foreach (BorderNode item in list)
		{
			item.Delete();
		}
		base.OnDeleting();
	}
}
