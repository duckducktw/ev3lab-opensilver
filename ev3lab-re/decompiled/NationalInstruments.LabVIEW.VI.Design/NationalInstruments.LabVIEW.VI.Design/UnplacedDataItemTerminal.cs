using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class UnplacedDataItemTerminal : UserControl
{
	private bool _loaded;

	private UnplacedElementDrawer _drawer;




	private DragOrClickHelper DragOrClickHelper { get; set; }

	private DataItem DataItem => ((FrameworkElement)this).DataContext as DataItem;

	public UnplacedDataItemTerminal()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		InitializeComponent();
		DragOrClickHelper = new DragOrClickHelper((FrameworkElement)(object)this);
		DragOrClickHelper.PeformClick += HandlePerformClick;
		DragOrClickHelper.PeformDrag += HandlePerformDrag;
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((UIElement)this).MouseEnter += HandleMouseEnter;
		((UIElement)this).MouseLeave += HandleMouseLeave;
		((FrameworkElement)this).Loaded += UnplacedDataItemTerminal_Loaded;
	}

	private void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		if (_loaded && (object)_drawer.SelectedItem != this)
		{
			_border.BorderBrush = (Brush)(object)Brushes.Transparent;
		}
	}

	private void HandleMouseEnter(object sender, MouseEventArgs e)
	{
		if (_loaded && (object)_drawer.SelectedItem != this)
		{
			_border.BorderBrush = UnplacedElementDrawer.MouseOverBrush;
		}
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (_loaded)
		{
			_drawer.SelectedItem = (FrameworkElement)(object)this;
		}
	}

	private void UnplacedDataItemTerminal_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (!_loaded)
		{
			_drawer = UIHelpers.GetParentOfType<UnplacedElementDrawer>((DependencyObject)(object)this, null);
			if (_drawer != null)
			{
				Binding val = new Binding("PinState");
				val.Source = _drawer;
				val.Converter = (IValueConverter)(object)new PinStateToVisibilityConverter();
				((FrameworkElement)_text).SetBinding(UIElement.VisibilityProperty, val);
				_loaded = true;
				_drawer.PropertyChanged += HandleDrawerPropertyChanged;
			}
		}
	}

	private void HandleDrawerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedItem")
		{
			if ((object)_drawer.SelectedItem != this)
			{
				_border.BorderBrush = (Brush)(object)Brushes.Transparent;
				_border.Background = (Brush)(object)Brushes.Transparent;
			}
			else
			{
				_border.BorderBrush = UnplacedElementDrawer.SelectedBrush;
				_border.Background = UnplacedElementDrawer.SelectedBackground;
			}
		}
	}

	private string GetMergeData()
	{
		MergeScriptBuilder mergeScriptBuilder = new MergeScriptBuilder();
		mergeScriptBuilder.BeginMergeGroup(".");
		string code = string.Format(CultureInfo.InvariantCulture, "<DataAccessor xmlns=\"http://www.ni.com/VirtualInstrument.xsd\" DataItem=\"{0}\"><Terminal Direction=\"{1}\"/></DataAccessor>", new object[2]
		{
			EscapeXmlChars(DataItem.Name.ToString()),
			(DataItem.DefaultTerminalDirection == Direction.Input) ? "Input" : "Output"
		});
		MergeItemInfo mergeItemInfo = new MergeItemInfo(code);
		mergeItemInfo.Path = ".";
		mergeScriptBuilder.AddItem(mergeItemInfo);
		mergeScriptBuilder.EndMergeGroup();
		return mergeScriptBuilder.ToString();
	}

	private string EscapeXmlChars(string toEscape)
	{
		return toEscape.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
			.Replace("\"", "&quot;");
	}

	private void HandlePerformDrag(object sender, EventArgs e)
	{
		DragInformation dragInformation = new DragInformation(GetMergeData(), string.Empty, DragAction.Placement);
		NationalInstruments.Core.Platform.Restricted.IDataObject dataObject = new NationalInstruments.Core.Platform.Restricted.DataObject("PersistentObject", dragInformation, autoConvert: true);
		dataObject.SetData("System.String", dragInformation.GenerateSerializedElements(), convert: true);
		DragDropSupport.PlatformDoDragDrop((DependencyObject)(object)this, dataObject, DragDropEffects.Scroll | DragDropEffects.Copy, null);
	}

	private void DragDropComplete(DragDropEffects effects)
	{
		_drawer.SelectedItem = null;
	}

	private void HandlePerformClick(object sender, EventArgs e)
	{
		DesignerPalette.SetSelectedPaletteElements(new string[1] { GetMergeData() });
	}

}
