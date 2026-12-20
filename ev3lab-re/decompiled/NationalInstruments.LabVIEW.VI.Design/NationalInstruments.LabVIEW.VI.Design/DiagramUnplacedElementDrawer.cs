using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DiagramUnplacedElementDrawer : ContentControl
{


	public static Visibility TrayVisibility
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return PreferencesHelper.GetPreference<Visibility>(typeof(DiagramUnplacedElementDrawer), "TrayVisibility", (Visibility)0);
		}
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			PreferencesHelper.SetPreference(typeof(DiagramUnplacedElementDrawer), "TrayVisibility", value);
		}
	}

	public static PinnedState PinState
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DiagramUnplacedElementDrawer), "PinState", PinnedState.Pinned);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DiagramUnplacedElementDrawer), "PinState", value);
		}
	}

	public DiagramUnplacedElementDrawer()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		_unplacedItems.PinState = PinState;
		_unplacedItems.TrayVisibility = TrayVisibility;
		_unplacedItems.PropertyChanged += HandlePropertyChanged;
	}

	public void ShowUnplacedItem(DataItem forWho)
	{
		_unplacedItems.ShowUnplacedItem(forWho);
	}

	private void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (e.PropertyName == "TrayVisibility")
		{
			TrayVisibility = _unplacedItems.TrayVisibility;
		}
		else if (e.PropertyName == "PinState")
		{
			PinState = _unplacedItems.PinState;
		}
	}

}
