using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DataContext
{
	private const string ExecutionDataContext = "ExecutionDataContext";

	private const string ClassNamePostfix = "DataContext";

	private FieldBuilder _fieldBuilder;

	internal VirtualInstrument VirtualInstrument { get; set; }

	internal TypeBuilder TypeBuilder { get; set; }

	internal ConstructorBuilder ConstructorBuilder { get; private set; }

	internal MethodBuilder GetDataContextBuilder { get; private set; }

	internal DataContext(VirtualInstrument virtualInstrument)
	{
		virtualInstrument.VerifyArgumentIsNotNull("virtualInstrument");
		VirtualInstrument = virtualInstrument;
	}

	internal void DeclareType(ModuleBuilder moduleBuilder, string typeName)
	{
		typeName.VerifyArgumentIsNotNullOrEmpty("typeName");
		typeName += "DataContext";
		LogicException.Assert((object)TypeBuilder == null);
		TypeBuilder = moduleBuilder.DefineType(typeName, TypeAttributes.Public | TypeAttributes.AutoClass | TypeAttributes.BeforeFieldInit, typeof(NationalInstruments.LabVIEW.ExecutionFramework.DataContext), new Type[0]);
		ConstructorBuilder = TypeBuilder.DefineConstructor(MethodAttributes.Assembly | MethodAttributes.HideBySig, CallingConventions.Standard, new Type[0]);
		GetDataContextBuilder = TypeBuilder.DefineMethod("GetDataContext", MethodAttributes.Public | MethodAttributes.Static, TypeBuilder, new Type[0]);
	}

	internal void CreateType(TypeBuilderInfo typeBuilderInfo)
	{
		foreach (DataContextField dataContextField in VirtualInstrument.DataContextFields)
		{
			dataContextField.DefineMembers(TypeBuilder);
		}
		DefineCtor();
		DefineGetMethod(typeBuilderInfo);
		TypeBuilder.CreateType();
	}

	internal void GetDataContext(ILGeneratorWrapper ilGenerator)
	{
		ilGenerator.VerifyArgumentIsNotNull("ilGenerator");
		ilGenerator.EmitCall(GetDataContextBuilder);
	}

	internal void SetupDataContext(ILGeneratorWrapper ilGenerator, LocalBuilder dataContextLocal, LocalBuilder doingRunLocal)
	{
		if (VirtualInstrument.IsReEntrant)
		{
			Label arg = ilGenerator.DefineLabel();
			Label arg2 = ilGenerator.DefineLabel();
			MethodInfo method = typeof(ExecutionContextManager).GetMethod("GetDataContextForRun", new Type[0]);
			ilGenerator.EmitCall(method);
			ilGenerator.Emit(OpCodes.Isinst, TypeBuilder);
			ilGenerator.StoreLocal(dataContextLocal);
			ilGenerator.LoadLocal(dataContextLocal, isByReference: false);
			ilGenerator.Emit(OpCodes.Brtrue, arg);
			ilGenerator.LoadConstantOnTheStack(false);
			ilGenerator.StoreLocal(doingRunLocal);
			GetDataContext(ilGenerator);
			ilGenerator.StoreLocal(dataContextLocal);
			ilGenerator.Emit(OpCodes.Br, arg2);
			ilGenerator.MarkLabel(arg);
			ilGenerator.LoadConstantOnTheStack(true);
			ilGenerator.StoreLocal(doingRunLocal);
			ilGenerator.MarkLabel(arg2);
			ilGenerator.SetDataContextLoader(new LocalDataContextLoader(dataContextLocal));
		}
		else
		{
			MethodInfo method2 = typeof(ExecutionContextManager).GetMethod("DoingRun", new Type[0]);
			ilGenerator.EmitCall(method2);
			ilGenerator.StoreLocal(doingRunLocal);
			ilGenerator.SetDataContextLoader(new FieldDataContextLoader(_fieldBuilder));
		}
	}

	internal static void StoreToLocal(ILGeneratorWrapper ilGenerator, LocalBuilder localBuilder)
	{
		ilGenerator.VerifyArgumentIsNotNull("ilGenerator");
		ilGenerator.StoreLocal(localBuilder);
		ilGenerator.SetDataContextLoader(new LocalDataContextLoader(localBuilder));
	}

	private void DefineCtor()
	{
		ILGeneratorWrapper iLGeneratorWrapper = CompilerHelper.CreateILGeneratorWrapper(ConstructorBuilder.GetILGenerator(), VirtualInstrument);
		ConstructorInfo constructor = typeof(NationalInstruments.LabVIEW.ExecutionFramework.DataContext).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
		iLGeneratorWrapper.Emit(OpCodes.Ldarg_0);
		iLGeneratorWrapper.EmitCall(constructor);
		foreach (DataContextField dataContextField in VirtualInstrument.DataContextFields)
		{
			dataContextField.GenerateInitialization(iLGeneratorWrapper);
		}
		iLGeneratorWrapper.Emit(OpCodes.Ret);
	}

	private void DefineGetMethod(TypeBuilderInfo typeBuilderInfo)
	{
		ILGeneratorWrapper ilGenerator = CompilerHelper.CreateILGeneratorWrapper(GetDataContextBuilder.GetILGenerator(), VirtualInstrument);
		typeBuilderInfo.VerifyArgumentIsNotNull("typeBuilderInfo");
		if (VirtualInstrument.IsReEntrant)
		{
			BuildReentrantDataContextInstance(ilGenerator);
		}
		else
		{
			BuildNonReentranDataContextInstance(ilGenerator, typeBuilderInfo);
		}
	}

	private void BuildReentrantDataContextInstance(ILGeneratorWrapper ilGenerator)
	{
		ilGenerator.VerifyArgumentIsNotNull("ilGenerator");
		ilGenerator.Emit(OpCodes.Newobj, ConstructorBuilder);
		ilGenerator.Emit(OpCodes.Ret);
	}

	private void BuildNonReentranDataContextInstance(ILGeneratorWrapper ilGenerator, TypeBuilderInfo typeBuilderInfo)
	{
		ilGenerator.VerifyArgumentIsNotNull("ilGenerator");
		string name = VirtualInstrument.Name;
		_fieldBuilder = typeBuilderInfo.TypeBuilder.DefineField(name + "ExecutionDataContext", TypeBuilder, FieldAttributes.Assembly | FieldAttributes.Static | FieldAttributes.InitOnly);
		typeBuilderInfo.StaticConstructorILGenerator.Emit(OpCodes.Newobj, ConstructorBuilder);
		typeBuilderInfo.StaticConstructorILGenerator.Emit(OpCodes.Stsfld, _fieldBuilder);
		ilGenerator.Emit(OpCodes.Ldsfld, _fieldBuilder);
		ilGenerator.Emit(OpCodes.Ret);
	}

	public void CopyInParameters(ILGeneratorWrapper ilGenerator)
	{
		foreach (DataItem dataItem in VirtualInstrument.DataItems)
		{
			ParameterDataItem parameterDataItem = dataItem as ParameterDataItem;
			if (parameterDataItem == null)
			{
				continue;
			}
			if (!parameterDataItem.Parameter.IsPassByReference)
			{
				parameterDataItem.Store(ilGenerator, () =>
				{
					ilGenerator.Emit(OpCodes.Ldarg, parameterDataItem.Parameter.Position);
				});
			}
			else if (!parameterDataItem.Parameter.IsOutputOnly)
			{
				parameterDataItem.Store(ilGenerator, () =>
				{
					ilGenerator.Emit(OpCodes.Ldarg, parameterDataItem.Parameter.Position);
					ilGenerator.EmitLoadIndirect(parameterDataItem.Parameter.ParameterType);
				});
			}
		}
	}

	internal void CopyOutParameters(ILGeneratorWrapper ilGenerator)
	{
		foreach (DataItem dataItem in VirtualInstrument.DataItems)
		{
			if (dataItem is ParameterDataItem parameterDataItem && parameterDataItem.Parameter.IsPassByReference)
			{
				parameterDataItem.Load(ilGenerator);
				parameterDataItem.Parameter.StoreFromStack(ilGenerator);
			}
		}
	}
}
