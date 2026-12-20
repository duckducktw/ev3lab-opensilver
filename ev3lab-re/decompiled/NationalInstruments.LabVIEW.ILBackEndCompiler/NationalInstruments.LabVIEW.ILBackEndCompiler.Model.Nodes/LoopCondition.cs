namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class LoopCondition : Node
{
	internal bool IsStopIfTrue { get; private set; }

	internal LoopCondition(Diagram diagram, int id, bool isStopIfTrue)
		: base(diagram, id, "LoopCondition")
	{
		IsStopIfTrue = isStopIfTrue;
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		Compiled = true;
	}
}
