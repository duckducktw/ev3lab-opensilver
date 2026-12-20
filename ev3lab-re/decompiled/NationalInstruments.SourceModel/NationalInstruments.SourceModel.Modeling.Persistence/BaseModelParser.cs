using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

public abstract class BaseModelParser : IModelParser
{
	private readonly List<WireDescription> _wireDescriptions = new List<WireDescription>();

	protected ModelParserResult Result { get; private set; }

	protected ModelParserOptions Options { get; private set; }

	public virtual void Initialize(object o, ModelParserOptions options)
	{
		Options = options;
		Result = new ModelParserResult();
		_wireDescriptions.Clear();
	}

	public abstract ModelParserResult Parse();

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "terminal", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "wireID", Justification = "TODO")]
	protected void PrepareWireableTerminal(string wireID, WireableTerminal terminal)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected void PrepareWire(Wire wire, List<WireDescriptionOperation> jointActions)
	{
		_wireDescriptions.Add(new WireDescription(wire, jointActions));
	}

	protected void FinishPreparations()
	{
		ConnectWires();
		SendParse();
		LayoutWires();
		SendLayoutWires();
	}

	protected virtual void FinishParse()
	{
		SendParseComplete();
		Result = null;
		_wireDescriptions.Clear();
	}

	private void SendParseComplete()
	{
		Result.RootElement.ForSelfAndEachDescendantOfType(null, (Content c) =>
		{
			c.ParseComplete(Options.SourceFileVersion);
		});
	}

	private void SendParse()
	{
		Result.RootElement.ForSelfAndEachDescendantOfType(null, (Content c) =>
		{
			c.ChangeState(ContentTransition.Parse);
		});
	}

	private void SendLayoutWires()
	{
		Result.RootElement.ForSelfAndEachDescendantOfType(null, (Content c) =>
		{
			c.ChangeState(ContentTransition.LayoutWires);
		});
	}

	private void ConnectWires()
	{
		foreach (WireDescription wireDescription in _wireDescriptions)
		{
			if (wireDescription.CanCreateContext)
			{
				IWireDescriptionContext context = wireDescription.CreateContext();
				if (wireDescription.VerifyAllTerminatingNodesExist(context))
				{
					wireDescription.ConnectWireWithoutLayout(context);
				}
			}
		}
	}

	private void LayoutWires()
	{
		foreach (WireDescription wireDescription in _wireDescriptions)
		{
			if (!LayoutWire(wireDescription))
			{
				Result.WireDescriptions.Add(wireDescription);
			}
		}
	}

	private bool LayoutWire(WireDescription wireDescription)
	{
		if (wireDescription.CanCreateContext)
		{
			IWireDescriptionContext wireDescriptionContext = wireDescription.CreateContext();
			if (wireDescription.VerifyAllTerminatingTerminalsValidlySized(wireDescriptionContext))
			{
				wireDescription.LayoutWireJoints(wireDescriptionContext);
				return true;
			}
			if (wireDescription.Operations.Count > 0 && (Options.BadWireHandling & ModelParserBadWireHandling.FixMissingTerminals) == ModelParserBadWireHandling.FixMissingTerminals)
			{
				return wireDescriptionContext.PatchUpBadWireWithJoints(wireDescription);
			}
		}
		return false;
	}
}
