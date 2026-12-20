using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class FrontPanelMarginGrid : Grid
{
	public Grid FrontPanelGrid => _frontPanelGrid;









	public FrontPanelMarginGrid()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SizeChanged += Rect_SizeChanged;
	}

	private void Rect_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)_topRect).ActualHeight > 0.0)
		{
			_topBrush.EndPoint = new Point(0.5, ((FrameworkElement)this).ActualHeight / ((FrameworkElement)_topRect).ActualHeight);
		}
		if (((FrameworkElement)_bottomRect).ActualHeight > 0.0)
		{
			_bottomBrush.StartPoint = new Point(0.5, ((FrameworkElement)this).ActualHeight / (0.0 - ((FrameworkElement)_bottomRect).ActualHeight) + 1.0);
		}
	}

}
