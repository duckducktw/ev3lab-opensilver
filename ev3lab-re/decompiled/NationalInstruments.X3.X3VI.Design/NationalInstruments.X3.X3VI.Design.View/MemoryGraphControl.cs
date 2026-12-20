using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.X3.X3VI.Design.View;

public partial class MemoryGraphControl : UserControl
{
	public static readonly DependencyProperty ApplicationsMemoryProperty = DependencyProperty.Register("ApplicationsMemory", typeof(long), typeof(MemoryGraphControl), new PropertyMetadata((PropertyChangedCallback)OnMemoryChanged));

	public static readonly DependencyProperty ApplicationsOffsetProperty = DependencyProperty.Register("ApplicationsOffset", typeof(double), typeof(MemoryGraphControl), (PropertyMetadata)null);

	public static readonly DependencyProperty FreeSpaceProperty = DependencyProperty.Register("FreeSpace", typeof(long), typeof(MemoryGraphControl), new PropertyMetadata((PropertyChangedCallback)OnMemoryChanged));

	public static readonly DependencyProperty ProjectsMemoryProperty = DependencyProperty.Register("ProjectsMemory", typeof(long), typeof(MemoryGraphControl), new PropertyMetadata((PropertyChangedCallback)OnMemoryChanged));

	public static readonly DependencyProperty ProjectsOffsetProperty = DependencyProperty.Register("ProjectsOffset", typeof(double), typeof(MemoryGraphControl), (PropertyMetadata)null);









	public long ApplicationsMemory
	{
		get
		{
			return (long)((DependencyObject)this).GetValue(ApplicationsMemoryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ApplicationsMemoryProperty, (object)value);
		}
	}

