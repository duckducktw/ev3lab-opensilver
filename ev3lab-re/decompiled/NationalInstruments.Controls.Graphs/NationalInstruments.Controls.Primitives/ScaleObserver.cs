using System.Collections.Generic;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives;

public class ScaleObserver : ScaleObserverBase<IScale>
{
	private IWeakEventListener<INotifyCollectionChanging> _privateBackingFieldForProperty_AllScalesChangingListener;

	private static readonly string[] _componentProperties = new string[1] { NationalInstruments.Controls.Primitives.Scale.VisibilityProperty.GetName(typeof(Scale)) };

	private IWeakEventListener<INotifyCollectionChanging> AllScalesChangingListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_AllScalesChangingListener, null))
			{
				AllScalesChangingListener = WeakEvent.CreateCollectionChangingListener(OnAllScalesChanging);
			}
			return _privateBackingFieldForProperty_AllScalesChangingListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<INotifyCollectionChanging>>.Default.Equals(_privateBackingFieldForProperty_AllScalesChangingListener, value))
			{
				_privateBackingFieldForProperty_AllScalesChangingListener = value;
			}
		}
	}

	protected IQueryableGraph QueryableParent => GraphParent.AssertType<IQueryableGraph>(new string[0]);

	public ScaleObserver(IQueryableGraph parent, IScale component)
		: this(parent, component, _componentProperties)
	{
	}

	protected ScaleObserver(IQueryableGraph parent, IScale component, params string[] componentProperties)
		: base((IGraphBase)parent, component, componentProperties)
	{
		AllScalesChangingListener.Add(QueryableParent.AllScales);
	}

	protected virtual void UpdateIsValid()
	{
		IsValid = QueryableParent.AllScales.Contains(Scale);
	}

	internal void UpdateScale(IScale scale)
	{
		Component = scale;
		UpdateIsValid();
	}

	private void OnAllScalesChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(UpdateIsValid);
	}
}
