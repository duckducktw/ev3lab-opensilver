using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

public class ButtonGroup : TypedItemsControl<Button>
{
	private DividerPanel x40a67b3ca06295d0;

	public Collection<Button> Buttons => Children;

	static ButtonGroup()
	{
	}

	public ButtonGroup()
	{
		base.DefaultStyleKey = typeof(ButtonGroup);
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)1;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x40a67b3ca06295d0 != null)
		{
			for (int num = Buttons.Count - 1; num >= 0; num--)
			{
				x40a67b3ca06295d0.RemoveElement((UIElement)(object)Buttons[num]);
			}
		}
		x40a67b3ca06295d0 = base.GetTemplateChild("Panel") as DividerPanel;
		if (x40a67b3ca06295d0 != null)
		{
			for (int i = 0; i < Buttons.Count; i++)
			{
				x40a67b3ca06295d0.AddElement(i, (UIElement)(object)Buttons[i]);
			}
		}
	}

	protected override void InsertItem(int index, Button item)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((Control)item).BorderThickness = new Thickness(0.0);
		item.Size = ButtonSize.Small;
		((Control)item).Padding = new Thickness(4.0, 2.0, 4.0, 2.0);
		if (x40a67b3ca06295d0 != null)
		{
			x40a67b3ca06295d0.AddElement(index, (UIElement)(object)item);
		}
	}

	protected override void RemoveItem(int index, Button item)
	{
		if (x40a67b3ca06295d0 != null)
		{
			x40a67b3ca06295d0.RemoveElement((UIElement)(object)item);
		}
	}
}
