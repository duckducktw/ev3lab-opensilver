using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class Diagram : Element
{
	private List<ClumpEnd> _clumpEndsInDiagram = new List<ClumpEnd>();

	internal TypeBuilderInfo TypeBuilderInfo { get; private set; }

	public MethodBuilderInfo MethodBuilder { get; private set; }

	internal ILGeneratorWrapper ILGenerator { get; private set; }

	internal VirtualInstrument VirtualInstrument => FindParentOfType<VirtualInstrument>();

	public IEnumerable<Parameter> Parameters => from child in Children
		where child is Parameter
		select child as Parameter;

	public int NextParameterPosition
	{
		get
		{
			int num = Parameters.Count();
			if (Parent is Structure)
			{
				num++;
			}
			return num;
		}
	}

	public IEnumerable<Node> Nodes => from node in Children
		where node is Node
		select node as Node;

	internal bool ShouldGenerateMethod
	{
		get
		{
			if (Parent is VirtualInstrument)
			{
				return true;
			}
			return ((Structure)Parent).DiagramShouldGenerateMethod;
		}
	}

	internal Diagram(Element parent)
		: base(parent, "Diagram", null)
	{
		parent.VerifyArgumentIsNotNull("parent");
	}

	public void AddClumpEndToResetList(ClumpEnd clumpEnd)
	{
		_clumpEndsInDiagram.Add(clumpEnd);
	}

	internal void DefineMethod(TypeBuilderInfo typeBuilderInfo, bool isSubDiagram, MethodAttributes attributes)
	{
		if (ShouldGenerateMethod)
		{
			typeBuilderInfo.VerifyArgumentIsNotNull("typeBuilderInfo");
			attributes.VerifyArgumentIsValidEnumValue("attributes");
			TypeBuilderInfo = typeBuilderInfo;
			string text = TypeBuilderInfo.NextMethodName(Parent.Name);
			IList<IDataType> parameterTypes = GetParameterTypes(isSubDiagram);
			Type[] array = new Type[parameterTypes.Count];
			for (int i = 0; i < parameterTypes.Count; i++)
			{
				array[i] = parameterTypes[i].CompiledType;
			}
			LogicException.Assert(MethodBuilder == null, "Assigning multiple method builders to the same diagram?");
			MethodBuilder methodBuilder = TypeBuilderInfo.TypeBuilder.DefineMethod(text, MethodAttributes.Static | MethodAttributes.HideBySig | attributes, typeof(void), array);
			SetParameterAttributes(methodBuilder, isSubDiagram);
			TypeBuilderInfo.AddMethodName(text);
			MethodBuilder = new MethodBuilderInfo(methodBuilder, parameterTypes);
			ILGenerator = CompilerHelper.CreateILGeneratorWrapper(methodBuilder.GetILGenerator(), Parent);
			if (!(Parent is VirtualInstrument))
			{
				ILGenerator.SetDataContextLoader(new ParameterDataContextLoader(VirtualInstrument.DataContext.TypeBuilder));
			}
		}
		else
		{
			ILGenerator = Parent.FindParentOfType<Diagram>().ILGenerator;
		}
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
			builder.DefineParameter(num, parameterAttributes, parameter.Name);
			num2++;
			num++;
		}
	}

	private void VerifyAllChildrenCompiled()
	{
		foreach (Element child in Children)
		{
			if (child is Node { Compiled: false } node)
			{
				LogicException.Assert(assertion: false, node.GetType().Name + " never got called to compile");
			}
		}
	}

	internal void Compile()
	{
		Glob.ResetWaitHandles(ILGenerator, _clumpEndsInDiagram);
		foreach (Node node in Nodes)
		{
			LogicException.Assert(!node.Compiled, "Should not compile the same node multiple times");
			node.Compile(ILGenerator);
		}
		VerifyAllChildrenCompiled();
	}

	internal void CompileTypes()
	{
		foreach (Element child in Children)
		{
			if (child is Node node)
			{
				node.CompileTypes(TypeBuilderInfo);
			}
			else if (child is Wire wire)
			{
				wire.DetermineUsage();
			}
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

	public Parameter FindParameter(string name)
	{
		name.VerifyArgumentIsNotNullOrEmpty("name");
		foreach (Parameter parameter in Parameters)
		{
			if (parameter.Name == name)
			{
				return parameter;
			}
		}
		return null;
	}
}