	public double ApplicationsOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ApplicationsOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ApplicationsOffsetProperty, (object)value);
		}
	}

	public long FreeSpace
	{
		get
		{
			return (long)((DependencyObject)this).GetValue(FreeSpaceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FreeSpaceProperty, (object)value);
		}
	}

	public long ProjectsMemory
	{
		get
		{
			return (long)((DependencyObject)this).GetValue(ProjectsMemoryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProjectsMemoryProperty, (object)value);
		}
	}

	public double ProjectsOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ProjectsOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProjectsOffsetProperty, (object)value);
		}
	}

	public static void OnMemoryChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		((MemoryGraphControl)(object)sender).OnMemoryChanged();
	}

	public void OnMemoryChanged()
	{
		Update();
	}

	public MemoryGraphControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SizeChanged += UpdateControl;
	}

	public void Update()
	{
		UpdateControl(this, null);
	}

	private void UpdateControl(object sender, RoutedEventArgs e)
	{
		UpdateOffsets();
		UpdateGraphLabelsText();
		UpdateGraphLabelPositions();
	}

	private void UpdateOffsets()
	{
		long num = ApplicationsMemory + ProjectsMemory + FreeSpace;
		if (num > 0)
		{
			ApplicationsOffset = (double)ApplicationsMemory / (double)num;
			ProjectsOffset = (double)ProjectsMemory / (double)num;
		}
		else
		{
			ApplicationsOffset = 0.0;
			ProjectsOffset = 0.0;
		}
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)MemoryGraphGradient).GradientStops)[0].Offset = ProjectsOffset;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)MemoryGraphGradient).GradientStops)[1].Offset = ProjectsOffset;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)MemoryGraphGradient).GradientStops)[2].Offset = ProjectsOffset + ApplicationsOffset;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)MemoryGraphGradient).GradientStops)[3].Offset = ProjectsOffset + ApplicationsOffset;
	}

	private void UpdateGraphLabelPositions()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		if ((int)((UIElement)FreeSpaceLabel).Visibility == 0)
		{
			num = 1.0;
		}
		if ((int)((UIElement)ApplicationsLabel).Visibility == 0)
		{
			num2 = 1.0;
		}
		if ((int)((UIElement)ProjectsLabel).Visibility == 0)
		{
			num3 = 1.0;
		}
		double actualHeight = ((FrameworkElement)MemoryGraph).ActualHeight;
		double num4 = 16.0;
		if (double.IsNaN(actualHeight))
		{
			return;
		}
		double num5 = 1.0 - ProjectsOffset - ApplicationsOffset;
		double num6 = actualHeight * num5;
		double num7 = 0.0;
		if (num5 > 0.0)
		{
			num7 = 0.5 * num6 - 0.5 * num4 * num;
		}
		if (num7 < 0.0)
		{
			num7 = 0.0;
		}
		double num8 = num7 + 0.5 * num4 * num;
		double num9 = actualHeight * ApplicationsOffset;
		double num10 = 0.0;
		if (ApplicationsOffset > 0.0)
		{
			num10 = 0.5 * num9 - 0.5 * num4 * num2;
			num10 = ((!(num8 > num6)) ? (num10 + 0.5 * num6 - 0.5 * num4 * num) : (num10 - (num8 - num6)));
		}
		if (num10 < 0.0)
		{
			num10 = 0.0;
		}
		double num11 = num10 + num4 * num2;
		double num12 = actualHeight * ProjectsOffset;
		double num13 = 0.0;
		if (ProjectsOffset > 0.0)
		{
			num13 = 0.5 * num12 - 0.5 * num4 * num3;
			double num14 = num6;
			double num15 = num4 * num;
			if (num11 > 0.0)
			{
				num14 = num9;
				num15 = num4 * num2;
			}
			double num16 = num8 + num11;
			double num17 = num6 + num9;
			num13 = ((!(num16 > num17)) ? (num13 + 0.5 * num14 - 0.5 * num15) : (num13 - (num16 - num17)));
		}
		if (num13 < 0.0)
		{
			num13 = 0.0;
		}
		double num18 = num7 + num4 * num + num10 + num4 * num2 + num13 + num4 * num3;
		if (num18 > actualHeight)
		{
			double num19 = num18 - actualHeight;
			if (0.5 * num19 < num10 && 0.5 * num19 < num13)
			{
				num10 -= 0.5 * num19;
				num13 -= 0.5 * num19;
			}
			else if (num19 < num10)
			{
				num10 -= num19;
			}
			else if (num19 < num13)
			{
				num13 -= num19;
			}
		}
		((FrameworkElement)FreeSpaceLabel).Margin = new Thickness(5.0, num7, 0.0, 0.0);
		((FrameworkElement)ApplicationsLabel).Margin = new Thickness(5.0, num10, 0.0, 0.0);
		((FrameworkElement)ProjectsLabel).Margin = new Thickness(5.0, num13, 0.0, 0.0);
	}

	private void UpdateGraphLabelsText()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		BytesInIntToStringConverter bytesInIntToStringConverter = new BytesInIntToStringConverter();
		((FrameworkElement)FreeSpaceLabel).Margin = new Thickness(0.0);
		FreeSpaceLabel.Text = (string)bytesInIntToStringConverter.Convert(FreeSpace, null, null, null);
		((UIElement)FreeSpaceLabel).Visibility = (Visibility)0;
		if (FreeSpace == 0)
		{
			((UIElement)FreeSpaceLabel).Visibility = (Visibility)1;
		}
		((FrameworkElement)ApplicationsLabel).Margin = new Thickness(0.0);
		ApplicationsLabel.Text = (string)bytesInIntToStringConverter.Convert(ApplicationsMemory, null, null, null);
		((UIElement)ApplicationsLabel).Visibility = (Visibility)0;
		if (ApplicationsMemory == 0)
		{
			((UIElement)ApplicationsLabel).Visibility = (Visibility)1;
		}
		((FrameworkElement)ProjectsLabel).Margin = new Thickness(0.0);
		ProjectsLabel.Text = (string)bytesInIntToStringConverter.Convert(ProjectsMemory, null, null, null);
		((UIElement)ProjectsLabel).Visibility = (Visibility)0;
		if (ProjectsMemory == 0)
		{
			((UIElement)ProjectsLabel).Visibility = (Visibility)1;
		}
	}

	[DebuggerNonUserCode]
	static MemoryGraphControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
	}
}
