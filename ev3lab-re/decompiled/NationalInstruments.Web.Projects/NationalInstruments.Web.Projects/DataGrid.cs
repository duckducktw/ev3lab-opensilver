using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace NationalInstruments.Web.Projects;

public class DataGrid : System.Windows.Controls.DataGrid
{
	private DispatcherTimer _clickTimer;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<MouseButtonEventArgs> MouseDoubleClickRow;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<KeyEventArgs> KeyEnterDown;

	public DataGrid()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		LoadingRow += DataGrid_LoadingRow;
		UnloadingRow += DataGrid_UnloadingRow;
		SelectionChanged += DataGrid_SelectionChanged;
		_clickTimer = new DispatcherTimer();
		_clickTimer.Interval = TimeSpan.FromMilliseconds(400.0);
		_clickTimer.Tick += _clickTimer_Tick;
	}

	private void DataGrid_UnloadingRow(object sender, DataGridRowEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((UIElement)e.Row).MouseLeftButtonUp -= Row_MouseLeftButtonUp;
	}

	private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_clickTimer.Stop();
	}

	private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((UIElement)e.Row).MouseLeftButtonUp += Row_MouseLeftButtonUp;
	}

	private void Row_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_clickTimer.IsEnabled)
		{
			if (MouseDoubleClickRow != null)
			{
				MouseDoubleClickRow(this, e);
			}
		}
		else
		{
			_clickTimer.Start();
		}
		e.Handled = true;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			if (KeyEnterDown != null)
			{
				KeyEnterDown(this, e);
			}
			e.Handled = true;
		}
		else
		{
			base.OnKeyDown(e);
		}
	}

	private void _clickTimer_Tick(object sender, EventArgs e)
	{
		_clickTimer.Stop();
	}
}
