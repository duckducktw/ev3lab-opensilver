using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interactivity;

namespace NationalInstruments.ShellControls;

public class DataGridDoubleClickBehavior : Behavior<System.Windows.Controls.DataGrid>
{
	private readonly MouseClickManager _gridClickManager;

	private static readonly DependencyProperty _doubleClickDelayMillisecondsProperty = DependencyProperty.Register("DoubleClickDelayMilliseconds", typeof(int), typeof(DataGridDoubleClickBehavior), new PropertyMetadata((object)300));

	private int DoubleClickDelayMilliseconds
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(_doubleClickDelayMillisecondsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(_doubleClickDelayMillisecondsProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<MouseButtonEventArgs> DoubleClick;

	public DataGridDoubleClickBehavior()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		_gridClickManager = new MouseClickManager(DoubleClickDelayMilliseconds);
		_gridClickManager.DoubleClick += _gridClickManager_DoubleClick;
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.LoadingRow += OnLoadingRow;
		AssociatedObject.UnloadingRow += OnUnloadingRow;
	}

	private void OnUnloadingRow(object sender, DataGridRowEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UIElement)e.Row).MouseLeftButtonUp -= _gridClickManager.HandleClick;
	}

	private void OnLoadingRow(object sender, DataGridRowEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UIElement)e.Row).MouseLeftButtonUp += _gridClickManager.HandleClick;
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		AssociatedObject.LoadingRow -= OnLoadingRow;
		AssociatedObject.UnloadingRow -= OnUnloadingRow;
	}

	private void _gridClickManager_DoubleClick(object sender, MouseButtonEventArgs e)
	{
		_ = DoubleClickDelayMilliseconds;
		if (DoubleClick != null)
		{
			DoubleClick(sender, e);
		}
	}

	static DataGridDoubleClickBehavior()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
	}
}
