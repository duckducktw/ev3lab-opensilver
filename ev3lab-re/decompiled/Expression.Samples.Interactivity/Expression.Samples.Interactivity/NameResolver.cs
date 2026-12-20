using System;
using System.Windows;

namespace Expression.Samples.Interactivity;

internal sealed class NameResolver
{
	private string name;

	private FrameworkElement nameScopeReferenceElement;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			DependencyObject oldObject = Object;
			name = value;
			UpdateObjectFromName(oldObject);
		}
	}

	public DependencyObject Object
	{
		get
		{
			if (string.IsNullOrEmpty(Name) && HasAttempedResolve)
			{
				return (DependencyObject)(object)NameScopeReferenceElement;
			}
			return ResolvedObject;
		}
	}

	public FrameworkElement NameScopeReferenceElement
	{
		get
		{
			return nameScopeReferenceElement;
		}
		set
		{
			FrameworkElement oldNameScopeReference = NameScopeReferenceElement;
			nameScopeReferenceElement = value;
			OnNameScopeReferenceElementChanged(oldNameScopeReference);
		}
	}

	private FrameworkElement ActualNameScopeReferenceElement
	{
		get
		{
			if (NameScopeReferenceElement == null || !NameScopeReferenceElement.IsLoaded())
			{
				return null;
			}
			return GetActualNameScopeReference(NameScopeReferenceElement);
		}
	}

	private DependencyObject ResolvedObject { get; set; }

	private bool PendingReferenceElementLoad { get; set; }

	private bool HasAttempedResolve { get; set; }

	public event EventHandler<NameResolvedEventArgs> ResolvedElementChanged;

	private void OnNameScopeReferenceElementChanged(FrameworkElement oldNameScopeReference)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (PendingReferenceElementLoad)
		{
			oldNameScopeReference.Loaded -= OnNameScopeReferenceLoaded;
			PendingReferenceElementLoad = false;
		}
		HasAttempedResolve = false;
		UpdateObjectFromName(Object);
	}

	private void UpdateObjectFromName(DependencyObject oldObject)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		DependencyObject resolvedObject = null;
		ResolvedObject = null;
		if (NameScopeReferenceElement != null)
		{
			if (!NameScopeReferenceElement.IsLoaded())
			{
				NameScopeReferenceElement.Loaded += OnNameScopeReferenceLoaded;
				PendingReferenceElementLoad = true;
				return;
			}
			if (!string.IsNullOrEmpty(Name))
			{
				FrameworkElement actualNameScopeReferenceElement = ActualNameScopeReferenceElement;
				if (actualNameScopeReferenceElement != null)
				{
					object obj = actualNameScopeReferenceElement.FindName(Name);
					resolvedObject = (DependencyObject)((obj is DependencyObject) ? obj : null);
				}
			}
		}
		HasAttempedResolve = true;
		ResolvedObject = resolvedObject;
		if (oldObject != Object)
		{
			OnObjectChanged(oldObject, Object);
		}
	}

	private void OnObjectChanged(DependencyObject oldTarget, DependencyObject newTarget)
	{
		if (ResolvedElementChanged != null)
		{
			ResolvedElementChanged(this, new NameResolvedEventArgs(oldTarget, newTarget));
		}
	}

	private FrameworkElement GetActualNameScopeReference(FrameworkElement initialReferenceElement)
	{
		FrameworkElement val = initialReferenceElement;
		if (IsNameScope(initialReferenceElement))
		{
			DependencyObject parent = initialReferenceElement.Parent;
			val = (FrameworkElement)(((object)((parent is FrameworkElement) ? parent : null)) ?? ((object)val));
		}
		return val;
	}

	private bool IsNameScope(FrameworkElement frameworkElement)
	{
		DependencyObject parent = frameworkElement.Parent;
		FrameworkElement val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		if (val != null)
		{
			object obj = val.FindName(Name);
			return obj != null;
		}
		return false;
	}

	private void OnNameScopeReferenceLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		PendingReferenceElementLoad = false;
		NameScopeReferenceElement.Loaded -= OnNameScopeReferenceLoaded;
		UpdateObjectFromName(Object);
	}
}
