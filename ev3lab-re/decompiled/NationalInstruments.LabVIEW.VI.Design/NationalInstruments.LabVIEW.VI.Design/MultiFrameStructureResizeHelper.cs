using System.Windows;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public class MultiFrameStructureResizeHelper<T> : ResizeAdornerHelper where T : FrameworkElement, INestedDiagramFrame
{
	public T Frame => (T)(object)AdornedElement;

	public MultiFrameStructureResizeHelper(T frame)
		: base((FrameworkElement)(object)frame)
	{
	}

	public override Rect GetCurrentRect()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return Frame.Diagram.Structure.Bounds;
	}

	public override void SetNewRect(Rect newRect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Rect currentRect = GetCurrentRect();
		Rect bounds = Frame.Diagram.Bounds;
		Rect newRect2 = CalculateNewDiagramBounds(currentRect, newRect, bounds);
		Frame.SetNewRect(newRect2);
	}

	private Rect CalculateNewDiagramBounds(Rect currentRect, Rect newRect, Rect diagramBounds)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		diagramBounds.X += newRect.X - currentRect.X;
		diagramBounds.Y += newRect.Y - currentRect.Y;
		double num = newRect.Width - currentRect.Width;
		if (num < 0.0 && diagramBounds.Width + num < 0.0)
		{
			if (diagramBounds.Width > 0.0 && newRect.X > currentRect.X)
			{
				diagramBounds.X += diagramBounds.Width + num;
			}
			diagramBounds.Width = 0.0;
		}
		else
		{
			diagramBounds.Width += num;
		}
		double num2 = newRect.Height - currentRect.Height;
		if (num2 < 0.0 && diagramBounds.Height + num2 < 0.0)
		{
			if (diagramBounds.Height > 0.0 && newRect.Y > currentRect.Y)
			{
				diagramBounds.Y += diagramBounds.Height + num2;
			}
			diagramBounds.Height = 0.0;
		}
		else
		{
			diagramBounds.Height += num2;
		}
		return diagramBounds;
	}
}
