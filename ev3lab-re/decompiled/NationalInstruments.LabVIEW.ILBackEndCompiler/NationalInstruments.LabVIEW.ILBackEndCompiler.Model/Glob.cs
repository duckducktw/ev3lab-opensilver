using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class Glob : Element
{
	private bool _isMainGlob;

	private List<ClumpEnd> _clumpEndsInGlob = new List<ClumpEnd>();

	internal bool IsMainGlob => _isMainGlob;

	internal MethodBuilderInfo MethodBuilder { get; private set; }

	internal ILGeneratorWrapper ILGenerator { get; private set; }

	internal IEnumerable<Parameter> Parameters => from child in Children
		where child is Parameter
		select child as Parameter;

	public int NextParameterPosition
	{
		get
		{
			int num = Parameters.Count();
			if (!_isMainGlob)
			{
				num++;
			}
			return num;
		}
	}

	internal IEnumerable<Node> Nodes => from node in Children
		where node is Node
		select node as Node;

	internal ClumpEnd CallingClump { get; private set; }

	internal Glob(VirtualInstrument parent, bool isMainGlob)
		: base(parent, "Glob", null)
	{
		parent.VerifyArgumentIsNotNull("parent");
		_isMainGlob = isMainGlob;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ClumpEnds", Justification = "TODO")]
	public void AddClumpEndToResetList(ClumpEnd clumpEnd)
	{
		LogicException.Assert(_isMainGlob, "Only the main Glob should keep track of its ClumpEnds.");
		_clumpEndsInGlob.Add(clumpEnd);
	}

	internal void Compile()
	{
		ResetWaitHandles(ILGenerator, _clumpEndsInGlob);
		foreach (Node node in Nodes)
		{
			LogicException.Assert(!node.Compiled, "Should not compile the same node multiple times");
			node.Compile(ILGenerator);
		}
		if (!_isMainGlob)
		{
			ILGenerator.Emit(OpCodes.Ret);
		}
	}

	internal void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
		DefineMethod(typeBuilderInfo, (!_isMainGlob) ? MethodAttributes.Private : MethodAttributes.Public);
		foreach (Element child in Children)
		{
			if (child is Node node)
			{
				node.CompileTypes(typeBuilderInfo);
			}
			else if (child is Wire wire)
			{
				wire.DetermineUsage();
			}
		}
	}

	internal void InvokeGlob(ILGeneratorWrapper generator, ClumpEnd caller)
	{
		LogicException.Assert(!HasBeenInvoked());
		CallingClump = caller;
		generator.Emit(OpCodes.Ldnull);
		generator.Emit(OpCodes.Ldftn, (MethodInfo)MethodBuilder.CompiledMethod);
		generator.Emit(OpCodes.Newobj, typeof(GlobCallback).GetConstructor(new Type[2]
		{
			typeof(object),
			typeof(IntPtr)
		}));
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("StartGlob");
		generator.LoadDataContextOntoStack();
		generator.EmitCall(method);
	}

	internal bool HasBeenInvoked()
	{
		if (!_isMainGlob)
		{
			return CallingClump != null;
		}
		return true;
	}

	internal static void ResetWaitHandles(ILGeneratorWrapper generator, IEnumerable<ClumpEnd> clumpEnds)
	{
		foreach (ClumpEnd clumpEnd in clumpEnds)
		{
			if (clumpEnd.WaitHandle != null)
			{
				MethodInfo method = typeof(ExecutionContextManager).GetMethod("ResetWaitHandle");
				clumpEnd.WaitHandle.LoadOnStack(generator);
				generator.EmitCall(method);
			}
		}
	}

	private void DefineMethod(TypeBuilderInfo typeBuilderInfo, MethodAttributes attributes)
	{
		typeBuilderInfo.VerifyArgumentIsNotNull("typeBuilderInfo");
		attributes.VerifyArgumentIsValidEnumValue("attributes");
		string text = (_isMainGlob ? Parent.Name : typeBuilderInfo.NextMethodName(Parent.Name));
		IList<IDataType> parameterTypes = GetParameterTypes(!_isMainGlob);
		Type[] array = new Type[parameterTypes.Count];
		for (int i = 0; i < parameterTypes.Count; i++)
		{
			array[i] = parameterTypes[i].CompiledType;
		}
		LogicException.Assert(MethodBuilder == null, "Assigning multiple method builders to the same Glob?");
		MethodBuilder methodBuilder = typeBuilderInfo.TypeBuilder.DefineMethod(text, MethodAttributes.Static | MethodAttributes.HideBySig | attributes, typeof(void), array);
		SetParameterAttributes(methodBuilder, !_isMainGlob);
		typeBuilderInfo.AddMethodName(text);
		MethodBuilder = new MethodBuilderInfo(methodBuilder, parameterTypes);
		ILGenerator = CompilerHelper.CreateILGeneratorWrapper(methodBuilder.GetILGenerator(), Parent);
		if (!_isMainGlob)
		{
			ILGenerator.SetDataContextLoader(new ParameterDataContextLoader(((VirtualInstrument)Parent).DataContext.TypeBuilder));
		}
	}

	private IList<IDataType> GetParameterTypes(bool includeDataContext)
	{
		List<IDataType> list = new List<IDataType>();
		if (includeDataContext)
		{
			list.Add(BuiltinDataType.FromType(typeof(IDataContext)));
		}
		for (int i = 0; i < Parameters.Count(); i++)
		{
			Parameter parameter = Parameters.ElementAt(i);
			IDataType dataType = parameter.ParameterType;
			if (parameter.IsPassByReference)
			{
				dataType = BuiltinDataType.FromType(dataType.CompiledType.MakeByRefType());
			}
			list.Add(dataType);
		}
		return list;
	}

	private void SetParameterAttributes(MethodBuilder builder, bool includeDataContext)
	{
		int num = 1;
		if (includeDataContext)
		{
			num++;
		}
		int num2 = 0;
		while (num2 < Parameters.Count())
		{
			Parameter parameter = Parameters.ElementAt(num2);
			ParameterAttributes parameterAttributes = ParameterAttributes.None;
			if (parameter.IsOutputOnly)
			{
				parameterAttributes |= ParameterAttributes.Out;
			}
			ParameterBuilder parameterBuilder = builder.DefineParameter(num, parameterAttributes, parameter.Name);
			if (parameter.DataItem != null && parameter.DataItem.UnmangledName != parameter.Name)
			{
				ConstructorInfo constructor = typeof(ParameterAttribute).GetConstructor(new Type[1] { typeof(string) });
				CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[1] { parameter.DataItem.UnmangledName });
				parameterBuilder.SetCustomAttribute(customAttribute);
			}
			num2++;
			num++;
		}
	}
}
