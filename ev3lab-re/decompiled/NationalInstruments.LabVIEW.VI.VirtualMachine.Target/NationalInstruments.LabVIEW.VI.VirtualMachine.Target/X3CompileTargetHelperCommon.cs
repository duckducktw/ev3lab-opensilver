using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "TODO")]
internal class X3CompileTargetHelperCommon
{
	public static List<string> InlineNameList = new List<string> { "LoopIndex.vix", "MathAdvanced.vix", "MotorReadyWait.vix", "WireFit.vix", "CommentBlock.vix" };

	public static List<Tuple<string, IDataType>> MailboxNames;

	public static List<string> LoopInterruptNames;

	public static string TopLevelVIName;

	public static NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument SourceVI;

	public static Dictionary<string, SymbolInfo> AllocatorDictionaryToSymbolOffsetDictionary(AllocatorDictionary AllocDict)
	{
		Dictionary<string, SymbolInfo> dictionary = new Dictionary<string, SymbolInfo>();
		foreach (KeyValuePair<object, DataBuilder> item in AllocDict)
		{
			string text = null;
			string comment = string.Empty;
			byte[] defaultValue = null;
			if (item.Key is string)
			{
				text = item.Key as string;
				comment = ((!text.StartsWith("EHBegin") && !text.StartsWith("EHEnd")) ? "compiler constant" : "ExHighlightCounter");
			}
			else if (item.Key is NationalInstruments.LabVIEW.DFIR.Terminal)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal terminal = (NationalInstruments.LabVIEW.DFIR.Terminal)item.Key;
				SparseAttributeToken<int> orCreateNamedSparseAttributeToken = terminal.ParentNode.VI.GetOrCreateNamedSparseAttributeToken<int>("X3SourceTerminalIndex");
				if (terminal.ParentNode is Constant constant)
				{
					switch (constant.DataType.TypeCode)
					{
					case TypeCode.Double:
						defaultValue = BitConverter.GetBytes(Convert.ToSingle((double)constant.Value));
						break;
					case TypeCode.Single:
						defaultValue = BitConverter.GetBytes((float)constant.Value);
						break;
					case TypeCode.Boolean:
						defaultValue = BitConverter.GetBytes((bool)constant.Value);
						break;
					}
				}
				comment = terminal.ParentNode.ToString();
				if (terminal.ParentNode.SourceNodeId != null)
				{
					int index = (terminal.HasAttribute(orCreateNamedSparseAttributeToken) ? terminal.GetAttribute(orCreateNamedSparseAttributeToken) : terminal.Index);
					text = CompileTarget.FormatAllocationIdentifier(terminal.ParentNode.VI.Name, terminal.ParentNode.SourceNodeId, index);
				}
			}
			if (text == null)
			{
				continue;
			}
			if (dictionary.ContainsKey(text))
			{
				if (dictionary[text].Offset != item.Value.TargetOffset)
				{
					Console.WriteLine("same symbolOffsets different addresses???");
				}
				continue;
			}
			dictionary.Add(text, new SymbolInfo
			{
				TargetDataType = item.Value.BuilderType,
				Segment = item.Value.TargetSegment,
				Offset = item.Value.TargetOffset,
				Comment = comment,
				DefaultValue = defaultValue
			});
		}
		return dictionary;
	}

	public static bool ShouldInline(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall)
	{
		return InlineNameList.Contains(methodCall.TargetName.Leaf);
	}

	public static int HandleMailboxName(Tuple<string, IDataType> nameAndType)
	{
		int num = MailboxNames.IndexOf(nameAndType);
		if (num < 0)
		{
			num = MailboxNames.Count;
			MailboxNames.Add(nameAndType);
		}
		return num;
	}

	public static int HandleLoopInterruptName(string name)
	{
		int num = LoopInterruptNames.IndexOf(name);
		if (num < 0)
		{
			num = LoopInterruptNames.Count;
			LoopInterruptNames.Add(name);
		}
		return (int)System.Math.Pow(2.0, num);
	}

	public static bool IsTopLevelVI(string Name)
	{
		return TopLevelVIName == Name;
	}

	public static void ReportTransformError(string errorType)
	{
		if (SourceVI != null)
		{
			SourceVI.Messages.Add(new Message(SourceVI, MessageSeverity.Error, "Type Propagation", 0, errorType));
		}
		throw new NotImplementedException(errorType);
	}
}
