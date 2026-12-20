using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class TerminalEnumSelector : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string ControlValueName = "ControlValue";

	private bool _isArray;

	private List<EnumAdornerViewModel> _viewModel;

	private string _controlValue;

	private BlockTerminalViewModel _blockTerminalViewModel;





	public ReadOnlyCollection<EnumAdornerViewModel> ViewModel => new ReadOnlyCollection<EnumAdornerViewModel>(_viewModel);

	private IDataType DataType { get; set; }

	private IDataType ElementDataType { get; set; }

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
				UpdateVisual();
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	[Import]
	public IClient Client { get; set; }

	private Border EmptyHeaderBorder { get; set; }

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalEnumSelector(ValueDisplayDefinition definition, ICompositionHost host, bool isArray)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		host.CompositionContainer.SatisfyImportsOnce(this);
		InitializeComponent();
		_isArray = isArray;
		_viewModel = new List<EnumAdornerViewModel>();
		foreach (ValueDisplayEntry entry in definition.Entries)
		{
			if (entry is ValueDisplayPoint valueDisplayPoint)
			{
				EnumAdornerViewModel enumAdornerViewModel = null;
				ImageSource val = null;
				string imagePath = definition.GetImagePath(valueDisplayPoint);
				val = (ImageSource)((!Client.FileExistsCached(imagePath)) ? new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Block/TerminalControls/ValueDisplay/Resources/Value_Unknown.png", UriKind.Relative)) : new BitmapImage(Client.GetUriForFileRead(imagePath)));
				enumAdornerViewModel = ((!_isArray) ? new EnumAdornerViewModel(valueDisplayPoint.StringValue, valueDisplayPoint.DisplayName, val, valueDisplayPoint is ValueDisplayPointBoolean, valueDisplayPoint.IgnoreImageInAdorner) : new EnumArrayAdornerViewModel(valueDisplayPoint.StringValue, valueDisplayPoint.DisplayName, val));
				_viewModel.Add(enumAdornerViewModel);
			}
		}
		((FrameworkElement)Adorner).DataContext = this;
		((FrameworkElement)this).Loaded += TerminalEnumSelector_Loaded;
	}

	private void TerminalEnumSelector_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		EmptyHeaderBorder = (Border)Adorner.HeaderContent;
		((FrameworkElement)this).LayoutUpdated += TerminalEnumSelector_LayoutUpdated;
	}

	private void TerminalEnumSelector_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).ActualWidth % 2.0 == 0.0)
		{
			((FrameworkElement)EmptyHeaderBorder).Margin = new Thickness(-2.0, 2.0, 0.0, 0.0);
		}
		else
		{
			((FrameworkElement)EmptyHeaderBorder).Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		}
	}

	public void HideHeader()
	{
		Adorner.HideHeader = true;
	}

	private void UpdateVisual()
	{
		if (!_isArray)
		{
			return;
		}
		Array array = (Array)X3Serialization.NullSafeParse(_controlValue, DataType);
		if (array == null)
		{
			return;
		}
		foreach (object value in array)
		{
			List<EnumAdornerViewModel> viewModel = _viewModel;
			Func<EnumAdornerViewModel, bool> predicate = (EnumAdornerViewModel t) => object.Equals(X3Serialization.Parse(t.Value, DataType.GetElementType()), value);
			EnumArrayAdornerViewModel enumArrayAdornerViewModel = (EnumArrayAdornerViewModel)viewModel.Where(predicate).FirstOrDefault();
			if (enumArrayAdornerViewModel != null)
			{
				enumArrayAdornerViewModel.IsChecked = true;
			}
		}
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_isArray && e.AddedItems.Count == 1)
		{
			ControlValue = ((EnumAdornerViewModel)e.AddedItems[0]).Value;
			PopupControlHelpers.ClosePopup((UserControl)(object)this);
		}
	}

	private void ListBoxItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_isArray)
		{
			EnumArrayAdornerViewModel enumArrayAdornerViewModel = (EnumArrayAdornerViewModel)((FrameworkElement)sender).DataContext;
			enumArrayAdornerViewModel.IsChecked = !enumArrayAdornerViewModel.IsChecked;
			Array o = (from a in _viewModel
				where ((EnumArrayAdornerViewModel)a).IsChecked
				select X3Serialization.Parse(a.Value, ElementDataType)).ToArray();
			ControlValue = X3Serialization.Serialize(o);
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		DataType = creator.BlockTerminalViewModel.DataType;
		if (DataType.HasElementType)
		{
			ElementDataType = DataType.GetElementType();
		}
	}

}
