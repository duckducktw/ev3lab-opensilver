using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class ScaleObserverBase<TScale> : GraphComponentObserver<TScale>, IScaleObserver, IGraphComponentObserver, IScale, IProxy<IScale>, IEquatable<IScale> where TScale : class, IScale
{
	private IWeakEventListener<IDataMapper> _privateBackingFieldForProperty_DataMapperChangedListener;

	private EventHandler _invalidated;

	private IWeakEventListener<IDataMapper> DataMapperChangedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DataMapperChangedListener, null))
			{
				DataMapperChangedListener = WeakEvent.CreateDataMapperChangedListener(OnDataMapperChanged);
			}
			return _privateBackingFieldForProperty_DataMapperChangedListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IDataMapper>>.Default.Equals(_privateBackingFieldForProperty_DataMapperChangedListener, value))
			{
				_privateBackingFieldForProperty_DataMapperChangedListener = value;
			}
		}
	}

	public TScale Scale => Component;

	public object Label
	{
		get
		{
			TScale scale = Scale;
			return scale.Label;
		}
		set
		{
			TScale scale = Scale;
			scale.Label = value;
		}
	}

	public DataTemplate LabelTemplate
	{
		get
		{
			TScale scale = Scale;
			return scale.LabelTemplate;
		}
		set
		{
			TScale scale = Scale;
			scale.LabelTemplate = value;
		}
	}

	public Visibility Visibility
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			TScale scale = Scale;
			return scale.Visibility;
		}
		set
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			TScale scale = Scale;
			scale.Visibility = value;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Member not supported.")]
	bool IProxy<IScale>.CanUpdate => false;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Available through observer-specific Scale property.")]
	IScale IProxy<IScale>.Value => Scale;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "By design")]
	public event EventHandler Invalidated
	{
		add
		{
			_invalidated = (EventHandler)Delegate.Combine(_invalidated, value);
		}
		remove
		{
			_invalidated = (EventHandler)Delegate.Remove(_invalidated, value);
		}
	}

	protected ScaleObserverBase(IGraphBase parent, TScale component, params string[] componentProperties)
		: base(parent, component, componentProperties)
	{
		EventHandler invalidated = (object s, EventArgs e) =>
		{
			OnEvent("Invalidated", e);
		};
		_invalidated = invalidated;
		Scale.Invalidated += OnScaleInvalidated;
		IDataMapper dataMapper = GetDataMapper();
		DataMapperChangedListener.Add(dataMapper);
	}

	public bool Equals(IScale other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		IScale objB = Proxy.Unwrap(other);
		return object.ReferenceEquals(Scale, objB);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as IScale);
	}

	public override int GetHashCode()
	{
		TScale scale = Scale;
		return scale.GetHashCode();
	}

	protected override void OnComponentChanged(TScale oldValue, TScale newValue)
	{
		base.OnComponentChanged(oldValue, newValue);
		oldValue.Invalidated -= OnScaleInvalidated;
		newValue.Invalidated += OnScaleInvalidated;
		IDataMapper dataMapper = oldValue.GetDataMapper(GraphParent);
		IDataMapper dataMapper2 = newValue.GetDataMapper(GraphParent);
		DataMapperChangedListener.Replace(dataMapper, dataMapper2);
		OnObserverPropertyChanged("Scale");
	}

	public IDataMapper GetDataMapper()
	{
		return GetDataMapper(GraphParent);
	}

	public IDataMapper GetDataMapper(object context)
	{
		TScale scale = Scale;
		return scale.GetDataMapper(context);
	}

	public void Clean(ScalePresenter presenter)
	{
		TScale scale = Scale;
		scale.Clean(presenter);
	}

	public void Present(ScalePresenter presenter)
	{
		TScale scale = Scale;
		scale.Present(presenter);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Member not supported.")]
	void IProxy<IScale>.Update(IScale value)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	private void OnScaleInvalidated(object sender, EventArgs e)
	{
		_invalidated(this, e);
	}

	private void OnDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		OnEvent("DataMapper", e);
	}
}
