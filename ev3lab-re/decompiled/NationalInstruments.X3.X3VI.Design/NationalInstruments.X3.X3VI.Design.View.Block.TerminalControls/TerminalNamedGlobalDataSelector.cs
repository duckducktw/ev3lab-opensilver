using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.NamedGlobalData;
using NationalInstruments.X3.X3VI.Design.View.VariablesConstants;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalNamedGlobalDataSelector : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string Identifier = "NamedGlobalDataSelector";

	public const double CustomLeftOffset = 2.0;

	public const double CustomTopOffset = 0.0;

	public const string ControlValueName = "ControlValue";

	private X3Type _datumType;

	private string _controlValue;

	private BlockTerminalViewModel _blockTerminalViewModel;




	[Import]
	public NamedGlobalDataModelProvider NamedGlobalDataModelProvider { get; set; }

	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalNamedGlobalDataSelector()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += TerminalNamedGlobalDataSelector_Loaded;
		((UIElement)this).MouseEnter += TerminalNamedGlobalDataSelector_MouseEnter;
	}

	private void TerminalNamedGlobalDataSelector_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		ConfigurableMethodCall model = creator.BlockTerminalViewModel.Owner.Model;
		_datumType = X3DataTypeHelper.GetX3TypeFromDataType(model.GlobalDataType);
	}

	private void TerminalNamedGlobalDataSelector_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= TerminalNamedGlobalDataSelector_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			RefreshViewModel();
		}
	}

	private void RefreshViewModel()
	{
		List<NamedGlobalDatumViewModel> newViewModel = new List<NamedGlobalDatumViewModel>();
		string terminalVariableSelectorTitle = Blocks.TerminalVariableSelectorTitle;
		newViewModel.Add(new NamedGlobalDatumViewModel(terminalVariableSelectorTitle, NamedGlobalDatumViewModelKind.New));
		NamedGlobalDataModel model = NamedGlobalDataModelProvider.Model;
		if (model != null)
		{
			IEnumerable<NamedGlobalDatum> enumerable = model.Data.Where((NamedGlobalDatum t) => t.DatumType == _datumType && t.DatumKind == NamedGlobalDatumKind.Variable);
			NamedGlobalDatum match = enumerable.Where((NamedGlobalDatum t) => t.Name == X3Serialization.ParseString(ControlValue)).FirstOrDefault();
			if (match != null)
			{
				newViewModel.Add(new NamedGlobalDatumViewModel(match.Name, NamedGlobalDatumViewModelKind.Datum));
				enumerable = enumerable.Where((NamedGlobalDatum t) => t != match);
			}
			enumerable.ForEach((NamedGlobalDatum t) =>
			{
				newViewModel.Add(new NamedGlobalDatumViewModel(t.Name, NamedGlobalDatumViewModelKind.Datum));
			});
		}
		((FrameworkElement)Adorner).DataContext = newViewModel;
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 1)
		{
			return;
		}
		NamedGlobalDatumViewModel namedGlobalDatumViewModel = (NamedGlobalDatumViewModel)e.AddedItems[0];
		if (namedGlobalDatumViewModel.Kind == NamedGlobalDatumViewModelKind.New)
		{
			ToolChildWindow toolChildWindow = new ToolChildWindow();
			VariableCreator content = new VariableCreator(_datumType);
			toolChildWindow.ShowAndInitWindow(content);
			toolChildWindow.Closed += (object tcwSender, EventArgs tcwEventArgs) =>
			{
				if (content.CreatedDatumName != null)
				{
					ControlValue = X3Serialization.Serialize(content.CreatedDatumName);
				}
				PopupControlHelpers.ClosePopup((UserControl)(object)this);
			};
		}
		else
		{
			ControlValue = X3Serialization.Serialize(namedGlobalDatumViewModel.Name);
			PopupControlHelpers.ClosePopup((UserControl)(object)this);
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
