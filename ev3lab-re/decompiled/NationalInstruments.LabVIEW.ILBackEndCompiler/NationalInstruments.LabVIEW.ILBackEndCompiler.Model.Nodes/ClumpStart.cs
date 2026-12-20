using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class ClumpStart : Node
{
	private List<ClumpEnd> _upstreamClumpEndNodes;

	internal int NumberOfUpstreamClumps => _upstreamClumpEndNodes.Count;

	internal bool IsStartOfGlob { get; private set; }

	internal ReadOnlyCollection<ClumpEnd> UpstreamClumpEndNodes => _upstreamClumpEndNodes.AsReadOnly();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nodeid", Justification = "TODO")]
	public ClumpStart(Element parent, int nodeid)
		: base(parent, nodeid, "ClumpStart")
	{
		_upstreamClumpEndNodes = new List<ClumpEnd>();
		IsStartOfGlob = true;
	}

	public void ConnectClumpStartAndEnd(ClumpEnd clumpEnd)
	{
		AddUpstreamClumpEnd(clumpEnd);
		clumpEnd.AddDownstreamClumpStart(this);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ClumpEnd", Justification = "TODO")]
	internal void AddUpstreamClumpEnd(ClumpEnd clump)
	{
		LogicException.Assert(!_upstreamClumpEndNodes.Contains(clump), "Should not add the same ClumpEnd twice.");
		_upstreamClumpEndNodes.Add(clump);
		if (clump.ParentGlob == ParentGlob)
		{
			IsStartOfGlob = false;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WaitHandle", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("WaitForClump");
		foreach (ClumpEnd upstreamClumpEndNode in _upstreamClumpEndNodes)
		{
			if (upstreamClumpEndNode.ParentGlob != ParentGlob && ParentGlob.CallingClump != upstreamClumpEndNode)
			{
				LogicException.Assert(upstreamClumpEndNode.WaitHandle != null, "Trying to Wait on a clump that didn't think it needed a WaitHandle.");
				upstreamClumpEndNode.WaitHandle.LoadOnStack(generator);
				generator.EmitCall(method);
			}
		}
		Compiled = true;
	}
}
