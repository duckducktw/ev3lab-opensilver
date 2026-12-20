using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Class", Justification = "In this case this is a good name")]
public class Class : Element
{
	private TypeBuilderInfo MainTypeBuilderInfo { get; set; }

	private TypeBuilderInfo CallerTypeBuilderInfo { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be called in the future")]
	internal Visibility Visibility { get; private set; }

	internal Namespace Namespace
	{
		get
		{
			Namespace obj = Parent as Namespace;
			LogicException.Assert(obj != null);
			return obj;
		}
	}

	internal IEnumerable<VirtualInstrument> VirtualInstruments => from child in Children
		where child is VirtualInstrument
		select child as VirtualInstrument;

	public string FullName
	{
		get
		{
			Namespace obj = Parent as Namespace;
			LogicException.Assert(obj != null);
			return obj.Name + "." + Name;
		}
	}

	public Class(Element parent, string name, Visibility visibility)
		: base(parent, name, null)
	{
		parent.VerifyArgumentIsNotNull("parent");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		visibility.VerifyArgumentIsValidEnumValue("visibility");
		Visibility = visibility;
	}

	internal void Compile(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder)
	{
		assemblyBuilder.VerifyArgumentIsNotNull("assemblyBuilder");
		moduleBuilder.VerifyArgumentIsNotNull("moduleBuilder");
		MainTypeBuilderInfo.VerifyArgumentIsNotNull("MainTypeBuilderInfo");
		CallerTypeBuilderInfo.VerifyArgumentIsNotNull("CallerTypeBuilderInfo");
		foreach (VirtualInstrument virtualInstrument in VirtualInstruments)
		{
			virtualInstrument.Compile(assemblyBuilder, moduleBuilder, MainTypeBuilderInfo, CallerTypeBuilderInfo);
		}
		MainTypeBuilderInfo.CreateType();
		CallerTypeBuilderInfo.CreateType();
	}

	internal void CompileTypes(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder)
	{
		assemblyBuilder.VerifyArgumentIsNotNull("assemblyBuilder");
		moduleBuilder.VerifyArgumentIsNotNull("moduleBuilder");
		MainTypeBuilderInfo = new TypeBuilderInfo(moduleBuilder, FullName, TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed | TypeAttributes.AutoClass | TypeAttributes.BeforeFieldInit);
		CallerTypeBuilderInfo = new TypeBuilderInfo(moduleBuilder, Namespace.Name + ".Internal." + Name + "Caller", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed | TypeAttributes.AutoClass | TypeAttributes.BeforeFieldInit);
		foreach (VirtualInstrument virtualInstrument in VirtualInstruments)
		{
			virtualInstrument.CompileTypes(assemblyBuilder, moduleBuilder, MainTypeBuilderInfo, CallerTypeBuilderInfo);
		}
	}
}
