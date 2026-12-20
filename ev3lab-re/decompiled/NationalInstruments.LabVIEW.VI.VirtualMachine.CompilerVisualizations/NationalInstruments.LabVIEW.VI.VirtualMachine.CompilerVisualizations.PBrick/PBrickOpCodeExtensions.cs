using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public static class PBrickOpCodeExtensions
{
	private static Dictionary<PBrickOpCode, ArgType[]> _opCodeArgDescriptions;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static PBrickOpCodeExtensions()
	{
		_opCodeArgDescriptions = new Dictionary<PBrickOpCode, ArgType[]>();
		List<PBrickOpCode> list = new List<PBrickOpCode>();
		FieldInfo[] fields = typeof(PBrickOpCode).GetFields(BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			list.Add((PBrickOpCode)Enum.Parse(typeof(PBrickOpCode), fieldInfo.Name, ignoreCase: false));
		}
		FieldInfo[] fields2 = typeof(PBrickOpCode).GetFields();
		for (int j = 0; j < list.Count; j++)
		{
			PBrickArgumentListDescription[] array = (PBrickArgumentListDescription[])fields2[j + 1].GetCustomAttributes(typeof(PBrickArgumentListDescription), inherit: false);
			if (array.GetLength(0) > 0)
			{
				_opCodeArgDescriptions.Add(list[j], array[0].ArgTypes);
			}
		}
	}

	public static ArgType[] GetArgTypes(this PBrickOpCode opCode)
	{
		return _opCodeArgDescriptions[opCode];
	}
}
