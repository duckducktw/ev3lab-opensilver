using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class UnplacedDataItemControl : UserControl, IAsyncTransactionCreator
{
	private bool _activeDocChangedRegistered;

	private ControlCreationInfo _creationInfo;

	private BindingHelper _modelBinding;

	private bool _loaded;

	private UnplacedElementDrawer _drawer;





	private DragOrClickHelper DragOrClickHelper { get; set; }

	private DataItem DataItem => ((FrameworkElement)this).DataContext as DataItem;

	public ITransactionManager TransactionManager => DataItem.TransactionManager;

	public UnplacedDataItemControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		_modelBinding = new BindingHelper();
		_modelBinding.PropertyChanged += HandleDataItemPropertyChanged;
		DragOrClickHelper = new DragOrClickHelper((FrameworkElement)(object)this);
		DragOrClickHelper.PeformClick += HandlePerformClick;
		DragOrClickHelper.PeformDrag += HandlePerformDrag;
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((UIElement)this).MouseEnter += HandleMouseEnter;
		((UIElement)this).MouseLeave += HandleMouseLeave;
	}

	internal void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		if (_loaded && (object)_drawer.SelectedItem != this)
		{
			_border.BorderBrush = (Brush)(object)Brushes.Transparent;
		}
	}

	internal void HandleMouseEnter(object sender, MouseEventArgs e)
	{
		if (_loaded && (object)_drawer.SelectedItem != this)
		{
			_border.BorderBrush = UnplacedElementDrawer.MouseOverBrush;
		}
	}

	internal void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (_loaded)
		{
			_drawer.SelectedItem = (FrameworkElement)(object)this;
		}
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_modelBinding.Value = null;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		_modelBinding.Value = DataItem;
		if (_creationInfo == null)
		{
			InitPaletteElement();
		}
		if (!_loaded)
		{
			_drawer = UIHelpers.GetParentOfType<UnplacedElementDrawer>((DependencyObject)(object)this, null);
			if (_drawer != null)
			{
				Binding val = new Binding("PinState");
				val.Source = _drawer;
				val.Converter = (IValueConverter)(object)new PinStateToVisibilityConverter();
				((FrameworkElement)_text).SetBinding(UIElement.VisibilityProperty, val);
				_drawer.PropertyChanged += HandleDrawerPropertyChanged;
				_loaded = true;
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

	private void HandleDataItemPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "DataType")
		{
			InitPaletteElement();
		}
	}

	private void InitPaletteElement()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		_creationInfo = GetPaletteElement();
		if (_creationInfo != null)
		{
			((UIElement)this).Visibility = (Visibility)0;
			_icon.Source = (ImageSource)new BitmapImage(new Uri(_creationInfo.PaletteElement.ImagePath, UriKind.Relative));
		}
		else
		{
			((UIElement)this).Visibility = (Visibility)1;
		}
	}

	private ControlCreationInfo GetPaletteElement()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return null;
		}
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument == null)
		{
			if (!_activeDocChangedRegistered)
			{
				_activeDocChangedRegistered = true;
				editSite.UserInterface.ActiveDocumentChanged += HandleActiveDocumentChanged;
			}
			return null;
		}
		if (DataItem.State != ContentState.Attached)
		{
			return null;
		}
		return DataItem.GetControlCreator();
	}

	private void HandleActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		editSite.UserInterface.ActiveDocumentChanged -= HandleActiveDocumentChanged;
		if (_creationInfo == null)
		{
			InitPaletteElement();
		}
	}

	private string GetMergeData()
	{
		string result = string.Empty;
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
		XamlElement xamlElement = DataItem.CreateDefaultXamlElement();
		if (xamlElement == null)
		{
			throw new InvalidOperationException("Dropped a visual on the front panel but could not get xamlElement.");
		}
		using (MemoryStream memoryStream = new MemoryStream())
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.IndentChars = "    ";
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlWriter xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings);
			MergeScriptBuilder mergeScriptBuilder = new MergeScriptBuilder();
			mergeScriptBuilder.BeginMergeGroup(".");
			List<Element> list = new List<Element>();
			list.Add(xamlElement);
			list.AddRange(list.OfType<IMergeSource>().SelectMany((IMergeSource x) => x.ItemsToAddToSelection).ToArray());
			list = list.Distinct().ToList();
			foreach (Element item in list)
			{
				MergeItemInfo info = new MergeItemInfo(item.Model.GenerateElementToString(item, PropertyContext.EmptyContext, null));
				mergeScriptBuilder.AddItem(info);
			}
			mergeScriptBuilder.EndMergeGroup();
			mergeScriptBuilder.WriteToStream(xmlWriter);
			xmlWriter.Flush();
			memoryStream.Flush();
			byte[] array = memoryStream.ToArray();
			result = Encoding.UTF8.GetString(array, 0, array.Length);
		}
		activeTransaction.Cancel();
		return result;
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

	internal void HandlePerformClick(object sender, EventArgs e)
	{
		DesignerPalette.SetSelectedPaletteElements(new string[1] { GetMergeData() });
	}

	public void CompleteTransaction(bool cancel)
	{
		_drawer.SelectedItem = null;
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		if (newTransaction is PlacementHelper)
		{
			return TransactionTransferPolicy.PassOwnership;
		}
		return TransactionTransferPolicy.CancelCurrent;
	}

}
