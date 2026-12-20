using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class ScrollOverControl : UserControl
{




	public FrameworkElement MainUIElement
	{
		get
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_mainGrid).Children).Count > 0)
			{
				UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_mainGrid).Children)[0];
				return (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			}
			return null;
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_mainGrid).Children).Clear();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_mainGrid).Children).Add((UIElement)(object)value);
		}
	}

	public FrameworkElement ScrollOverUIElement
	{
		get
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_scrollOverGrid).Children).Count > 0)
			{
				UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_scrollOverGrid).Children)[0];
				return (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			}
			return null;
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_scrollOverGrid).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_scrollOverGrid).Children).Add((UIElement)(object)value);
			}
		}
	}

	public ScrollOverControl()
	{
		InitializeComponent();
	}

	public ScrollOverControl(FrameworkElement mainUIElement, FrameworkElement scrollOverUIElement)
		: this()
	{
		MainUIElement = mainUIElement;
		ScrollOverUIElement = scrollOverUIElement;
	}

	private void LayoutRoot_MouseEnter(object sender, MouseEventArgs e)
	{
		if (ScrollOverUIElement != null)
		{
			((UIElement)_mainGrid).Opacity = 0.0;
			((UIElement)_scrollOverGrid).Opacity = 1.0;
		}
	}

	private void LayoutRoot_MouseLeave(object sender, MouseEventArgs e)
	{
		if (ScrollOverUIElement != null)
		{
			((UIElement)_mainGrid).Opacity = 1.0;
			((UIElement)_scrollOverGrid).Opacity = 0.0;
		}
	}

}
