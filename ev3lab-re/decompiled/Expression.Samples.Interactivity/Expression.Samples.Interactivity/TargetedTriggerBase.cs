using System;
using System.Windows;
using System.Windows.Interactivity;

namespace Expression.Samples.Interactivity;

public abstract class TargetedTriggerBase : TriggerBase<DependencyObject>
{
	public static readonly DependencyProperty SourceNameProperty = DependencyProperty.Register("SourceName", typeof(string), typeof(TargetedTriggerBase), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleSourceNameChanged));

	private NameResolver sourceNameResolver;

	public string SourceName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SourceNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceNameProperty, (object)value);
		}
	}

	private bool IsSourceChangedRegistered { get; set; }

	protected object SourceObject { get; private set; }

	public TargetedTriggerBase()
	{
		sourceNameResolver = new NameResolver();
	}

	protected virtual void OnSourceObjectAttached()
	{
	}

	protected virtual void OnSourceObjectDetaching()
	{
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		DependencyObject val = AssociatedObject;
		Behavior behavior = val as Behavior;
		FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
		RegisterSourceChanged();
		if (behavior != null)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				UpdateSourceFromBehavior(behavior);
			}));
		}
		else if (val2 != null)
		{
			sourceNameResolver.NameScopeReferenceElement = val2;
		}
		else
		{
			UpdateSource(null);
		}
	}

	private void RegisterSourceChanged()
	{
		if (!IsSourceChangedRegistered)
		{
			sourceNameResolver.ResolvedElementChanged += HandleResolvedElementChanged;
			IsSourceChangedRegistered = true;
		}
	}

	private void UpdateSourceFromBehavior(IAttachedObject obj)
	{
		NameResolver nameResolver = sourceNameResolver;
		DependencyObject val = obj.AssociatedObject;
		nameResolver.NameScopeReferenceElement = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
	}

	private void HandleResolvedElementChanged(object sender, NameResolvedEventArgs e)
	{
		UpdateSource(e.NewObject);
	}

	private static void HandleSourceNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((TargetedTriggerBase)(object)sender).OnSourceNameChanged(e);
	}

	private void UpdateSource(object newSource)
	{
		if (newSource != SourceObject)
		{
			if (SourceObject != null)
			{
				OnSourceObjectDetaching();
			}
			SourceObject = newSource;
			if (SourceObject != null)
			{
				OnSourceObjectAttached();
			}
		}
	}

	protected virtual void OnSourceNameChanged(DependencyPropertyChangedEventArgs e)
	{
		sourceNameResolver.Name = SourceName;
	}

	static TargetedTriggerBase()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
	}
}
public abstract class TargetedTriggerBase<T> : TargetedTriggerBase where T : class
{
	protected T Source { get; private set; }

	protected virtual void OnSourceAttached()
	{
	}

	protected virtual void OnSourceDetaching()
	{
	}

	protected override void OnSourceObjectAttached()
	{
		base.OnSourceObjectAttached();
		UpdateSource(SourceObject as T);
	}

	private void UpdateSource(T newSource)
	{
		if (!object.Equals(newSource, Source))
		{
			if (Source != null)
			{
				OnSourceDetaching();
			}
			Source = newSource;
			if (SourceObject != null)
			{
				OnSourceAttached();
			}
		}
	}

	protected override void OnSourceObjectDetaching()
	{
		base.OnSourceObjectDetaching();
		if (Source != null)
		{
			OnSourceDetaching();
		}
		Source = null;
	}
}
