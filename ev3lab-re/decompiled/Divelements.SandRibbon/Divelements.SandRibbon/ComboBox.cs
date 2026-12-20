using System;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

public class ComboBox : System.Windows.Controls.ComboBox
{
	private Button x6af66cb1cb45a2b5;

	static ComboBox()
	{
	}

	public ComboBox()
	{
		base.DefaultStyleKey = typeof(ComboBox);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x6af66cb1cb45a2b5 != null)
		{
			x6af66cb1cb45a2b5.Activate -= x809481b5b6f0f8f4;
		}
		x6af66cb1cb45a2b5 = base.GetTemplateChild("DropDownToggle") as Button;
		if (x6af66cb1cb45a2b5 != null)
		{
			x6af66cb1cb45a2b5.Activate += x809481b5b6f0f8f4;
		}
	}

	protected override void OnDropDownOpened(EventArgs e)
	{
		((ComboBox)this).OnDropDownOpened(e);
		if (x6af66cb1cb45a2b5 != null)
		{
			x6af66cb1cb45a2b5.IsChecked = true;
		}
	}

	protected override void OnDropDownClosed(EventArgs e)
	{
		((ComboBox)this).OnDropDownClosed(e);
		if (x6af66cb1cb45a2b5 != null)
		{
			x6af66cb1cb45a2b5.IsChecked = false;
		}
	}

	private void x809481b5b6f0f8f4(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		((ComboBox)this).IsDropDownOpen = x6af66cb1cb45a2b5.IsChecked;
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is ComboBoxItem;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new ComboBoxItem();
	}
}
