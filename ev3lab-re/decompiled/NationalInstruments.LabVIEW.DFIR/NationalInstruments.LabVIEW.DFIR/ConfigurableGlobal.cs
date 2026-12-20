using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public class ConfigurableGlobal : Node
{
	public const string DatalogGlobalStopCondition = "X3DatalogGlobalStopCondition";

	public const string DatalogLocalStopCondition = "X3DatalogLocalStopCondition";

	public const string DatalogAsynchronousTrigger = "X3DatalogAsynchTrigger";

	public const string DatalogMutexName = "X3DatalogMutex";

	public const string DatalogFileName = "X3DatalogFileName";

	public const string DatalogIICName = "X3DatalogIIC";

	public const string DatalogIICLoopStopCondition = "X3DatalogIICLoopStopCondition";

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Diagram _diagram;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ConfigurableGlobal _configurableGlobal;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private NodeCopyInfo _copyInfo;

	public string Identifier { get; set; }

	public override bool CausesRuntimeSideEffects => true;

	public override bool CausesVIInvariantSideEffects => true;

	public override bool ReliesOnRuntimeState => true;

	public override bool ReliesOnVIInvariantState => true;

	public override bool IsYielding => false;

	public ConfigurableGlobal(Diagram diagram, ConfigurableGlobal configurableGlobal, NodeCopyInfo copyInfo)
		: base(diagram, configurableGlobal, copyInfo)
	{
		_diagram = diagram;
		_configurableGlobal = configurableGlobal;
		_copyInfo = copyInfo;
		Identifier = configurableGlobal.Identifier;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public ConfigurableGlobal(Diagram diagram, string identifier, int numTerminals)
		: base(diagram)
	{
		_diagram = diagram;
		Identifier = identifier;
		for (int i = 0; i < numTerminals; i++)
		{
			CreateTerminal(Direction.Unknown);
		}
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ConfigurableGlobal((Diagram)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitConfigurableGlobal(this);
	}

	public static ConfigurableGlobal Create(Diagram diagram, string identifier, int terminalCount)
	{
		return new ConfigurableGlobal(diagram, identifier, terminalCount);
	}
}
