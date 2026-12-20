using System;
using System.ComponentModel;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.SourceModel.PropertyEditing;

public class NumericProperty : PropertyEntry
{
	private string _propertyName;

	private NumericRepresentation _representation;

	private IPropertyValueEditorRegistry _registry;

	private PropertyValueEditor _editor;

	public override string PropertyName => _propertyName;

	public override string DisplayName => _propertyName;

	public override bool IsReadOnly => false;

	public override Type PropertyType => _representation switch
	{
		NumericRepresentation.Double => typeof(double), 
		NumericRepresentation.I16 => typeof(short), 
		NumericRepresentation.I32 => typeof(int), 
		NumericRepresentation.I64 => typeof(long), 
		NumericRepresentation.I8 => typeof(sbyte), 
		NumericRepresentation.Single => typeof(float), 
		NumericRepresentation.U16 => typeof(ushort), 
		NumericRepresentation.U32 => typeof(uint), 
		NumericRepresentation.U64 => typeof(ulong), 
		NumericRepresentation.U8 => typeof(byte), 
		_ => throw new NotSupportedException("Unsupported representation"), 
	};

	public override string CategoryName => "Behavior";

	public override EditorBrowsableState Browsable => EditorBrowsableState.Always;

	public override PropertyValueEditor PropertyValueEditor
	{
		get
		{
			if (_editor == null)
			{
				_editor = _registry.GetPropertyValueEditorForType(PropertyType);
			}
			return _editor;
		}
	}

	public NumericProperty(string propertyName, NumericRepresentation representation, IPropertyValueEditorRegistry registry)
	{
		_propertyName = propertyName;
		_representation = representation;
		_registry = registry;
	}
}
