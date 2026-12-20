using System.Collections.Generic;
using System.Threading;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class AtomicBindableData<T> : IBindableData
{
	private T _diagramValue;

	private T _propertyValue;

	private IEqualityComparer<T> _equalityComparer;

	private bool _dirty;

	public string Name { get; set; }

	public T PropertyValue
	{
		get
		{
			return _propertyValue;
		}
		set
		{
			_diagramValue = value;
			_propertyValue = value;
			Thread.MemoryBarrier();
			_dirty = true;
		}
	}

	public T DiagramValue
	{
		get
		{
			return _diagramValue;
		}
		set
		{
			_diagramValue = value;
		}
	}

	public AtomicBindableData(IEqualityComparer<T> equalityComparer)
	{
		_equalityComparer = equalityComparer;
	}

	public bool ShouldUpdateBinding()
	{
		if (!_dirty)
		{
			_dirty = !_equalityComparer.Equals(_propertyValue, _diagramValue);
		}
		if (_dirty)
		{
			_dirty = false;
			Thread.MemoryBarrier();
			_propertyValue = _diagramValue;
			return true;
		}
		return false;
	}
}
