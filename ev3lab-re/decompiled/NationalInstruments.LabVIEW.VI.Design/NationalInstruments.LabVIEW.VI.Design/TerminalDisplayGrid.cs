using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public class TerminalDisplayGrid : Grid, ITerminalPlacer
{
	private Rectangle _highlightRect;

	public VirtualInstrument Model => ((FrameworkElement)this).DataContext as VirtualInstrument;

	public ParameterCallDirection PlacedTerminalCallDirection { get; set; }

	public TerminalDisplayGrid()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		_highlightRect = new Rectangle();
		((FrameworkElement)_highlightRect).Height = 14.0;
		((UIElement)_highlightRect).Visibility = (Visibility)0;
		((FrameworkElement)_highlightRect).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)_highlightRect).VerticalAlignment = (VerticalAlignment)0;
		((UIElement)_highlightRect).IsHitTestVisible = false;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)_highlightRect);
		((FrameworkElement)this).SizeChanged += TerminalDisplayCanvas_SizeChanged;
	}

	private void TerminalDisplayCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (PlacedTerminalCallDirection != ParameterCallDirection.None)
		{
			((FrameworkElement)_highlightRect).Width = ((FrameworkElement)this).ActualWidth;
		}
	}

	public void ShowOrHideDragAdorners(bool show)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		if (show)
		{
			for (int i = 0; (double)i < Model.Icon.IconCanvasProxy.Height + 14.0; i += 14)
			{
				Rectangle val = new Rectangle();
				((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
				((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
				((FrameworkElement)val).Margin = new Thickness(0.0, (double)i, 0.0, 0.0);
				Binding val2 = new Binding("ActualWidth");
				val2.Source = _highlightRect;
				((FrameworkElement)val).SetBinding(FrameworkElement.WidthProperty, val2);
				((FrameworkElement)val).Height = 14.0;
				((Shape)val).Stroke = (Brush)new SolidColorBrush(MovementHelper.HighlightParentColor);
				((Shape)val).StrokeThickness = 0.1;
				((UIElement)val).Visibility = (Visibility)0;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val);
			}
			return;
		}
		((IEnumerable)((Panel)this).Children).OfType<Rectangle>().ToList().ForEach((Rectangle r) =>
		{
			if (r != _highlightRect)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)r);
			}
		});
	}

	public UIElement OnDragOver(TerminalDisplayToolItem visual, Point parentPosition, Point position)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		visual.TerminalDisplayItemType = PlacedTerminalCallDirection;
		((FrameworkElement)visual).Margin = new Thickness(parentPosition.X, parentPosition.Y, 0.0, 0.0);
		if (PlacedTerminalCallDirection != ParameterCallDirection.None)
		{
			int index = (int)(position.Y / 14.0);
			((FrameworkElement)_highlightRect).Margin = new Thickness(0.0, (double)(14 * index), 0.0, 0.0);
			((FrameworkElement)_highlightRect).Width = Math.Max(((FrameworkElement)this).ActualWidth, ((FrameworkElement)visual).ActualWidth);
			((FrameworkElement)_highlightRect).Height = 14.0;
			((IEnumerable)((Panel)this).Children).OfType<Rectangle>().ForEach((Rectangle x) =>
			{
				((FrameworkElement)x).Width = ((FrameworkElement)_highlightRect).Width;
			});
			DataItem dataItem = visual.Model;
			IEnumerable<DataItem> source = dataItem.VirtualInstrument.Inputs;
			if (PlacedTerminalCallDirection == ParameterCallDirection.Output)
			{
				source = dataItem.VirtualInstrument.Outputs;
			}
			if (source.FirstOrDefault((DataItem d) => d.CallIndex == index && d != dataItem) != null)
			{
				((FrameworkElement)_highlightRect).Height = 0.2;
				if (position.Y % 14.0 > 7.0)
				{
					((FrameworkElement)_highlightRect).Margin = new Thickness(0.0, (double)(14 * index + 14), 0.0, 0.0);
				}
			}
			return (UIElement)(object)_highlightRect;
		}
		return null;
	}

	public void RemoveTerminal(TerminalDisplayToolItem visual)
	{
		((UIElement)(object)this).RaiseEvent(new RoutedUIEventArgs(DesignerEditControl.ModelVisualRemovingEvent, (DependencyObject)(object)visual));
		((FrameworkElement)visual).HorizontalAlignment = (HorizontalAlignment)0;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)visual);
	}

	public void PlaceTerminal(TerminalDisplayToolItem visual, Point position)
	{
		DataItem dataItem = visual.Model;
		((FrameworkElement)visual).HorizontalAlignment = (HorizontalAlignment)((PlacedTerminalCallDirection == ParameterCallDirection.Input) ? 2 : 0);
		((FrameworkElement)_highlightRect).Width = 0.0;
		if (PlacedTerminalCallDirection == ParameterCallDirection.None)
		{
			dataItem.CallDirection = PlacedTerminalCallDirection;
			RemoveTerminal(visual);
			return;
		}
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)visual);
		Panel val = (Panel)(object)((parent is Panel) ? parent : null);
		if (val is ITerminalPlacer terminalPlacer)
		{
			terminalPlacer.RemoveTerminal(visual);
		}
		else if (val != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)visual);
		}
		if (!((IEnumerable)((Panel)this).Children).OfType<TerminalDisplayToolItem>().Any((TerminalDisplayToolItem x) => ((FrameworkElement)x).DataContext == dataItem))
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)visual);
		}
		int index = (int)(position.Y / 14.0);
		IEnumerable<DataItem> source = dataItem.VirtualInstrument.Inputs;
		if (PlacedTerminalCallDirection == ParameterCallDirection.Output)
		{
			source = dataItem.VirtualInstrument.Outputs;
		}
		if (source.FirstOrDefault((DataItem d) => d.CallIndex == index && d != dataItem) != null)
		{
			if (position.Y % 14.0 > 7.0)
			{
				index++;
			}
			else if (index > 0 && source.FirstOrDefault((DataItem d) => d.CallIndex == index - 1 && d != dataItem) == null)
			{
				index--;
			}
		}
		dataItem.CallIndex = index;
		dataItem.CallDirection = PlacedTerminalCallDirection;
	}
}
