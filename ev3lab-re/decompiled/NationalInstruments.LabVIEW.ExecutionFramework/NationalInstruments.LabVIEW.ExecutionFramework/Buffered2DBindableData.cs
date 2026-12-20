using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class Buffered2DBindableData<T> : IBindableData
{
	private HistoryBuffer2D<T> _diagramBuffer;

	private bool _dirty;

	private HistoryBuffer2D<T> _propertyValue;

	private bool _propertyRead;

	public string Name { get; set; }

	public I2DHistoryBuffer<T> PropertyValue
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
				_propertyValue = new HistoryBuffer2D<T>(_diagramBuffer.Capacity);
			}
			_diagramBuffer.UpdateFrom(value);
			_propertyValue.UpdateFrom(value);
			_dirty = true;
			_propertyRead = false;
		}
	}

	public Buffered2DBindableData(int capacity)
	{
		_diagramBuffer = new HistoryBuffer2D<T>(capacity);
		_propertyValue = new HistoryBuffer2D<T>(capacity);
		_propertyRead = false;
	}

	public bool ShouldUpdateBinding()
	{
		if (_dirty)
		{
			if (_propertyRead)
			{
				_propertyValue = HistoryBuffer2D<T>.CloneVerifiers(_propertyValue);
			}
			_dirty = false;
			_propertyValue.UpdateFrom(_diagramBuffer);
			_propertyRead = false;
			return true;
		}
		return false;
	}

	public T[] Diagram1DRead()
	{
		return null;
	}

	public T[,] Diagram2DRead()
	{
		return null;
	}

	public void Diagram1DWrite(T[] value)
	{
		_diagramBuffer.Append1D(value);
		_dirty = true;
	}

	public void Diagram2DWrite(T[,] value)
	{
		_diagramBuffer.Append(value);
		_dirty = true;
	}
}
