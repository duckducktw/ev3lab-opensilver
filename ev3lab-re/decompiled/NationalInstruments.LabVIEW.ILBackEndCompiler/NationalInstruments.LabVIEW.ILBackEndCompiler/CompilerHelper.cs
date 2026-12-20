using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class CompilerHelper
{
	private static readonly Dictionary<OpCode, OpCode> _signedToUnsignedOpCodeMap;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static CompilerHelper()
	{
		_signedToUnsignedOpCodeMap = new Dictionary<OpCode, OpCode>(26);
		FieldInfo[] fields = typeof(OpCodes).GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			int num = fieldInfo.Name.IndexOf("_Un", StringComparison.Ordinal);
			if (num >= 0)
			{
				string signedOpName = fieldInfo.Name.Remove(num, 3);
				FieldInfo fieldInfo2 = fields.FirstOrDefault((FieldInfo x) => x.Name.Equals(signedOpName));
				if ((object)fieldInfo2 != null)
				{
					OpCode key = (OpCode)fieldInfo2.GetValue(null);
					OpCode value = (OpCode)fieldInfo.GetValue(null);
					_signedToUnsignedOpCodeMap.Add(key, value);
				}
			}
		}
	}

	internal static IEnumerable<Node> FindRoots(Diagram diagram)
	{
		diagram.VerifyArgumentIsNotNull("diagram");
		List<Node> list = new List<Node>();
		foreach (Node node in diagram.Nodes)
		{
			if (node.InputTerminals.Count((Terminal terminal) => terminal.IsInputWired) == 0)
			{
				list.Add(node);
			}
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal static ILGeneratorWrapper CreateILGeneratorWrapper(ILGenerator generator, Element backEndModelElement)
	{
		while (!(backEndModelElement is Namespace))
		{
			backEndModelElement = backEndModelElement.Parent;
		}
		IXamlGenerator xamlGenerator = (backEndModelElement as Namespace).XamlGenerator;
		return CreateILGeneratorWrapper(generator, xamlGenerator);
	}

	internal static ILGeneratorWrapper CreateILGeneratorWrapper(ILGenerator generator, IXamlGenerator xamlGenerator)
	{
		return new ILGeneratorWrapper(generator, xamlGenerator);
	}

	internal static OpCode GetUnsignedOpCodeIfNeeded(this OpCode opcode, IDataType type)
	{
		if (type.IsUnsignedInteger() && _signedToUnsignedOpCodeMap.TryGetValue(opcode, out var value))
		{
			return value;
		}
		return opcode;
	}
}
