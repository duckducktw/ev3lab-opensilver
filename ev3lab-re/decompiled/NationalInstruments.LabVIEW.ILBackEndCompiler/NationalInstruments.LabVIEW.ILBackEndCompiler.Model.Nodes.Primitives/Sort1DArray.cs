using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Sort1DArray : Primitive
{
	public Sort1DArray(Element parent, int id)
		: base(parent, id, "Sort1DArray")
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IComparable", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		if (terminal.IsOutputWired)
		{
			Terminal terminal2 = InputTerminals.First();
			IDataType terminalType = terminal2.TerminalType;
			IDataType elementType = terminalType.GetElementType();
			Label arg = generator.DefineLabel();
			terminal2.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			generator.EmitArrayClone(terminal2);
			terminal.StoreFromStack(generator);
			terminal.LoadOnStack(generator);
			MethodInfo methodInfo = null;
			if ((object)elementType.CompiledType == typeof(string))
			{
				MethodInfo getMethod = typeof(StringComparer).GetProperty("Ordinal").GetGetMethod();
				generator.EmitCall(getMethod);
				Type[] array = new Type[2]
				{
					typeof(string[]),
					typeof(IComparer<string>)
				};
				foreach (MethodInfo item in from m in typeof(Array).GetMethods(BindingFlags.Static | BindingFlags.Public)
					where m.Name == "Sort" && m.GetParameters().Count() == 2 && m.IsGenericMethodDefinition && m.GetGenericArguments().Length == 1
					select m)
				{
					bool flag = true;
					methodInfo = item.MakeGenericMethod(elementType.CompiledType);
					ParameterInfo[] parameters = methodInfo.GetParameters();
					for (int num = 0; num < array.Length; num++)
					{
						if ((object)parameters[num].ParameterType != array[num])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			else if (elementType.GetInterface("IComparable`1", ignoreCase: false) != null)
			{
				methodInfo = typeof(Array).GetMethods(BindingFlags.Static | BindingFlags.Public).First((MethodInfo m) => m.Name == "Sort" && m.GetParameters().Count() == 1 && m.IsGenericMethodDefinition);
				methodInfo = methodInfo.MakeGenericMethod(elementType.CompiledType);
			}
			else
			{
				if (elementType.GetInterface("IComparable", ignoreCase: false) == null)
				{
					throw new CompileException("Attempting to compare type " + elementType.CompiledType.FullName + " that does not implement IComparable.");
				}
				Type[] types = new Type[1] { terminalType.CompiledType };
				methodInfo = typeof(Array).GetMethod("Sort", types);
			}
			generator.EmitCall(methodInfo);
			Label arg2 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			terminal.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}
}
