using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[Export(typeof(ObjectIDFactory))]
[PartCreationPolicy(CreationPolicy.Shared)]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
public sealed class ObjectIDFactory
{
	private Dictionary<WeakReference, int> _idMap = new Dictionary<WeakReference, int>();

	private int _nextID;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public int GetObjectID(object o)
	{
		if (o == null)
		{
			throw new ArgumentException("Cannot get object ID for null", "o");
		}
		WeakReference weakReference = _idMap.Keys.FirstOrDefault((WeakReference key) => key.Target == o);
		if (weakReference != null)
		{
			return _idMap[weakReference];
		}
		_idMap.Add(new WeakReference(o), _nextID);
		return _nextID++;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	public string GetSerializableObjectID(object o)
	{
		return GetObjectID(o).ToString(CultureInfo.InvariantCulture);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public object GetObjectFromID(int id)
	{
		foreach (KeyValuePair<WeakReference, int> item in _idMap)
		{
			if (item.Value == id)
			{
				return item.Key.Target;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public object GetObjectFromID(string serializedID)
	{
		if (int.TryParse(serializedID, out var result))
		{
			return GetObjectFromID(result);
		}
		return null;
	}
}
