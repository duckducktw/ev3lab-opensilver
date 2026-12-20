using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class MethodCall : Node
{
	private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	internal IMethodInfo MethodInfo { get; private set; }

	internal IList<IParameterInfo> ParameterInfos => MethodInfo.GetParameters();

	public MethodCall(Element parent, int id, IMethodInfo methodInfo)
		: base(parent, id, CreateMethodName(methodInfo))
	{
		methodInfo.VerifyArgumentIsNotNull("methodInfo");
		MethodInfo = methodInfo;
	}

	private static string CreateMethodName(IMethodInfo methodInfo)
	{
		string text = (((object)methodInfo.CompiledMethod == null) ? "VI" : methodInfo.DeclaringType.MemberName);
		return "Call_" + text + "_" + methodInfo.MemberName;
	}

	public static IMethodInfo CreateMethodInfo(string assemblyName, string className, string methodName, IList<Type> parameterTypes, Type returnType)
	{
		assemblyName.VerifyArgumentIsNotNullOrEmpty("assemblyName");
		className.VerifyArgumentIsNotNullOrEmpty("className");
		methodName.VerifyArgumentIsNotNullOrEmpty("methodName");
		parameterTypes.VerifyArgumentIsNotNull("parameterTypes");
		returnType.VerifyArgumentIsNotNull("returnType");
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
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, CallingConventions.Any, parameterTypes.ToArray(), null));
		if (methodInfo == null)
		{
			throw new CompileException("Method could not be found.");
		}
		return methodInfo;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(MethodInfo.ReturnType.MemberName);
		stringBuilder.Append(" ");
		stringBuilder.Append(MethodInfo.DeclaringType.FullName);
		stringBuilder.Append(".");
		stringBuilder.Append(MethodInfo.MemberName);
		stringBuilder.Append("(");
		IParameterInfo[] parameters = MethodInfo.GetParameters();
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
		generator.EmitMethodCall(MethodInfo, ReturnTerminal, Terminals.Cast<IStackObject>(), loadDataContext: false);
		Compiled = true;
	}

	internal void VerifyParameters()
	{
		int num = 0;
		if (!MethodInfo.IsStatic)
		{
			LogicException.Assert(Terminals[num].TerminalType.IsSubclassOf(MethodInfo.DeclaringType) || Terminals[num].TerminalType == MethodInfo.DeclaringType);
			num++;
		}
		foreach (IParameterInfo parameterInfo in ParameterInfos)
		{
			IDataType parameterType = parameterInfo.ParameterType;
			if (parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef)
			{
				parameterType = parameterInfo.ParameterType.GetElementType();
				LogicException.Assert(parameterType == Terminals[num].TerminalType);
			}
			num++;
		}
		Terminal returnTerminal = ReturnTerminal;
		if (returnTerminal == null)
		{
			LogicException.Assert(MethodInfo.ReturnType == null || MethodInfo.ReturnType == BuiltinDataType.Void);
		}
	}
}
