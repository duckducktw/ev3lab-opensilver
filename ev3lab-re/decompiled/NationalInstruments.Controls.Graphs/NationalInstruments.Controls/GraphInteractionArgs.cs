using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class GraphInteractionArgs
{
	private readonly PlotAreaMouseAction _privateBackingFieldForProperty_MouseAction;

	private readonly FrameworkElement _privateBackingFieldForProperty_InteractionVisual;

	private readonly Size _privateBackingFieldForProperty_PlotAreaSize;

	private readonly Point _privateBackingFieldForProperty_DragStart;

	private readonly Point _privateBackingFieldForProperty_DragEnd;

	private readonly Point _privateBackingFieldForProperty_LastMousePosition;

	public bool IsMouseLeftButtonDown => MouseAction != PlotAreaMouseAction.None;

	public PlotAreaMouseAction MouseAction => _privateBackingFieldForProperty_MouseAction;

	public FrameworkElement InteractionVisual => _privateBackingFieldForProperty_InteractionVisual;

	public Size PlotAreaSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_PlotAreaSize;
		}
	}

	public Point DragStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_DragStart;
		}
	}

	public Point DragEnd
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_DragEnd;
		}
	}

	public Point LastMousePosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_LastMousePosition;
		}
	}

	public override string ToString()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		return "{0}: MouseAction={1}, DragStart={2}, DragEnd={3}".FormatWithCurrentCulture(GetType().GetDisplayName(), MouseAction, DragStart, DragEnd);
	}

	public GraphInteractionArgs(PlotAreaMouseAction mouseAction, FrameworkElement interactionVisual, Size plotAreaSize, Point dragStart, Point dragEnd, Point lastMousePosition)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		mouseAction.GuardParam("mouseAction").EnumIsDefined();
		interactionVisual.GuardParam<FrameworkElement>("interactionVisual").NotNull();
		_privateBackingFieldForProperty_MouseAction = mouseAction;
		_privateBackingFieldForProperty_InteractionVisual = interactionVisual;
		_privateBackingFieldForProperty_PlotAreaSize = plotAreaSize;
		_privateBackingFieldForProperty_DragStart = dragStart;
		_privateBackingFieldForProperty_DragEnd = dragEnd;
		_privateBackingFieldForProperty_LastMousePosition = lastMousePosition;
	}
}
