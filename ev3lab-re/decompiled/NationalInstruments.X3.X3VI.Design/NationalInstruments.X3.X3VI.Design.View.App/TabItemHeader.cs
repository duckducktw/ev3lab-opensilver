using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View.App;

public partial class TabItemHeader : UserControl
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(TabItemHeader), (PropertyMetadata)null);

	public static readonly DependencyProperty DirtyDotVisibilityProperty = DependencyProperty.Register("DirtyDotVisibility", typeof(Visibility), typeof(TabItemHeader), new PropertyMetadata((object)(Visibility)0));

	public static readonly DependencyProperty CloseButtonVisibilityProperty = DependencyProperty.Register("CloseButtonVisibility", typeof(Visibility), typeof(TabItemHeader), new PropertyMetadata((object)(Visibility)0));






	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public Visibility DirtyDotVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(DirtyDotVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(DirtyDotVisibilityProperty, (object)value);
		}
	}

	public Visibility CloseButtonVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(CloseButtonVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(CloseButtonVisibilityProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler Click
	{
		add
		{
			((ButtonBase)_button).Click += value;
		}
		remove
		{
			((ButtonBase)_button).Click -= value;
		}
	}

	public TabItemHeader()
	{
		InitializeComponent();
		((FrameworkElement)LayoutRoot).DataContext = this;
	}

	[DebuggerNonUserCode]
	static TabItemHeader()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
	}
}
