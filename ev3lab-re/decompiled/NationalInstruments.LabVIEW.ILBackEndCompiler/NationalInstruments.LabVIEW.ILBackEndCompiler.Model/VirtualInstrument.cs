using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class VirtualInstrument : Element
{
	internal HashSet<string> DataContextFieldsLookup;

	private uint _dataContextCount;

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be used in the future")]
	internal Visibility Visibility { get; private set; }

	public string VIName { get; private set; }

	private FrontPanel FrontPanel { get; set; }

	public Glob MainGlob => GlobList.First();

	public MethodBuilderInfo MainMethod => MainGlob.MethodBuilder;

	internal DataContext DataContext { get; private set; }

	private MethodBuilder CallerMethodBuilder { get; set; }

	private List<Glob> GlobList { get; set; }

	public Class Class
	{
		get
		{
			LogicException.Assert(Parent is Class);
			return Parent as Class;
		}
	}

	public IEnumerable<DataItem> DataItems => from child in Children
		where child is DataItem
		select child as DataItem;

	public IEnumerable<DataContextField> DataContextFields => from child in Children
		where child is DataContextField
		select child as DataContextField;

	internal bool IsReEntrant
	{
		get
		{
			Attribute attribute = ListHelper.Find(Attributes, (Attribute attribute2) => attribute2 is ReentrantAttribute);
			if (attribute == null)
			{
				return false;
			}
			return true;
		}
	}

	public VirtualInstrument(Element parent, string viName, string methodName, Visibility visibility, IEnumerable<Attribute> attributes, string panelXaml)
		: base(parent, methodName, attributes)
	{
		VIName = viName;
		Visibility = visibility;
		FrontPanel = new FrontPanel(this, "Panel", panelXaml);
		GlobList = new List<Glob>();
	}

	public Glob AddGlob()
	{
		Glob glob = new Glob(this, GlobList.Count == 0);
		GlobList.Add(glob);
		return glob;
	}

	private void CompileCallerMethod()
	{
		ILGeneratorWrapper iLGeneratorWrapper = CompilerHelper.CreateILGeneratorWrapper(CallerMethodBuilder.GetILGenerator(), Parent);
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("PrepareForTopLevelRun", new Type[1] { typeof(RunContext) });
		LocalBuilder localBuilder = iLGeneratorWrapper.DeclareLocal(DataContext.TypeBuilder);
		iLGeneratorWrapper.Emit(OpCodes.Ldarg_0);
		iLGeneratorWrapper.EmitCall(method);
		iLGeneratorWrapper.Emit(OpCodes.Isinst, DataContext.TypeBuilder);
		iLGeneratorWrapper.StoreLocal(localBuilder);
		iLGeneratorWrapper.SetDataContextLoader(new LocalDataContextLoader(localBuilder));
		iLGeneratorWrapper.BeginExceptionBlock();
		Dictionary<Parameter, LocalBuilder> dictionary = new Dictionary<Parameter, LocalBuilder>();
		foreach (Parameter parameter in MainGlob.Parameters)
		{
			LocalBuilder localBuilder2 = iLGeneratorWrapper.DeclareLocal(parameter.ParameterType.CompiledType);
			dictionary.Add(parameter, localBuilder2);
			if (parameter.DataItem != null)
			{
				iLGeneratorWrapper.EmitLoadDefaultValue(parameter.ParameterType);
				iLGeneratorWrapper.StoreLocal(localBuilder2);
				continue;
			}
			DefaultAttribute defaultAttribute = (from attribute in parameter.Attributes
				where attribute is DefaultAttribute
				select attribute as DefaultAttribute).FirstOrDefault();
			if (defaultAttribute != null)
			{
				iLGeneratorWrapper.LoadConstantOnTheStack(defaultAttribute.Value, parameter.ParameterType);
			}
			else
			{
				iLGeneratorWrapper.EmitLoadDefaultValue(parameter.ParameterType);
			}
			iLGeneratorWrapper.StoreLocal(localBuilder2);
		}
		foreach (Parameter parameter2 in MainGlob.Parameters)
		{
			iLGeneratorWrapper.LoadLocal(dictionary[parameter2], parameter2.IsPassByReference);
		}
		iLGeneratorWrapper.EmitCall((MethodBuilder)MainGlob.MethodBuilder.CompiledMethod);
		iLGeneratorWrapper.BeginCatchBlock(typeof(AbortVIException));
		iLGeneratorWrapper.Emit(OpCodes.Pop);
		iLGeneratorWrapper.EndExceptionBlock();
		iLGeneratorWrapper.Emit(OpCodes.Ret);
	}

	private void DefineCallerMethod(TypeBuilderInfo callerTypeBuilder)
	{
		CallerMethodBuilder = callerTypeBuilder.TypeBuilder.DefineMethod(Name, MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, typeof(void), new Type[1] { typeof(RunContext) });
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "assemblyBuilder", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "mainTypeBuilderInfo", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "callerTypeBuilderInfo", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "moduleBuilder", Justification = "TODO")]
	internal void Compile(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder, TypeBuilderInfo mainTypeBuilderInfo, TypeBuilderInfo callerTypeBuilderInfo)
	{
		ILGeneratorWrapper iLGenerator = MainGlob.ILGenerator;
		LocalBuilder localBuilder = iLGenerator.DeclareLocal(DataContext.TypeBuilder);
		bool flag = true;
		bool flag2 = DataItems.FirstOrDefault((DataItem dataitem) => dataitem is ParameterDataItem && (!((ParameterDataItem)dataitem).Parameter.IsPassByReference || !((ParameterDataItem)dataitem).Parameter.IsOutputOnly)) != null;
		bool flag3 = DataItems.FirstOrDefault((DataItem dataitem) => dataitem is ParameterDataItem && ((ParameterDataItem)dataitem).Parameter.IsPassByReference) != null;
		LocalBuilder localBuilder2 = null;
		LocalBuilder localBuilder3 = null;
		Label arg = iLGenerator.DefineLabel();
		Label arg2 = iLGenerator.DefineLabel();
		if (flag)
		{
			localBuilder2 = iLGenerator.DeclareLocal(typeof(bool));
			localBuilder3 = iLGenerator.DeclareLocal(typeof(bool));
			iLGenerator.LoadConstantOnTheStack(false);
			iLGenerator.StoreLocal(localBuilder2);
			iLGenerator.BeginExceptionBlock();
			GenerateCallEntry(iLGenerator, localBuilder, localBuilder3, localBuilder2);
			if (flag2)
			{
				iLGenerator.LoadLocal(localBuilder3, isByReference: false);
				iLGenerator.Emit(OpCodes.Brtrue, arg);
			}
		}
		else
		{
			DataContext.GetDataContext(iLGenerator);
			DataContext.StoreToLocal(iLGenerator, localBuilder);
		}
		DataContext.CopyInParameters(iLGenerator);
		if (flag && flag2)
		{
			iLGenerator.MarkLabel(arg);
		}
		foreach (Glob glob in GlobList)
		{
			glob.Compile();
		}
		if (flag && flag3)
		{
			iLGenerator.LoadLocal(localBuilder3, isByReference: false);
			iLGenerator.Emit(OpCodes.Brtrue, arg2);
		}
		DataContext.CopyOutParameters(iLGenerator);
		if (flag)
		{
			if (flag3)
			{
				iLGenerator.MarkLabel(arg2);
			}
			iLGenerator.BeginFinallyBlock();
			Label arg3 = iLGenerator.DefineLabel();
			iLGenerator.LoadLocal(localBuilder2, isByReference: false);
			iLGenerator.Emit(OpCodes.Brfalse, arg3);
			GenerateCallExit(iLGenerator);
			iLGenerator.MarkLabel(arg3);
			iLGenerator.EndExceptionBlock();
		}
		iLGenerator.Emit(OpCodes.Ret);
		CompileCallerMethod();
	}

	internal uint GetNextDataContextFieldCount()
	{
		return _dataContextCount++;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "assemblyBuilder", Justification = "TODO")]
	internal void CompileTypes(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder, TypeBuilderInfo mainTypeBuilderInfo, TypeBuilderInfo callerTypeBuilderInfo)
	{
		DataContext = new DataContext(this);
		DataContext.DeclareType(moduleBuilder, Class.Namespace.Name + ".Internal." + Name);
		foreach (Glob glob in GlobList)
		{
			glob.CompileTypes(mainTypeBuilderInfo);
		}
		DataContext.CreateType(mainTypeBuilderInfo);
		DefineCallerMethod(callerTypeBuilderInfo);
		SetupPanelXamlAttribute(moduleBuilder);
		SetupVIAttribute();
		SetupDataContextAttribute();
		SetupViCallerAttribute(callerTypeBuilderInfo);
		SetupViInfoAttributes(mainTypeBuilderInfo);
	}

	private void GenerateCallEntry(ILGeneratorWrapper ilGenerator, LocalBuilder dataContextLocal, LocalBuilder doingRunLocal, LocalBuilder enteredLocal)
	{
		DataContext.SetupDataContext(ilGenerator, dataContextLocal, doingRunLocal);
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("EnterCall", new Type[1] { typeof(IDataContext) });
		ilGenerator.LoadDataContextOntoStack();
		ilGenerator.EmitCall(method);
		ilGenerator.StoreLocal(enteredLocal);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GenerateCallExit(ILGeneratorWrapper ilGenerator)
	{
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("ExitCall", new Type[1] { typeof(IDataContext) });
		ilGenerator.LoadDataContextOntoStack();
		ilGenerator.EmitCall(method);
	}

	internal void SetupViCallerAttribute(TypeBuilderInfo callerTypeBuilderInfo)
	{
		ConstructorInfo constructor = typeof(VICallerAttribute).GetConstructor(new Type[2]
		{
			typeof(string),
			typeof(string)
		});
		CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[2]
		{
			callerTypeBuilderInfo.TypeBuilder.FullName,
			Name
		});
		MainGlob.MethodBuilder.SetCustomAttribute(customAttribute);
	}

	internal void SetupViInfoAttributes(TypeBuilderInfo mainTypeBuilderInfo)
	{
		ConstructorInfo constructor = typeof(VIInfoAttribute).GetConstructor(new Type[2]
		{
			typeof(string),
			typeof(string)
		});
		CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[2]
		{
			mainTypeBuilderInfo.TypeBuilder.FullName,
			VIName
		});
		DataContext.TypeBuilder.SetCustomAttribute(customAttribute);
		CallerMethodBuilder.SetCustomAttribute(customAttribute);
	}

	internal void SetupDataContextAttribute()
	{
		ConstructorInfo constructor = typeof(DataContextAttribute).GetConstructor(new Type[1] { typeof(string) });
		CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[1] { DataContext.TypeBuilder.FullName });
		MainGlob.MethodBuilder.SetCustomAttribute(customAttribute);
	}

	internal void SetupVIAttribute()
	{
		ConstructorInfo constructor = typeof(VirtualInstrumentAttribute).GetConstructor(new Type[1] { typeof(string) });
		CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[1] { VIName });
		MainGlob.MethodBuilder.SetCustomAttribute(customAttribute);
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "The stream can't be disposed here. It is registered to be disposed by the NameSpace later.")]
	internal void SetupPanelXamlAttribute(ModuleBuilder moduleBuilder)
	{
		if (FrontPanel != null && !string.IsNullOrEmpty(FrontPanel.Xaml))
		{
			bool flag = !moduleBuilder.IsTransient();
			string xaml = FrontPanel.Xaml;
			ConstructorInfo constructor = typeof(PanelXamlAttribute).GetConstructor(new Type[2]
			{
				typeof(string),
				typeof(bool)
			});
			CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[2] { xaml, flag });
			MainGlob.MethodBuilder.SetCustomAttribute(customAttribute);
		}
	}
}
