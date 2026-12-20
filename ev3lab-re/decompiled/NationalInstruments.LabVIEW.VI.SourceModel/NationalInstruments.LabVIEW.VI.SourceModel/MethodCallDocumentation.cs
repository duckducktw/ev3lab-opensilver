using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MethodCallDocumentation : Documentation
{
	private MethodCall _node;

	public override string Name => _node.Target.Leaf;

	public MethodCallDocumentation(MethodCall node)
		: base(node)
	{
		_node = node;
	}
}
