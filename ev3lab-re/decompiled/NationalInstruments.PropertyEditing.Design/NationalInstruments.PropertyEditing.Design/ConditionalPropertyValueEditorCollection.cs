using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public sealed class ConditionalPropertyValueEditorCollection : ICollection<Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView>>, IEnumerable<Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView>>, IEnumerable
{
	private List<Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView>> _importedEditors = new List<Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView>>();

	private readonly SortedDictionary<Type, List<Lazy<ConditionalPropertyValueEditor>>> _availableEditors = new SortedDictionary<Type, List<Lazy<ConditionalPropertyValueEditor>>>(new ConditionalPropertyValueEditorCollectionTypeCompared());

	private bool _changed;

	public int Count => _importedEditors.Count;

	public bool IsReadOnly => false;

	public void Add(Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView> item)
	{
		_importedEditors.Add(item);
		_changed = true;
	}

	public void Clear()
	{
		_importedEditors.Clear();
		_changed = true;
	}

	public bool Contains(Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView> item)
	{
		return _importedEditors.Contains(item);
	}

	public void CopyTo(Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView>[] array, int arrayIndex)
	{
		_importedEditors.CopyTo(array, arrayIndex);
	}

	public bool Remove(Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView> item)
	{
		if (_importedEditors.Remove(item))
		{
			_changed = true;
			return true;
		}
		return false;
	}

	public IEnumerator<Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView>> GetEnumerator()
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
		foreach (Type key in _availableEditors.Keys)
		{
			if (!key.IsAssignableFrom(t))
			{
				continue;
			}
			foreach (Lazy<ConditionalPropertyValueEditor> item in _availableEditors[key])
			{
				if (item.Value.SupportsPropertyType(t))
				{
					return item.Value.PropertyValueEditor;
				}
			}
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
		foreach (Lazy<ConditionalPropertyValueEditor, IConditionalPropertyValueEditorMetadataView> importedEditor in _importedEditors)
		{
			foreach (Type item in importedEditor.Metadata.SupportedPropertyType)
			{
				_availableEditors.TryGetValue(item, out var value);
				if (value == null)
				{
					value = new List<Lazy<ConditionalPropertyValueEditor>>();
					_availableEditors[item] = value;
				}
				value.Add(importedEditor);
			}
		}
		_changed = false;
	}
}
