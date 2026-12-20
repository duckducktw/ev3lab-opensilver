using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Toolbar", Justification = "TODO")]
public partial class DynamicButtonToolbar : UserControl
{
	private readonly DynamicButtonToolbarViewModel _viewModel;


	public Orientation Orientation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewModel.Orientation;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_viewModel.Orientation = value;
		}
	}

	public IEnumerable<RibbonCommandInstance> ButtonItems
	{
		get
		{
			return _viewModel.ButtonItems;
		}
		set
		{
			_viewModel.ButtonItems = value;
		}
	}

	public DynamicButtonToolbar()
	{
		InitializeComponent();
		_viewModel = new DynamicButtonToolbarViewModel();
		((FrameworkElement)this).DataContext = _viewModel;
	}

}
