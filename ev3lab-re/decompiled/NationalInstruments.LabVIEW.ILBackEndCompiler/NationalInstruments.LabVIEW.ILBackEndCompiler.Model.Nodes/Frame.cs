using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class Frame : Structure
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nodeid", Justification = "TODO")]
	public Frame(Element parent, int nodeid)
		: base(parent, nodeid, "Frame")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(Diagrams.Count == 1);
		Diagram diagram = Diagrams[0];
		foreach (BorderNode borderNode in BorderNodes)
		{
			borderNode.Initialize(diagram);
			borderNode.CompileAtBeginningOfDiagram(diagram);
		}
		diagram.Compile();
		foreach (BorderNode borderNode2 in BorderNodes)
		{
			borderNode2.CompileAtEndOfDiagram(diagram);
			borderNode2.Finish(diagram);
		}
		if (diagram.ShouldGenerateMethod)
		{
			diagram.ILGenerator.Emit(OpCodes.Ret);
			GenerateCallToSubdiagramMethod(generator, diagram.MethodBuilder);
		}
		Compiled = true;
	}

	internal override void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
		LogicException.Assert(Diagrams.Count == 1);
		Diagram diagram = Diagrams[0];
		diagram.DefineMethod(typeBuilderInfo, isSubDiagram: true, MethodAttributes.Private);
		base.CompileTypes(typeBuilderInfo);
	}
}
