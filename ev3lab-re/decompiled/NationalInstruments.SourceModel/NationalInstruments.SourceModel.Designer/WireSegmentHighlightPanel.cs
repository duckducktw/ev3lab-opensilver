using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class WireSegmentHighlightPanel : Panel, ISoftSelectionAdorder
{
	private enum InteractionState
	{
		None,
		InitialSelect,
		LeftButtonDown,
		Moving
	}

	private WireControl _wireControl;

	private InteractionState _interactionState;

	private bool _delayUpdateSegments;

	public Wire Wire => WireControl.Wire;

	public WireControl WireControl => _wireControl;

	public WireViewModel ViewModel => WireControl.ViewModel;

	private IEnumerable<ManhattanWireSegmentHighlight> SegmentVisuals => ((IEnumerable)((Panel)this).Children).OfType<ManhattanWireSegmentHighlight>();

	public WireSegmentHighlightPanel(WireControl adornedWire)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		_wireControl = adornedWire;
		UpdateSegments();
		ViewModel.PropertyChanged += HandleViewModelPropertyChanged;
		((INotifyCollectionChanged)ViewModel.SelectedSegments).CollectionChanged += HandleSelectedSegmentsChanged;
		((UIElement)this).MouseLeave += HandleMouseLeave;
		((UIElement)this).MouseMove += HandleMouseMove;
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp += HandleMouseLeftButtonUp;
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		((UIElement)(object)this).SetFocusable(focusable: false);
	}

	private ManhattanWireSegmentHighlight GetVisualForSegment(WireSegment segment)
	{
		ManhattanWireSegmentHighlight manhattanWireSegmentHighlight = SegmentVisuals.FirstOrDefault((ManhattanWireSegmentHighlight visual) => visual.Segment == segment);
		if (manhattanWireSegmentHighlight == null)
		{
			manhattanWireSegmentHighlight = AddSegment(segment);
		}
		if (manhattanWireSegmentHighlight.Visual == null)
		{
			((Control)manhattanWireSegmentHighlight).ApplyTemplate();
		}
		return manhattanWireSegmentHighlight;
	}

	private void SynchronizeSegmentVisualList()
	{
		List<ManhattanWireSegmentHighlight> list = SegmentVisuals.ToList();
		foreach (WireSegment segment in Wire.Segments)
		{
			ManhattanWireSegmentHighlight visualForSegment = GetVisualForSegment(segment);
			list.Remove(visualForSegment);
		}
		foreach (ManhattanWireSegmentHighlight item in list)
		{
			RemoveSegment(item);
		}
	}

	private ManhattanWireSegmentHighlight AddSegment(WireSegment segment)
	{
		ManhattanWireSegmentHighlight manhattanWireSegmentHighlight = new ManhattanWireSegmentHighlight(segment);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)manhattanWireSegmentHighlight);
		return manhattanWireSegmentHighlight;
	}

	private void RemoveSegment(ManhattanWireSegmentHighlight segment)
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)segment);
	}

	private void UpdateSegments()
	{
		SynchronizeSegmentVisualList();
		foreach (WireSegment segment in Wire.Segments)
		{
			ManhattanWireSegmentHighlight visualForSegment = GetVisualForSegment(segment);
			if (visualForSegment != null && visualForSegment.Visual != null)
			{
				if (segment == ViewModel.SelectedSegment)
				{
					((Shape)visualForSegment.Visual).Stroke = WireControl.PrimarySelectedSegmentBrush;
					((Shape)visualForSegment.Visual).Fill = (Brush)(object)Brushes.Transparent;
				}
				else if (segment == ViewModel.MouseOverSegment && _interactionState == InteractionState.None)
				{
					((Shape)visualForSegment.Visual).Stroke = WireControl.MouseOverBrush;
					((Shape)visualForSegment.Visual).Fill = (Brush)(object)Brushes.Transparent;
				}
				else if (ViewModel.IsSelected(segment))
				{
					((Shape)visualForSegment.Visual).Stroke = WireControl.SecondarySelectedSegmentBrush;
					((Shape)visualForSegment.Visual).Fill = (Brush)(object)Brushes.Transparent;
				}
				else
				{
					((Shape)visualForSegment.Visual).Stroke = (Brush)(object)Brushes.Transparent;
					((Shape)visualForSegment.Visual).Fill = (Brush)(object)Brushes.Transparent;
				}
			}
			else
			{
				_delayUpdateSegments = true;
			}
		}
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		if (_delayUpdateSegments)
		{
			_delayUpdateSegments = false;
			UpdateSegments();
		}
	}

	protected virtual void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		_interactionState = InteractionState.LeftButtonDown;
		UIPosition position = new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e);
		WireSegment wireSegment = SegmentFromVisual(DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null));
		if (ViewModel.SelectedSegment == null)
		{
			_interactionState = InteractionState.InitialSelect;
			ViewModel.SelectedSegment = wireSegment;
		}
		else if (!ViewModel.IsSelected(wireSegment))
		{
			_interactionState = InteractionState.InitialSelect;
			ViewModel.ClickOnSegment(wireSegment);
		}
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_interactionState == InteractionState.LeftButtonDown)
		{
			UIPosition position = new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e);
			WireSegment segment = SegmentFromVisual(DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null));
			ViewModel.ClickOnSegment(segment);
		}
		_interactionState = InteractionState.None;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected WireSegment SegmentFromVisual(FrameworkElement element)
	{
		while (element != null && element != null)
		{
			if (element is ManhattanWireSegmentHighlight manhattanWireSegmentHighlight)
			{
				return manhattanWireSegmentHighlight.Segment;
			}
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)element);
			element = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
		return null;
	}

	protected virtual void HandleMouseMove(object sender, MouseEventArgs e)
	{
		UIPosition position = new UIPosition((FrameworkElement)(object)this, e);
		ViewModel.MouseOverSegment = SegmentFromVisual(DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null));
	}

	protected virtual void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		ViewModel.MouseOverSegment = null;
	}

	private void HandleViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Offset")
		{
			_interactionState = InteractionState.Moving;
			((UIElement)this).InvalidateArrange();
		}
		else if (e.PropertyName == "Joints")
		{
			_interactionState = InteractionState.Moving;
			SynchronizeSegmentVisualList();
			((UIElement)this).InvalidateArrange();
		}
		else if (e.PropertyName == "SelectedSegment")
		{
			UpdateSegments();
		}
		else if (e.PropertyName == "MouseOverSegment")
		{
			UpdateSegments();
		}
	}

	private void HandleSelectedSegmentsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateSegments();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		foreach (ManhattanWireSegmentHighlight segmentVisual in SegmentVisuals)
		{
			((UIElement)segmentVisual).Measure(availableSize);
		}
		return default;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = null;
		if (WireControl != null && SegmentVisuals.Any())
		{
			try
			{
				val = ((UIElement)WireControl).TransformToVisual((UIElement)(object)this);
				foreach (ManhattanWireSegmentHighlight segmentVisual in SegmentVisuals)
				{
					Rect val2 = segmentVisual.Bounds;
					double x = val2.X;
					Point offset = WireControl.Offset;
					val2.X = x - offset.X;
					double y = val2.Y;
					Point offset2 = WireControl.Offset;
					val2.Y = y - offset2.Y;
					val2 = val.TransformBounds(val2);
					((UIElement)segmentVisual).Arrange(val2);
				}
			}
			catch (ArgumentException)
			{
			}
			catch (InvalidOperationException)
			{
			}
		}
		return finalSize;
	}

	internal static WireSegmentHighlightPanel GetHighlightPanel(ManhattanWireSegmentHighlight highlight)
	{
		return VisualTreeWalker.GetParent((DependencyObject)(object)highlight) as WireSegmentHighlightPanel;
	}

	public void UpdateToHardSelection()
	{
	}
}
