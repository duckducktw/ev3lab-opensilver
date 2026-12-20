using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interactivity;

namespace NationalInstruments.ShellControls;

public class DataGrid : System.Windows.Controls.DataGrid
{
	private DataGridDoubleClickBehavior _doubleClickBehavior;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<MouseButtonEventArgs> MouseDoubleClick;

	public DataGrid()
	{
		_doubleClickBehavior = new DataGridDoubleClickBehavior();
		((DependencyObjectCollection<Behavior>)Interaction.GetBehaviors((DependencyObject)(object)this)).Add((Behavior)_doubleClickBehavior);
		_doubleClickBehavior.DoubleClick += HandleBehaviorDoubleClick;
	}

	private void HandleBehaviorDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (MouseDoubleClick != null)
		{
			MouseDoubleClick(sender, e);
		}
	}
}
