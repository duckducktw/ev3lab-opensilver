using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class TypeBuilderInfo
{
	private ILGenerator _staticConstructorILGenerator;

	internal TypeBuilder TypeBuilder { get; set; }

	private IList<string> MethodNames { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be called in the future")]
	internal ILGenerator StaticConstructorILGenerator
	{
		get
		{
			if (_staticConstructorILGenerator == null)
			{
				ConstructorBuilder constructorBuilder = TypeBuilder.DefineConstructor(MethodAttributes.Static, CallingConventions.Standard, new Type[0]);
				_staticConstructorILGenerator = constructorBuilder.GetILGenerator();
			}
			return _staticConstructorILGenerator;
		}
		set
		{
			_staticConstructorILGenerator = value;
		}
	}

	internal TypeBuilderInfo(ModuleBuilder moduleBuilder, string name, TypeAttributes attributes)
	{
		moduleBuilder.VerifyArgumentIsNotNull("moduleBuilder");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		attributes.VerifyArgumentIsValidEnumValue("attributes");
		MethodNames = new List<string>();
		TypeBuilder = moduleBuilder.DefineType(name, attributes);
	}

	internal void CreateType()
	{
		if (_staticConstructorILGenerator != null)
		{
			_staticConstructorILGenerator.Emit(OpCodes.Ret);
		}
		TypeBuilder.CreateType();
	}

	internal string NextMethodName(string methodName)
	{
		methodName.VerifyArgumentIsNotNull("methodName");
		int num = 0;
		foreach (string methodName2 in MethodNames)
		{
			if (string.CompareOrdinal(methodName, 0, methodName2, 0, methodName.Length) == 0)
			{
				int val = 0;
				if (methodName2.Length < methodName.Length)
				{
					val = int.Parse(methodName2.Substring(methodName.Length + 1), CultureInfo.InvariantCulture);
				}
				num = System.Math.Max(val, num);
				num++;
			}
		}
		if (num != 0)
		{
			methodName = methodName + "_" + num;
		}
		return methodName;
	}

	internal void AddMethodName(string methodName)
	{
		MethodNames.Add(methodName);
	}
}
