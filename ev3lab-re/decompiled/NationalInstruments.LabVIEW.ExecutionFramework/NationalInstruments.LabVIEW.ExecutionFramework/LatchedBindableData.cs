using System.Threading;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class LatchedBindableData : IBindableData
{
	private int _diagramValue;

	private int _propertyValue;

	private int _defaultValue;

	private bool _dirty;

	public string Name { get; set; }

	public bool PropertyValue
	{
		get
		{
			return _propertyValue != 0;
		}
		set
		{
			_diagramValue = (value ? 1 : 0);
			_propertyValue = _diagramValue;
			Thread.MemoryBarrier();
			_dirty = true;
		}
	}

	public LatchedBindableData(bool defaultValue)
	{
		_defaultValue = (defaultValue ? 1 : 0);
		_diagramValue = _defaultValue;
		_propertyValue = _defaultValue;
	}

	public bool ShouldUpdateBinding()
	{
		if (!_dirty)
		{
			_dirty = _propertyValue != _diagramValue;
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

	public bool DiagramRead()
	{
		return Interlocked.Exchange(ref _diagramValue, _defaultValue) != 0;
	}
}
