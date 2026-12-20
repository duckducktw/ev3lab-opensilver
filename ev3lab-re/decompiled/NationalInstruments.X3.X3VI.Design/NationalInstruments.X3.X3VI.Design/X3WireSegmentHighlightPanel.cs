using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.ContextHelp;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design;

public class X3WireSegmentHighlightPanel : WireSegmentHighlightPanel
{
	private const int DoubleClickThreshold = 400;

	private int _lastMouseLeftButtonTime;

	private Point? _lastMouseLeftButtonPosition;

	private bool _didMouseDoubleClick;

	public X3WireSegmentHighlightPanel(X3WireControl adornedWire)
		: base(adornedWire)
	{
		((UIElement)this).Opacity = 0.0;
		AttachedProperties.SetHelpId((DependencyObject)(object)this, AttachedProperties.GetHelpId((DependencyObject)(object)adornedWire));
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Core.UIPosition", Justification = "TODO")]
	protected override void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int tickCount = Environment.TickCount;
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e);
		WireSegment wireSegment = SegmentFromVisual(DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null));
		ViewModel.ClearSelection();
		ViewModel.SelectedSegment = wireSegment;
		ViewModel.MouseOverSegment = wireSegment;
		ViewModel.AddToSelection(wireSegment);
		if (tickCount - _lastMouseLeftButtonTime < 400)
		{
			if (!_didMouseDoubleClick && _lastMouseLeftButtonPosition.HasValue)
			{
				_didMouseDoubleClick = true;
				double x = position.X;
				Point value = _lastMouseLeftButtonPosition.Value;
				if (Math.Abs(x - value.X) <= 4.0)
				{
					double y = position.Y;
					Point value2 = _lastMouseLeftButtonPosition.Value;
					if (Math.Abs(y - value2.Y) <= 4.0)
					{
						X3WireViewModel x3WireViewModel = ViewModel as X3WireViewModel;
						X3Log.DebugLog.Assert(x3WireViewModel != null, "Warning: wireViewModel must be of type X3WireViewModel in HandleMouseLeftButtonDown");
						x3WireViewModel.DoubleClickOnSegment(wireSegment);
						SelectionTool.GetSelectionTool((DependencyObject)(object)this).DeselectAll();
					}
				}
				e.Handled = false;
			}
		}
		else
		{
			_didMouseDoubleClick = false;
		}
		// Mouse.LeftButton setter removed
		_lastMouseLeftButtonTime = tickCount;
		_lastMouseLeftButtonPosition = position;
	}
}
