using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class ClumpEnd : Node
{
	private List<ClumpStart> _downstreamClumpStartNodes;

	private static UnserializedDataContextField.LoadInitialValue _initializeWaitHandleDelegate = (ILGeneratorWrapper gen) =>
	{
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("AllocateWaitHandle");
		gen.EmitCall(method);
	};

	internal IStackObject WaitHandle { get; private set; }

	internal ReadOnlyCollection<ClumpStart> DownstreamClumpStartNodes => _downstreamClumpStartNodes.AsReadOnly();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nodeid", Justification = "TODO")]
	public ClumpEnd(Element parent, int nodeid)
		: base(parent, nodeid, "ClumpEnd")
	{
		_downstreamClumpStartNodes = new List<ClumpStart>();
	}

	public void ConnectClumpStartAndEnd(ClumpStart clumpStart)
	{
		AddDownstreamClumpStart(clumpStart);
		clumpStart.AddUpstreamClumpEnd(this);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ClumpStart", Justification = "TODO")]
	internal void AddDownstreamClumpStart(ClumpStart clump)
	{
		LogicException.Assert(!_downstreamClumpStartNodes.Contains(clump), "Should not add the same ClumpStart twice.");
		_downstreamClumpStartNodes.Add(clump);
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		foreach (ClumpStart downstreamClumpStartNode in _downstreamClumpStartNodes)
		{
			if (downstreamClumpStartNode.ParentGlob != ParentGlob && downstreamClumpStartNode.IsStartOfGlob && !downstreamClumpStartNode.ParentGlob.HasBeenInvoked())
			{
				downstreamClumpStartNode.ParentGlob.InvokeGlob(generator, this);
			}
		}
		if (WaitHandle != null)
		{
			MethodInfo method = typeof(ExecutionContextManager).GetMethod("SignalClump");
			WaitHandle.LoadOnStack(generator);
			generator.EmitCall(method);
		}
		Compiled = true;
	}

	internal override void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
		foreach (ClumpStart downstreamClumpStartNode in _downstreamClumpStartNodes)
		{
			if (downstreamClumpStartNode.ParentGlob != ParentGlob && downstreamClumpStartNode.NumberOfUpstreamClumps > 1)
			{
				WaitHandle = new UnserializedDataContextField(FindParentOfType<VirtualInstrument>(), "waithandle", BuiltinDataType.FromType(typeof(WaitHandle)), _initializeWaitHandleDelegate);
				break;
			}
		}
	}
}
