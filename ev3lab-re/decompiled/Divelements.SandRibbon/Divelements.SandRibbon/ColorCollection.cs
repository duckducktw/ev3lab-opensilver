using System.Collections.ObjectModel;
using System.Windows.Media;

namespace Divelements.SandRibbon;

public class ColorCollection : Collection<Color>
{
	private ColorPicker xe2325f2930f1f39d;

	internal ColorCollection(ColorPicker colorPicker)
	{
		xe2325f2930f1f39d = colorPicker;
	}

	private void x4657d3e38b74944e()
	{
		xe2325f2930f1f39d.x4ac4fe20c6422ac0();
	}

	protected override void ClearItems()
	{
		base.ClearItems();
		x4657d3e38b74944e();
	}

	protected override void InsertItem(int index, Color item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.InsertItem(index, item);
		x4657d3e38b74944e();
	}

	protected override void RemoveItem(int index)
	{
		base.RemoveItem(index);
		x4657d3e38b74944e();
	}
}
