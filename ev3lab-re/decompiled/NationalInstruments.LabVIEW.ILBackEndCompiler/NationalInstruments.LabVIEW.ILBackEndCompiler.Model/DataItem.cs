using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class DataItem : DataContextField
{
	private IDataItemStorage Storage { get; set; }

	private int BufferSize { get; set; }

	private bool IsLatched { get; set; }

	private PropertyBuilder PropertyBuilder { get; set; }

	private FieldBuilder FieldBuilder { get; set; }

	private IList<DataAccessor> DataAccessors { get; set; }

	internal IDataType DataItemType { get; private set; }

	internal object DefaultValue { get; private set; }

	private MethodAttributes PropertyMethodScope { get; set; }

	public DataItem(VirtualInstrument parent, string name, IDataType dataItemType, object defaultValue, int bufferSize, bool isLatched)
		: base(parent, name, null)
	{
		if (isLatched && bufferSize > 1)
		{
			throw new ArgumentException("latching and buffering cannot be done together");
		}
		DataAccessors = new List<DataAccessor>();
		DataItemType = dataItemType;
		DefaultValue = defaultValue;
		BufferSize = bufferSize;
		IsLatched = isLatched;
		PropertyMethodScope = MethodAttributes.Public;
		Storage = GetStorage();
	}

	public DataAccessor CreateDataAccessor(Element parent, int id)
	{
		int num = Enumerable.Count(DataAccessors);
		string name = Name + "Reference" + num;
		DataAccessor dataAccessor = new DataAccessor(parent, id, name, this);
		DataAccessors.Add(dataAccessor);
		return dataAccessor;
	}

	internal override void DefineMembers(TypeBuilder dataContext)
	{
		DefineField(dataContext);
		DefineProperty(dataContext);
	}

	private void DefineField(TypeBuilder dataContext)
	{
		string text = Name.CamelCaseString();
		FieldBuilder = dataContext.DefineField("_" + text, Storage.FieldType, FieldAttributes.Assembly);
	}

	private void DefineProperty(TypeBuilder dataContext)
	{
		PropertyBuilder = dataContext.DefineProperty(Name, PropertyAttributes.None, Storage.PropertyType, new Type[0]);
		DefinePropertyGetMethod(dataContext);
		DefinePropertySetMethod(dataContext);
	}

	private void DefinePropertySetMethod(TypeBuilder dataContext)
	{
		string name = "set_" + Name;
		MethodBuilder methodBuilder = dataContext.DefineMethod(name, PropertyMethodScope | MethodAttributes.HideBySig | MethodAttributes.SpecialName);
		MethodInfo setMethod = FieldBuilder.FieldType.GetProperty("PropertyValue").GetSetMethod();
		methodBuilder.SetReturnType(typeof(void));
		methodBuilder.SetParameters(Storage.PropertyType);
		methodBuilder.DefineParameter(1, ParameterAttributes.None, "value");
		ILGeneratorWrapper iLGeneratorWrapper = CompilerHelper.CreateILGeneratorWrapper(methodBuilder.GetILGenerator(), Parent);
		iLGeneratorWrapper.Emit(OpCodes.Ldarg_0);
		iLGeneratorWrapper.Emit(OpCodes.Ldfld, FieldBuilder);
		iLGeneratorWrapper.Emit(OpCodes.Ldarg_1);
		iLGeneratorWrapper.EmitCall(setMethod);
		iLGeneratorWrapper.Emit(OpCodes.Ret);
		PropertyBuilder.SetSetMethod(methodBuilder);
	}

	private void DefinePropertyGetMethod(TypeBuilder dataContext)
	{
		string name = "get_" + Name;
		MethodBuilder methodBuilder = dataContext.DefineMethod(name, PropertyMethodScope | MethodAttributes.HideBySig | MethodAttributes.SpecialName);
		MethodInfo getMethod = FieldBuilder.FieldType.GetProperty("PropertyValue").GetGetMethod();
		methodBuilder.SetReturnType(Storage.PropertyType);
		ILGeneratorWrapper iLGeneratorWrapper = CompilerHelper.CreateILGeneratorWrapper(methodBuilder.GetILGenerator(), Parent);
		iLGeneratorWrapper.Emit(OpCodes.Ldarg_0);
		iLGeneratorWrapper.Emit(OpCodes.Ldfld, FieldBuilder);
		iLGeneratorWrapper.EmitCall(getMethod);
		iLGeneratorWrapper.Emit(OpCodes.Ret);
		PropertyBuilder.SetGetMethod(methodBuilder);
	}

	internal override void GenerateInitialization(ILGeneratorWrapper gen)
	{
		Type fieldType = FieldBuilder.FieldType;
		LocalBuilder local = gen.DeclareLocal(fieldType);
		MethodInfo method = fieldType.GetMethod("set_Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(string) }, null);
		fieldType.GetProperty("PropertyValue").GetSetMethod();
		MethodInfo method2 = typeof(NationalInstruments.LabVIEW.ExecutionFramework.DataContext).GetMethod("AddBindableData", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(IBindableData) }, null);
		Storage.GenerateSpecificConstructor(gen, local, DefaultValue);
		gen.LoadLocal(local, isByReference: false);
		gen.Emit(OpCodes.Ldstr, Name);
		gen.EmitCall(method);
		gen.Emit(OpCodes.Ldarg_0);
		gen.LoadLocal(local, isByReference: false);
		gen.Emit(OpCodes.Stfld, FieldBuilder);
		gen.Emit(OpCodes.Ldarg_0);
		gen.Emit(OpCodes.Ldarg_0);
		gen.Emit(OpCodes.Ldfld, FieldBuilder);
		gen.EmitCall(method2);
	}

	internal void Load(ILGeneratorWrapper generator)
	{
		generator.LoadDataContextOntoStack();
		generator.Emit(OpCodes.Ldfld, FieldBuilder);
		Storage.GenerateReadMethod(generator);
	}

	internal void Store(ILGeneratorWrapper generator, Terminal inputTerminal)
	{
		Store(generator, () =>
		{
			inputTerminal.LoadOnStack(generator);
		});
	}

	internal void Store(ILGeneratorWrapper generator, Action loadSourceValue)
	{
		generator.LoadDataContextOntoStack();
		generator.Emit(OpCodes.Ldfld, FieldBuilder);
		loadSourceValue();
		Storage.GenerateWriteMethod(generator);
	}

	private IDataItemStorage GetStorage()
	{
		if (BufferSize >= 2)
		{
			return new BufferedDataItemStorage(DataItemType.CompiledType, BufferSize);
		}
		if (IsLatched)
		{
			return new LatchedDataItemStorage(DataItemType.CompiledType);
		}
		if (DataItemType.IsPrimitive || DataItemType == BuiltinDataType.String)
		{
			return new AtomicDataItemStorage(DataItemType.CompiledType);
		}
		if (DataItemType.IsArray && DataItemType.GetArrayRank() == 1)
		{
			return new ArrayDataItemStorage(DataItemType.CompiledType);
		}
		if (DataItemType.IsValueType)
		{
			return new AssignableDataItemStorage(DataItemType.CompiledType);
		}
		if (DataItemType.IsClass || DataItemType.IsInterface)
		{
			return new AtomicDataItemStorage(DataItemType.CompiledType);
		}
		throw new NotSupportedException();
	}
}
