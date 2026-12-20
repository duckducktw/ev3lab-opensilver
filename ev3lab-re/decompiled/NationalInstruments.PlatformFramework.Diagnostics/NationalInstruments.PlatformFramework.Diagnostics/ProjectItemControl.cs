using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class ProjectItemControl : UserControl, INotifyPropertyChanged
{
	private bool _dragging;

	private Point _initialMousePosition;

	private DispatcherTimer _timer = new DispatcherTimer();


	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private Envoy Envoy
	{
		get
		{
			if (((FrameworkElement)this).DataContext is ProjectItemViewModel projectItemViewModel)
			{
				return projectItemViewModel.ItemData as Envoy;
			}
			return null;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ProjectItemControl()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		_timer.Interval = TimeSpan.FromMilliseconds(400.0);
		_timer.Tick += Timer_Tick;
		InitializeComponent();
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		_timer.Stop();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_initialMousePosition = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		if (_timer.IsEnabled)
		{
			if (((FrameworkElement)this).DataContext is ProjectItemViewModel { ItemData: SourceFileReference itemData })
			{
				itemData.Edit();
			}
		}
		else
		{
			((UIElement)this).CaptureMouse();
			_dragging = true;
			_timer.Start();
			((FrameworkElement)(object)this).PlatformRecordMouseEvent((MouseEventArgs)(object)e);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnPreviewMouseMove(object sender, MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (_dragging)
		{
			Point position = e.GetPosition((UIElement)(object)this);
			if (Math.Abs(position.X - _initialMousePosition.X) > 5.0 || Math.Abs(position.Y - _initialMousePosition.Y) > 5.0)
			{
				_dragging = false;
				StartDrag();
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void StartDrag()
	{
		((UIElement)this).ReleaseMouseCapture();
		string draggableSourceFragement = (((FrameworkElement)this).DataContext as ProjectItemViewModel).GetDraggableSourceFragement();
		if (!string.IsNullOrEmpty(draggableSourceFragement))
		{
			NationalInstruments.Core.Platform.Restricted.DataObject data = new NationalInstruments.Core.Platform.Restricted.DataObject("System.String", draggableSourceFragement);
			DragDropSupport.PlatformDoDragDrop((DependencyObject)(object)this, data, DragDropEffects.All, null);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_dragging = false;
		((UIElement)this).ReleaseMouseCapture();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		OnPreviewMouseMove(sender, e);
		_dragging = false;
		((UIElement)this).ReleaseMouseCapture();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void NotifyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

}
