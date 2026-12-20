using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.SourceModel.Designer;

public class GridCanvas : Panel
{
	private List<Line> _lines;

	private Size _lastSize;

	private Point _lastOffset;

	private bool _initialized;

	private void Initialize()
	{
		if (!_initialized)
		{
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (designer != null)
			{
				_initialized = true;
				designer.EditPanelChanged += EditPanelChanged;
				EditPanelChanged(designer, null);
			}
		}
	}

	private void EditPanelChanged(object sender, EventArgs e)
	{
		DesignerEditControl designerEditControl = (DesignerEditControl)sender;
		if (designerEditControl.EditPanel is OffsetCanvas offsetCanvas)
		{
			offsetCanvas.OffsetChanged += OffsetChanged;
		}
	}

	private void OffsetChanged(object sender, OffsetChangedEventsArgs e)
	{
		((UIElement)this).InvalidateArrange();
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected Obj, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Expected Obj, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected Obj, but got Unknown
		Initialize();
		Point val = default;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer.EditPanel is OffsetCanvas offsetCanvas)
		{
			val = offsetCanvas.Offset;
		}
		if (finalSize.Width != _lastSize.Width || finalSize.Height != _lastSize.Height || val != _lastOffset)
		{
			_lastSize.Width = finalSize.Width;
			_lastSize.Height = finalSize.Height;
			_lastOffset = val;
			if (_lines != null)
			{
				foreach (Line line in _lines)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)line);
				}
				_lines = null;
			}
			_lines = new List<Line>();
			Size val2 = new Size(28.0, 28.0);
			Point val3 = new Point(0.0, 0.0);
			if (designer != null)
			{
				if (designer.EditPanel != null)
				{
					Size snapToGridSize = DesignerSurfaceProperties.GetSnapToGridSize((DependencyObject)(object)designer.EditPanel);
					val2 = DesignerSurfaceProperties.GetGridlineSpacing((DependencyObject)(object)designer.EditPanel);
					if (val2.Width == 0.0 || val2.Height == 0.0)
					{
						val2 = snapToGridSize;
						if (val2.Width == 0.0)
						{
							val2.Width = 14.0;
						}
						if (val2.Height == 0.0)
						{
							val2.Height = 14.0;
						}
						val2.Width *= 2.0;
						val2.Height *= 2.0;
					}
				}
				val3 = val;
			}
			while (val3.X > 0.0)
			{
				val3.X -= val2.Width;
			}
			while (val3.Y > 0.0)
			{
				val3.Y -= val2.Height;
			}
			while (val3.X < 0.0 - val2.Width)
			{
				val3.X += val2.Width;
			}
			while (val3.Y < 0.0 - val2.Height)
			{
				val3.Y += val2.Height;
			}
			for (double num = val3.X; num < finalSize.Width; num += val2.Width)
			{
				Line val4 = new Line();
				((Shape)val4).Stroke = (Brush)new SolidColorBrush(Colors.LightGray);
				((Shape)val4).StrokeThickness = 0.8;
				val4.X1 = num;
				val4.X2 = num;
				val4.Y1 = 0.0;
				val4.Y2 = finalSize.Height;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val4);
				_lines.Add(val4);
			}
			for (double num2 = val3.Y; num2 < finalSize.Height; num2 += val2.Height)
			{
				Line val5 = new Line();
				((Shape)val5).Stroke = (Brush)new SolidColorBrush(Colors.LightGray);
				val5.Y1 = num2;
				val5.Y2 = num2;
				val5.X1 = 0.0;
				val5.X2 = finalSize.Width;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val5);
				_lines.Add(val5);
			}
		}
		return base.ArrangeOverride(finalSize);
	}
}
