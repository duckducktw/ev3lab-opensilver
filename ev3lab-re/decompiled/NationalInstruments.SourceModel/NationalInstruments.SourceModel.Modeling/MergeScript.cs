using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeScript : Element
{
	public override IMessageGroupScope MessageScope => null;

	public override IModel Model => null;

	public override SourceFile File => null;

	public override ITransactionManager TransactionManager => null;

	public override ITransactionRecruiter TransactionRecruiter => NullRecruiter.Current;

	public override IRuleRegistrar RuleRegistrar => null;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<MergeGroup> MergeGroups { get; private set; }

	public Dictionary<string, string> MergeData { get; private set; }

	public MergeScript()
	{
		MergeGroups = new List<MergeGroup>();
		MergeData = new Dictionary<string, string>();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitMergeScript(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	internal override ITransactionRecruiter ReleaseUnattachedRecruiter()
	{
		return null;
	}

	public MergeGroup MatchingMergeGroup(Element startingMergeElement)
	{
		return MergeGroups.FirstOrDefault((MergeGroup group) => group.MatchStartingLocation.Matches(startingMergeElement).Contains(startingMergeElement));
	}

	public static MergeScript FromString(string xml, ICompositionHost host)
	{
		SourceFileParser sourceFileParser = host.CreateInstance<SourceFileParser>();
		using MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		sourceFileParser.Initialize(memoryStream);
		return sourceFileParser.ParseMergeScript();
	}
}
