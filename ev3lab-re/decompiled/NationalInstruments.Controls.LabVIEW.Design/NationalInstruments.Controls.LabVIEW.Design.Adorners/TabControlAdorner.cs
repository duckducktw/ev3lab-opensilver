using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class TabControlAdorner : UserControl
{
	private FrameworkElement _adornedElement;

	public static readonly DependencyProperty MultipleTabsProperty = DependencyProperty.Register("MultipleTabs", typeof(bool), typeof(TabControlAdorner), new PropertyMetadata((object)true));




	public FrameworkElement AdornedElement
	{
		get
		{
			return _adornedElement;
		}
		set
		{
			_adornedElement = value;
		}
	}

	private TabControlModelElement Proxy => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)AdornedElement) as TabControlModelElement;

	public bool MultipleTabs
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(MultipleTabsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MultipleTabsProperty, (object)value);
		}
	}

	public TabControlAdorner()
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
	}

	public TabControlAdorner(FrameworkElement el)
	{
		_adornedElement = el;
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
	}

	internal void MoveUp(object sender, ActivateEventArgs e)
	{
		int selectedIndex = ((TabControl)(object)_adornedElement).SelectedIndex;
		if (Proxy.MoveUp(selectedIndex))
		{
			((TabControl)(object)_adornedElement).SelectedIndex = selectedIndex - 1;
		}
	}

	internal void MoveDown(object sender, ActivateEventArgs e)
	{
		int selectedIndex = ((TabControl)(object)_adornedElement).SelectedIndex;
		if (Proxy.MoveDown(selectedIndex))
		{
			((TabControl)(object)_adornedElement).SelectedIndex = selectedIndex + 1;
		}
	}

	internal void Add(object sender, ActivateEventArgs e)
	{
		int selectedIndex = ((TabControl)(object)_adornedElement).SelectedIndex;
		if (Proxy.Add(selectedIndex))
		{
			((TabControl)(object)_adornedElement).SelectedIndex = selectedIndex + 1;
		}
		MultipleTabs = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(TabControl)(object)_adornedElement).Items).Count > 1;
	}

	internal void Remove(object sender, ActivateEventArgs e)
	{
		int selectedIndex = ((TabControl)(object)_adornedElement).SelectedIndex;
		if (Proxy.Remove(selectedIndex) && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(_adornedElement as TabControl)).Items).Count > 1 && ((TabControl)(object)_adornedElement).SelectedIndex > 0)
		{
			((TabControl)(object)_adornedElement).SelectedIndex = selectedIndex - 1;
		}
		MultipleTabs = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(TabControl)(object)_adornedElement).Items).Count > 1;
	}

	internal void Next(object sender, ActivateEventArgs e)
	{
		TabControl tabControl = (TabControl)(object)_adornedElement;
		int selectedIndex = tabControl.SelectedIndex;
		int count = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)tabControl).Items).Count;
		if (selectedIndex <= count - 2)
		{
			tabControl.SelectedIndex = selectedIndex + 1;
		}
		else
		{
			tabControl.SelectedIndex = 0;
		}
	}

	internal void Prev(object sender, ActivateEventArgs e)
	{
		TabControl tabControl = (TabControl)(object)_adornedElement;
		int selectedIndex = tabControl.SelectedIndex;
		_ = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)tabControl).Items).Count;
		if (selectedIndex > 0)
		{
			tabControl.SelectedIndex = selectedIndex - 1;
		}
		else
		{
			tabControl.SelectedIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)tabControl).Items).Count - 1;
		}
	}

	[DebuggerNonUserCode]
	static TabControlAdorner()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
