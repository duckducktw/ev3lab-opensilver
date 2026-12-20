using System;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class BufferedBindableData<T> : IBindableData
{
	private HistoryBuffer<T> _diagramBuffer;

	private bool _dirty;

	private HistoryBuffer<T> _propertyValue;

	private bool _propertyRead;

	public string Name { get; set; }

	public IHistoryBuffer<T> PropertyValue
	{
		get
		{
			_propertyRead = true;
			return _propertyValue;
		}
		set
		{
			if (_propertyRead)
			{
				_propertyValue = new HistoryBuffer<T>(_diagramBuffer.Capacity);
			}
			_diagramBuffer.UpdateFrom(value);
			_propertyValue.UpdateFrom(value);
			_dirty = true;
			_propertyRead = false;
		}
	}

	public BufferedBindableData(int capacity)
	{
		_diagramBuffer = new HistoryBuffer<T>(capacity);
		_propertyValue = new HistoryBuffer<T>(capacity);
		_propertyRead = false;
	}

	public bool ShouldUpdateBinding()
	{
		if (_dirty)
		{
			if (_propertyRead)
			{
				_propertyValue = HistoryBuffer<T>.CloneVerifiers(_propertyValue);
			}
			_dirty = false;
			_propertyValue.UpdateFrom(_diagramBuffer);
			_propertyRead = false;
			return true;
		}
		return false;
	}

	public T DiagramRead()
	{
		if (_diagramBuffer.TotalCount != 0)
		{
			return _diagramBuffer[Math.Min(_diagramBuffer.TotalCount, _diagramBuffer.Capacity) - 1];
		}
		return default;
	}

	public T[] DiagramArrayRead()
	{
		return null;
	}

	public void DiagramWrite(T value)
	{
		_diagramBuffer.Append(value);
		_dirty = true;
	}

	public void DiagramArrayWrite(T[] value)
	{
		_diagramBuffer.Append(value);
		_dirty = true;
	}
}
