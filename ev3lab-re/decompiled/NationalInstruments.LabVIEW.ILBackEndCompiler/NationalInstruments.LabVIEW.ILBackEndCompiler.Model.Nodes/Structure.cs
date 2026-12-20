using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "This is a good name in this case")]
public abstract class Structure : Node
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Diagram> Diagrams { get; private set; }

	internal List<BorderNode> BorderNodes { get; private set; }

	internal virtual bool DiagramShouldGenerateMethod => true;

	protected Structure(Element parent, int id, string name)
		: base(parent, id, name)
	{
		Diagrams = new List<Diagram>(1);
		BorderNodes = new List<BorderNode>();
		AddDiagram();
		if (ParentGlob != null)
		{
			Name = ParentGlob.Parent.Name + "_" + name;
		}
	}

	public void AddDiagram()
	{
		Diagram item = new Diagram(this);
		Diagrams.Add(item);
	}

	internal void AddBorderNode(BorderNode node)
	{
		BorderNodes.Add(node);
	}

	internal override void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
		foreach (Diagram diagram in Diagrams)
		{
			diagram.CompileTypes();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Subdiagram", Justification = "TODO")]
	protected void GenerateCallToSubdiagramMethod(ILGeneratorWrapper generator, IMethodInfo method)
	{
		generator.EmitMethodCall(method, null, Terminals.Cast<IStackObject>(), loadDataContext: true);
	}
}
