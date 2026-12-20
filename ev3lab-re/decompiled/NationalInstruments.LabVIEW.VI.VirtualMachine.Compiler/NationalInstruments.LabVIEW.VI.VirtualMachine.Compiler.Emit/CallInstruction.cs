using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class CallInstruction : Instruction
{
	private ViBuilder _vi;

	private List<Parameter> _arguments;

	public List<Parameter> Arguments => _arguments;

	public ViBuilder VI => _vi;

	public int ReentrantIndex { get; private set; }

	internal CallInstruction(ViBuilder vi, List<Parameter> arguments)
		: base("Call")
	{
		_vi = vi;
		_arguments = arguments;
		if (vi.IsReentrant)
		{
			ReentrantIndex = vi.AddReentrantCaller();
		}
		else
		{
			ReentrantIndex = 0;
		}
	}

	public override object[] GetArgs()
	{
		return _arguments.ToArray();
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		List<Parameter> list = new List<Parameter>();
		foreach (Parameter argument in _arguments)
		{
			DataBuilder db = (copyMap.ContainsKey(argument.DataBuilder) ? ((DataBuilder)copyMap[argument.DataBuilder]) : argument.DataBuilder);
			list.Add(new Parameter(db, argument.DataBuilder.BuilderType, argument.ConnectorIndex, argument.IsInput, argument.IsOutput));
		}
		return new CallInstruction(_vi, list);
	}

	public void Update(ViBuilder vi)
	{
		_vi = vi;
	}
}
