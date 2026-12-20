using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class ConstructorCall : Node
{
	private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	internal IConstructorInfo ConstructorInfo { get; private set; }

	internal IList<IParameterInfo> ParameterInfos => ConstructorInfo.GetParameters();

	public ConstructorCall(Element parent, int id, IConstructorInfo constructorInfo)
		: base(parent, id, "Construct_" + constructorInfo.DeclaringType.MemberName)
	{
		constructorInfo.VerifyArgumentIsNotNull("constructorInfo");
		ConstructorInfo = constructorInfo;
	}

	public static IConstructorInfo CreateConstructorInfo(string assemblyName, string className, IList<Type> parameterTypes)
	{
		assemblyName.VerifyArgumentIsNotNullOrEmpty("assemblyName");
		className.VerifyArgumentIsNotNullOrEmpty("className");
		parameterTypes.VerifyArgumentIsNotNull("parameterTypes");
		Assembly assembly = Assembly.Load(assemblyName);
		if ((object)assembly == null)
		{
			throw new CompileException("Assembly not found: " + assemblyName);
		}
		Type type = assembly.GetType(className);
		if ((object)type == null)
		{
			throw new CompileException("Type not found: " + className);
		}
		IConstructorInfo constructorInfo = BuiltinConstructorInfo.FromConstructorInfo(type.GetConstructor(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, parameterTypes.ToArray(), null));
		if (constructorInfo == null)
		{
			throw new CompileException("Constructor could not be found.");
		}
		return constructorInfo;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("new ");
		stringBuilder.Append(ConstructorInfo.DeclaringType.FullName);
		stringBuilder.Append("(");
		IParameterInfo[] parameters = ConstructorInfo.GetParameters();
		for (int i = 0; i < parameters.Count(); i++)
		{
			stringBuilder.Append(parameters[i].ParameterType.MemberName);
			if (i < parameters.Count() - 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		VerifyParameters();
		generator.EmitConstructorCall(ConstructorInfo, ReturnTerminal, Terminals.Cast<IStackObject>());
		Compiled = true;
	}

	private void VerifyParameters()
	{
		int num = 0;
		foreach (IParameterInfo parameterInfo in ParameterInfos)
		{
			IDataType dataType = parameterInfo.ParameterType;
			if (parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef)
			{
				dataType = parameterInfo.ParameterType.GetElementType();
			}
			LogicException.Assert(dataType == Terminals[num].TerminalType);
			num++;
		}
		Terminal returnTerminal = ReturnTerminal;
		LogicException.Assert(returnTerminal != null);
		LogicException.Assert(ConstructorInfo.DeclaringType == returnTerminal.TerminalType);
	}
}
