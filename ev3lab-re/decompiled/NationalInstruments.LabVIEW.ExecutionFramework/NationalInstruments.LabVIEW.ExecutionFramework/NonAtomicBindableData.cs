namespace NationalInstruments.LabVIEW.ExecutionFramework;

public abstract class NonAtomicBindableData<T> : IBindableData
{
	protected const uint BindingMask = 1u;

	private object _diagramLock;

	private object _propertyLock;

	private T _diagramValue;

	private T _propertyValue;

	private uint _dirty;

	public string Name { get; set; }

	public T PropertyValue
	{
		get
		{
			if (_propertyValue == null)
			{
				return default;
			}
			lock (_propertyLock)
			{
				T destination = default;
				AssignmentHelper(ref destination, _propertyValue);
				return destination;
			}
		}
		set
		{
			lock (_propertyLock)
			{
				lock (_diagramLock)
				{
					AssignmentHelper(ref _diagramValue, value);
					AssignmentHelper(ref _propertyValue, value);
					_dirty = uint.MaxValue;
				}
			}
		}
	}

	public bool ShouldUpdateBinding()
	{
		if ((_dirty & 1) == 0)
		{
			return false;
		}
		lock (_propertyLock)
		{
			lock (_diagramLock)
			{
				AssignmentHelper(ref _propertyValue, _diagramValue);
				_dirty &= 4294967294u;
			}
		}
		return true;
	}

	protected NonAtomicBindableData()
	{
		_diagramLock = new object();
		_propertyLock = new object();
	}

	public void DiagramWrite(T value)
	{
		lock (_diagramLock)
		{
			AssignmentHelper(ref _diagramValue, value);
			_dirty = uint.MaxValue;
		}
	}

	public void DiagramRead(ref T value, uint dirtyMask)
	{
		if ((_dirty & dirtyMask) == 0 && dirtyMask != 0)
		{
			return;
		}
		if (_diagramValue == null)
		{
			value = default;
			return;
		}
		lock (_diagramLock)
		{
			_dirty &= ~dirtyMask;
			AssignmentHelper(ref value, _diagramValue);
		}
	}

	public T DiagramReadAlways()
	{
		T value = default;
		DiagramRead(ref value, 0u);
		return value;
	}

	protected abstract void AssignmentHelper(ref T destination, T source);
}
