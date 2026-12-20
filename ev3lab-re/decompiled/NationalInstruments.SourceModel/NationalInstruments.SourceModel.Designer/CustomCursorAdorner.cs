using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class CustomCursorAdorner : Adorner
{
	public Canvas Canvas { get; set; }

	public Point CursorOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected override int VisualChildrenCount => 1;

	public CustomCursorAdorner(FrameworkElement owner)
		: base((UIElement)(object)owner)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		Canvas = new Canvas();
		((UIElement)this).IsHitTestVisible = false;
		((UIElement)Canvas).IsHitTestVisible = false;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return (UIElement)(object)Canvas;
	}
}
