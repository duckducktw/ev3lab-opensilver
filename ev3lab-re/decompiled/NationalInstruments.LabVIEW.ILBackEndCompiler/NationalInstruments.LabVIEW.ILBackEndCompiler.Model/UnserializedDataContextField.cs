using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class UnserializedDataContextField : DataContextField, IStackObject
{
	internal delegate void LoadInitialValue(ILGeneratorWrapper gen);

	private LoadInitialValue _loadInitialValue;

	internal IDataType DataType { get; private set; }

	internal FieldBuilder FieldBuilder { get; private set; }

	internal UnserializedDataContextField(VirtualInstrument parent, string name, IDataType dataType, LoadInitialValue loadValueDelegate)
		: base(parent, MakeNameUnique(parent, name), null)
	{
		DataType = dataType;
		_loadInitialValue = loadValueDelegate;
	}

	internal UnserializedDataContextField(VirtualInstrument parent, string name, IDataType dataType)
		: this(parent, name, dataType, null)
	{
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		generator.LoadDataContextOntoStack();
		generator.Emit(OpCodes.Ldfld, FieldBuilder);
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		generator.LoadDataContextOntoStack();
		generator.Emit(OpCodes.Ldflda, FieldBuilder);
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		LocalStackObject localStackObject = new LocalStackObject(DataType);
		localStackObject.StoreFromStack(generator);
		generator.LoadDataContextOntoStack();
		localStackObject.LoadOnStack(generator);
		generator.Emit(OpCodes.Stfld, FieldBuilder);
	}

	public IDataType GetStackType()
	{
		return DataType;
	}

	internal override void DefineMembers(TypeBuilder dataContext)
	{
		dataContext.VerifyArgumentIsNotNull("dataContext");
		string text = Name.CamelCaseString();
		FieldBuilder = dataContext.DefineField("_" + text, DataType.CompiledType, FieldAttributes.Assembly);
	}

	internal override void GenerateInitialization(ILGeneratorWrapper gen)
	{
		gen.Emit(OpCodes.Ldarg_0);
		if (_loadInitialValue != null)
		{
			_loadInitialValue(gen);
		}
		else
		{
			gen.EmitLoadDefaultValue(DataType);
		}
		gen.Emit(OpCodes.Stfld, FieldBuilder);
	}

	private static string MakeNameUnique(VirtualInstrument vi, string name)
	{
		string text = "_" + name.CamelCaseString();
		string text2 = text + vi.GetNextDataContextFieldCount().ToString(CultureInfo.InvariantCulture);
		if (vi.DataContextFieldsLookup == null)
		{
			vi.DataContextFieldsLookup = new HashSet<string>(vi.DataContextFields.Select((DataContextField t) => t.Name));
		}
		while (vi.DataContextFieldsLookup.Contains(text2))
		{
			text2 = text + vi.GetNextDataContextFieldCount().ToString(CultureInfo.InvariantCulture);
		}
		return text2;
	}
}
