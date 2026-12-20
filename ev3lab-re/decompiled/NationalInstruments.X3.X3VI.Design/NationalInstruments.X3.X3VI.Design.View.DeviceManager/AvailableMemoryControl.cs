using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class AvailableMemoryControl : UserControl
{
	public static readonly DependencyProperty ApplicationsMemoryProperty = DependencyProperty.Register("ApplicationsMemory", typeof(long), typeof(AvailableMemoryControl), new PropertyMetadata((PropertyChangedCallback)OnMemoryChanged));

	public static readonly DependencyProperty ApplicationsOffsetProperty = DependencyProperty.Register("ApplicationsOffset", typeof(double), typeof(AvailableMemoryControl), (PropertyMetadata)null);

	public static readonly DependencyProperty FreeSpaceProperty = DependencyProperty.Register("FreeSpace", typeof(long), typeof(AvailableMemoryControl), new PropertyMetadata((PropertyChangedCallback)OnMemoryChanged));

	public static readonly DependencyProperty ProjectsMemoryProperty = DependencyProperty.Register("ProjectsMemory", typeof(long), typeof(AvailableMemoryControl), new PropertyMetadata((PropertyChangedCallback)OnMemoryChanged));

	public static readonly DependencyProperty ProjectsOffsetProperty = DependencyProperty.Register("ProjectsOffset", typeof(double), typeof(AvailableMemoryControl), (PropertyMetadata)null);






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
		((AvailableMemoryControl)(object)sender).Update();
	}

	public AvailableMemoryControl()
	{
		InitializeComponent();
	}

	public void Update()
	{
		UpdateOffsets();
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

	[DebuggerNonUserCode]
	static AvailableMemoryControl()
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
