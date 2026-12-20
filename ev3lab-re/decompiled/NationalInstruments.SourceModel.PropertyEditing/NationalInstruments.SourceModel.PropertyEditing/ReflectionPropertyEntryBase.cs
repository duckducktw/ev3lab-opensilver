using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.PropertyEditing;

public abstract class ReflectionPropertyEntryBase : PropertyEntry
{
	private static Dictionary<string, PropertyValueEditor> _editorCache = new Dictionary<string, PropertyValueEditor>();

	private EditorBrowsableState? _browsable;

	private CategoryAttribute _category;

	private IPropertyMetadataProvider _propertyMetadata;

	public override string CategoryName
	{
		get
		{
			if (_category == null)
			{
				_category = GetCategory(MemberInfo);
			}
			return _category.Category;
		}
	}

	public override EditorBrowsableState Browsable
	{
		get
		{
			if (!_browsable.HasValue)
			{
				_browsable = GetBrowsableState();
			}
			return _browsable.Value;
		}
	}

	public override PropertyValueEditor PropertyValueEditor
	{
		get
		{
			return GetCustomEditor() ?? base.PropertyValueEditor;
		}
		set
		{
			base.PropertyValueEditor = value;
		}
	}

	protected abstract MemberInfo MemberInfo { get; }

	protected ReflectionPropertyEntryBase(IPropertyMetadataProvider propertyMetadata)
	{
		_propertyMetadata = propertyMetadata;
	}

	[Todo("jpeters", "At some point we should just junk the default implementation in the 'else' case.")]
	private T GetAttribute<T>() where T : Attribute
	{
		if (_propertyMetadata != null)
		{
			return _propertyMetadata.GetCustomAttribute(MemberInfo.ReflectedType, MemberInfo, typeof(T)) as T;
		}
		return Attribute.GetCustomAttribute(MemberInfo, typeof(T), inherit: true) as T;
	}

	private EditorBrowsableState GetBrowsableState()
	{
		return GetAttribute<EditorBrowsableAttribute>()?.State ?? EditorBrowsableState.Always;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Intentionally swallowing exceptions from loading a type and creating a type, TODO JPeters")]
	private PropertyValueEditor GetCustomEditor()
	{
		PropertyEditorAttribute attribute = GetAttribute<PropertyEditorAttribute>();
		if (attribute != null)
		{
			if (!_editorCache.TryGetValue(attribute.EditorAssemblyQualifedName, out var value))
			{
				string editorAssemblyQualifedName = attribute.EditorAssemblyQualifedName;
				try
				{
					Type type = Type.GetType(editorAssemblyQualifedName);
					value = (PropertyValueEditor)Activator.CreateInstance(type);
					_editorCache.Add(editorAssemblyQualifedName, value);
				}
				catch
				{
				}
			}
			return value;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "mi", Justification = "TODO")]
	private CategoryAttribute GetCategory(MemberInfo mi)
	{
		CategoryAttribute categoryAttribute = GetAttribute<CategoryAttribute>();
		if (categoryAttribute == null)
		{
			categoryAttribute = CategoryAttribute.Default;
		}
		return categoryAttribute;
	}
}
