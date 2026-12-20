using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using Microsoft.Expression.Interactivity.Core;

namespace Expression.Samples.Interactivity;

public abstract class GoToStateBase : TargetedTriggerAction<FrameworkElement>
{
	private int currentStateIndex;

	public static readonly DependencyProperty UseTransitionsProperty = DependencyProperty.Register("UseTransitions", typeof(bool), typeof(GoToStateBase), new PropertyMetadata((object)true));

	public static readonly DependencyProperty LoopProperty = DependencyProperty.Register("Loop", typeof(bool), typeof(GoToStateBase), new PropertyMetadata((object)false));

	public bool UseTransitions
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(UseTransitionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UseTransitionsProperty, (object)value);
		}
	}

	protected int StateCount
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			foreach (VisualStateGroup item in TargetVSM)
			{
				foreach (VisualState state in item.States)
				{
					_ = state;
					num++;
				}
			}
			return num;
		}
	}

	protected int CurrentStateIndex => currentStateIndex;

	private FrameworkElement TargetElement => FindTargetElement(Target);

	private IList<VisualStateGroup> TargetVSM => FindVSM(Target);

	public bool Loop
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(LoopProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LoopProperty, (object)value);
		}
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		FrameworkElement targetElement = TargetElement;
		if (targetElement != null)
		{
			foreach (VisualStateGroup item in TargetVSM)
			{
				item.CurrentStateChanged += HandleStateChanged;
			}
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			OnAttached();
		}));
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		FrameworkElement targetElement = TargetElement;
		if (targetElement == null)
		{
			return;
		}
		foreach (VisualStateGroup item in TargetVSM)
		{
			item.CurrentStateChanged -= HandleStateChanged;
		}
	}

	private void HandleStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		int num = 0;
		foreach (VisualStateGroup item in TargetVSM)
		{
			foreach (VisualState state in item.States)
			{
				VisualState val = state;
				if (val == e.NewState)
				{
					currentStateIndex = num;
				}
				num++;
			}
		}
	}

	protected void GoToState(int targetIndex, bool useTransitions)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		FrameworkElement targetElement = TargetElement;
		if (targetElement == null)
		{
			return;
		}
		int num = 0;
		foreach (VisualStateGroup item in TargetVSM)
		{
			foreach (VisualState state in item.States)
			{
				VisualState val = state;
				if (num == targetIndex)
				{
					GoToState(targetElement, val.Name, useTransitions);
					break;
				}
				num++;
			}
		}
	}

	internal static FrameworkElement FindTargetElement(FrameworkElement element)
	{
		FrameworkElement val = element;
		while (val != null)
		{
			IList visualStateGroups = VisualStateManager.GetVisualStateGroups(val);
			if (visualStateGroups != null && visualStateGroups.Count > 0)
			{
				DependencyObject parent = val.Parent;
				Control val2 = (Control)(object)((parent is Control) ? parent : null);
				if (val2 != null)
				{
					return (FrameworkElement)(object)val2;
				}
				return val;
			}
			DependencyObject parent2 = val.Parent;
			val = (FrameworkElement)(object)((parent2 is FrameworkElement) ? parent2 : null);
		}
		return null;
	}

	internal static IList<VisualStateGroup> FindVSM(FrameworkElement element)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		FrameworkElement val = element;
		bool flag = false;
		List<VisualStateGroup> list = new List<VisualStateGroup>();
		while (val != null)
		{
			if (!flag)
			{
				IList visualStateGroups = VisualStateManager.GetVisualStateGroups(val);
				if (visualStateGroups != null && visualStateGroups.Count > 0)
				{
					foreach (VisualStateGroup item2 in visualStateGroups)
					{
						VisualStateGroup item = item2;
						list.Add(item);
					}
					return list;
				}
			}
			DependencyObject parent = val.Parent;
			val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
		return list;
	}

	internal static bool GoToState(FrameworkElement element, string stateName, bool useTransitions)
	{
		Control val = (Control)(object)((element is Control) ? element : null);
		if (val != null)
		{
			val.ApplyTemplate();
			return VisualStateManager.GoToState(val, stateName, useTransitions);
		}
		return ExtendedVisualStateManager.GoToElementState(element, stateName, useTransitions);
	}

	static GoToStateBase()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
	}
}
