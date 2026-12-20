using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public sealed class TypeBasedPropertyValueEditorCollection : ICollection<Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView>>, IEnumerable<Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView>>, IEnumerable
{
	private readonly List<Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView>> _importedEditors = new List<Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView>>();

	private readonly Dictionary<Type, Lazy<PropertyValueEditor>> _availableEditors = new Dictionary<Type, Lazy<PropertyValueEditor>>();

	private bool _changed;

	public int Count => _importedEditors.Count;

	public bool IsReadOnly => false;

	public void Add(Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView> item)
	{
		_importedEditors.Add(item);
		_changed = true;
	}

	public void Clear()
	{
		_importedEditors.Clear();
		_changed = true;
	}

	public bool Contains(Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView> item)
	{
		return _importedEditors.Contains(item);
	}

	public void CopyTo(Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView>[] array, int arrayIndex)
	{
		_importedEditors.CopyTo(array, arrayIndex);
	}

	public bool Remove(Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView> item)
	{
		if (_importedEditors.Remove(item))
		{
			_changed = true;
			return true;
		}
		return false;
	}

	public IEnumerator<Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView>> GetEnumerator()
	{
		return _importedEditors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public PropertyValueEditor GetPropertyValueEditorForType(Type t)
	{
		BuildTypeLookup();
		if (_availableEditors.TryGetValue(t, out var value))
		{
			return value.Value;
		}
		return null;
	}

	private void BuildTypeLookup()
	{
		if (!_changed)
		{
			return;
		}
		_availableEditors.Clear();
		foreach (Lazy<PropertyValueEditor, ITypeBasedPropertyValueEditorMetadataView> importedEditor in _importedEditors)
		{
			foreach (Type item in importedEditor.Metadata.SupportedPropertyType)
			{
				_availableEditors[item] = importedEditor;
			}
		}
		_changed = false;
	}
}
