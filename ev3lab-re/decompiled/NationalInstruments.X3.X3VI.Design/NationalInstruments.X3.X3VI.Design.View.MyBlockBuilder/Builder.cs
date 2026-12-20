using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Xml;
using System.Xml.Linq;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public partial class Builder : UserControl, IToolChildWindowContent
{
	public const int MyBlockNameMaxNameLength = 26;

	private const string MyBlockNameAllowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789_";

	private const string MyBlockNameRegexPattern = "[^a-zA-Z0-9_]";

	private WizardData _wizardData;

	private FinishWizard _postWizardExecute;

	private ToolChildWindow _parentChildWindow;

	private SelectionTool _selectionTool;

	private XDocument _xml;

	private bool _canceled = true;

	private static List<MyBlockBuilderAdornerPopupViewModel> _adornerList = new List<MyBlockBuilderAdornerPopupViewModel>
	{
		new MyBlockBuilderAdornerPopupViewModel
		{
			AdornerPopupType = MyBlockAdornerPopupType.TextInput,
			Name = NationalInstruments.X3.Localization.MyBlockBuilder.PopupAdornerTextInput,
			ImagePath = "Resources/num-input.png"
		},
		new MyBlockBuilderAdornerPopupViewModel
		{
			AdornerPopupType = MyBlockAdornerPopupType.HorizontalSlider,
			Name = NationalInstruments.X3.Localization.MyBlockBuilder.PopupAdornerHorizontalSlider,
			ImagePath = "Resources/myblock-horizontal-slider.png"
		},
		new MyBlockBuilderAdornerPopupViewModel
		{
			AdornerPopupType = MyBlockAdornerPopupType.VerticalSlider,
			Name = NationalInstruments.X3.Localization.MyBlockBuilder.PopupAdornerVerticalSlider,
			ImagePath = "Resources/myblock-vertical-slider.png"
		}
	};

	private static List<Uri> _blockIconPathList;

	private static List<Uri> _terminalIconPathList;

	private static bool _iconPathsLoaded;

	private IList<MyBlockBuilderTerminalViewModel> _cachedTerminalViewModels = new List<MyBlockBuilderTerminalViewModel>();

	private Dictionary<WireableTerminal, List<WireableTerminal>> _cachedTerminalWiringDictionary = new Dictionary<WireableTerminal, List<WireableTerminal>>();

	private bool _firstLoad = true;
































	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public MyBlockBuilderViewModel ViewModel => (MyBlockBuilderViewModel)((FrameworkElement)this).DataContext;

	public ModalityState ModalityState => ModalityState.Modal;

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	public Builder(FinishWizard PostWizardExecute, WizardData wizardData, bool isNewMyBlock)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		_wizardData = wizardData;
		_postWizardExecute = PostWizardExecute;
		InitializeComponent();
		((Control)_finishButton).IsEnabled = false;
		MyBlockBuilderViewModel myBlockBuilderViewModel = (MyBlockBuilderViewModel)(((FrameworkElement)this).DataContext = new MyBlockBuilderViewModel
		{
			IsNewMyBlock = isNewMyBlock
		});
		myBlockBuilderViewModel.Terminals.CollectionChanged += Terminals_CollectionChanged;
		((ItemsControl)_terminalPopupAdornerListBox).ItemsSource = _adornerList;
		((TextBox)_myBlockNameTextBox).MaxLength = 26;
		HideTerminalTabs();
		((FrameworkElement)this).Loaded += Builder_Loaded;
	}

	private void Terminals_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (ViewModel.Terminals.Count == 0)
		{
			HideTerminalTabs();
		}
		else
		{
			ShowTerminalTabs();
		}
		ObservableCollection<MyBlockBuilderTerminalViewModel> observableCollection = (ObservableCollection<MyBlockBuilderTerminalViewModel>)sender;
		for (int i = 0; i < observableCollection.Count; i++)
		{
			observableCollection[i].CanMoveLeft = i != 0;
			observableCollection[i].CanMoveRight = i != observableCollection.Count - 1;
		}
	}

	private void Builder_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= Builder_Loaded;
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		DesignerEditControl designer = editSite.EditControl.Designer;
		editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
		_selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)designer);
		LoadIconsOnce();
		((ItemsControl)_myBlockIconListBox).ItemsSource = _blockIconPathList;
		((ItemsControl)_myTerminalIconListBox).ItemsSource = _terminalIconPathList;
		if (ViewModel.IsNewMyBlock)
		{
			foreach (MyBlockBuilderTerminalViewModel terminal in ViewModel.Terminals)
			{
				if (terminal.IconUri == null)
				{
					terminal.IconUri = _terminalIconPathList[0];
				}
			}
			SetupTerminals();
			if (ViewModel.Terminals.Count > 0)
			{
				foreach (MyBlockBuilderTerminalViewModel terminal2 in ViewModel.Terminals)
				{
					terminal2.IconUri = (Uri)((PresentationFrameworkCollection<object>)(object)((ItemsControl)_myTerminalIconListBox).Items)[0];
				}
			}
		}
		else
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(_wizardData.NewDocument.DocumentName);
			if (!string.IsNullOrEmpty(fileNameWithoutExtension))
			{
				ViewModel.Name = fileNameWithoutExtension;
				ViewModel.NameOriginalValue = fileNameWithoutExtension;
				BlockDefinition myBlock = BlockCollectionModel.GetMyBlock(fileNameWithoutExtension);
				if (myBlock != null)
				{
					ViewModel.Description = ((!string.IsNullOrEmpty(myBlock.Description)) ? myBlock.Description : ViewModel.Description);
					LoadTerminals(myBlock.ParamInfoList);
					string path = myBlock.PaletteIcon.Replace("Palette", "Diagram");
					SetSelectedItemAndIndexInListBox(_myBlockIconListBox, Path.GetFileName(path));
				}
			}
		}
		if (ViewModel.Terminals.Count > 0)
		{
			ShowTerminalTabs();
			ToggleOneTerminalButtonUntoggleAllOthers(ViewModel.Terminals[0]);
		}
	}

	private void LoadIconsOnce()
	{
		if (_iconPathsLoaded)
		{
			return;
		}
		_blockIconPathList = new List<Uri>();
		_terminalIconPathList = new List<Uri>();
		string path = Client.AbsolutizePath(Path.Combine(Pseudopaths.ResourcesDirectory, "MyBlocks", "images"));
		IEnumerable<string> enumerable = Directory.EnumerateFiles(path);
		foreach (string item in enumerable)
		{
			string text = Path.GetFileName(item).ToUpperInvariant();
			if (text.StartsWith("POLYGROUP") && item.EndsWith("_Diagram.png"))
			{
				_blockIconPathList.Add(Client.GetUriForFileRead(item));
			}
			else if (text.StartsWith("IDENTIFICATION") && item.EndsWith(".png"))
			{
				_terminalIconPathList.Add(Client.GetUriForFileRead(item));
			}
		}
		Uri uri = ListHelper.Find(_terminalIconPathList, (Uri a) => Path.GetFileName(a.AbsolutePath) == "Identification_0010_Text.png");
		if (uri != null && _terminalIconPathList.Count > 10)
		{
			_terminalIconPathList.Remove(uri);
			_terminalIconPathList.Insert(10, uri);
		}
		_iconPathsLoaded = true;
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = MessagesWarningsErrors.MyBlockBuilderTitle;
		_parentChildWindow.Closed += _parentChildWindow_Closed;
	}

	private void ShowTerminalTabs()
	{
		((UIElement)_myblockParameterIconsTab).Visibility = (Visibility)0;
		((UIElement)_myblockParameterSetupTab).Visibility = (Visibility)0;
	}

	private void HideTerminalTabs()
	{
		_myBlockTabControl.SelectedItem = _myBlockIconsTab;
		((UIElement)_myblockParameterIconsTab).Visibility = (Visibility)1;
		((UIElement)_myblockParameterSetupTab).Visibility = (Visibility)1;
	}

	private void SetupTerminals()
	{
		IList<DataItem> dataItems = ((VIDocument)_wizardData.NewDocument).VirtualInstrument.DataItems;
		foreach (DataItem item in dataItems)
		{
			if (!item.ForCall)
			{
				continue;
			}
			X3Type x3TypeFromDataType = X3DataTypeHelper.GetX3TypeFromDataType(item.DataType);
			switch (x3TypeFromDataType)
			{
			case X3Type.X3Numeric:
			case X3Type.X3String:
			case X3Type.X3Boolean:
			case X3Type.X3NumericArray:
			case X3Type.X3BooleanArray:
			{
				string uniqueName = GetUniqueName(item.Name.ToString(), ViewModel.Terminals.Select((MyBlockBuilderTerminalViewModel a) => a.Name));
				ViewModel.Terminals.Add(new MyBlockBuilderTerminalViewModel
				{
					Name = uniqueName,
					CanDelete = false,
					IsInput = (item.CallDirection == ParameterCallDirection.Input),
					TerminalDataType = x3TypeFromDataType,
					DataItem = item
				});
				break;
			}
			}
		}
		if (ViewModel.Terminals.Count > 0 && ViewModel.CurrentTerminal == null)
		{
			ToggleTerminalButton(ViewModel.Terminals[0]);
		}
	}

	private void LoadTerminals(List<ParamInfo> paramInfoList)
	{
		foreach (ParamInfo paramInfo in paramInfoList)
		{
			bool flag = true;
			string name = paramInfo.Name;
			DataItem dataItem = ((VIDocument)_wizardData.NewDocument).VirtualInstrument.DataItems.FirstOrDefault((DataItem di) => di.Name.ToString() == name);
			if (dataItem == null || dataItem.DefaultValue == null)
			{
				continue;
			}
			X3Type x3TypeFromDataType = X3DataTypeHelper.GetX3TypeFromDataType(dataItem.DataType);
			MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel = new MyBlockBuilderTerminalViewModel();
			myBlockBuilderTerminalViewModel.Name = name;
			myBlockBuilderTerminalViewModel.CanDelete = true;
			myBlockBuilderTerminalViewModel.IsInput = dataItem.CallDirection == ParameterCallDirection.Input;
			myBlockBuilderTerminalViewModel.TerminalDataType = x3TypeFromDataType;
			myBlockBuilderTerminalViewModel.DataItem = dataItem;
			myBlockBuilderTerminalViewModel.IconUri = SetSelectedItemAndIndexInListBox(_myTerminalIconListBox, Path.GetFileName(paramInfo.IdentificationPath));
			MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel2 = myBlockBuilderTerminalViewModel;
			switch (x3TypeFromDataType)
			{
			case X3Type.X3Boolean:
				myBlockBuilderTerminalViewModel2.DefaultValueBoolean = Convert.ToBoolean(dataItem.DefaultValue.ToString());
				break;
			case X3Type.X3Numeric:
			{
				myBlockBuilderTerminalViewModel2.DefaultValueNumber = dataItem.DefaultValue.ToString();
				if (x3TypeFromDataType != X3Type.X3Numeric || !myBlockBuilderTerminalViewModel2.IsInput)
				{
					break;
				}
				MyBlockAdornerPopupType adornerPopupType = MyBlockAdornerPopupType.TextInput;
				if (!string.IsNullOrEmpty(paramInfo.ConfigurationPath))
				{
					if (paramInfo.ConfigurationPath.Contains("Horizontal"))
					{
						adornerPopupType = MyBlockAdornerPopupType.HorizontalSlider;
					}
					else if (paramInfo.ConfigurationPath.Contains("Vertical"))
					{
						adornerPopupType = MyBlockAdornerPopupType.VerticalSlider;
					}
				}
				myBlockBuilderTerminalViewModel2.AdornerPopupType = adornerPopupType;
				if (myBlockBuilderTerminalViewModel2.AdornerPopupType != MyBlockAdornerPopupType.TextInput)
				{
					myBlockBuilderTerminalViewModel2.Min = paramInfo.MinValue;
					myBlockBuilderTerminalViewModel2.Max = paramInfo.MaxValue;
				}
				break;
			}
			case X3Type.X3String:
				myBlockBuilderTerminalViewModel2.DefaultValueText = dataItem.DefaultValue.ToString();
				break;
			case X3Type.X3NumericArray:
				myBlockBuilderTerminalViewModel2.DefaultValueNumericArray = string.Join(";", (float[])dataItem.DefaultValue);
				break;
			case X3Type.X3BooleanArray:
			{
				string serializedValueString = FixArrayString(string.Join(",", (bool[])dataItem.DefaultValue));
				myBlockBuilderTerminalViewModel2.DefaultValueBooleanArray = UnFixArrayString(ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString(serializedValueString, BuiltinDataType.BooleanArray1D));
				break;
			}
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				ViewModel.Terminals.Add(myBlockBuilderTerminalViewModel2);
				_cachedTerminalViewModels.Add(myBlockBuilderTerminalViewModel2);
			}
		}
		if (ViewModel.Terminals.Count > 0 && ViewModel.CurrentTerminal == null)
		{
			ToggleTerminalButton(ViewModel.Terminals[0]);
		}
		VirtualInstrument virtualInstrument = ((VIDocument)_wizardData.NewDocument).VirtualInstrument;
		ConfigurableMegaAccessor megaAccessor = GetMegaAccessor(virtualInstrument, ConfigurableMegaAccessorType.Input);
		ConfigurableMegaAccessor megaAccessor2 = GetMegaAccessor(virtualInstrument, ConfigurableMegaAccessorType.Output);
		IEnumerable<Terminal> enumerable = new List<Terminal>();
		if (megaAccessor != null)
		{
			enumerable = megaAccessor.OutputTerminals;
		}
		if (megaAccessor2 != null)
		{
			enumerable = enumerable.Concat(megaAccessor2.InputTerminals);
		}
		foreach (WireableTerminal item in enumerable)
		{
			Wire wire = ((item.ConnectedWireTerminal != null) ? item.ConnectedWireTerminal.Wire : null);
			if (wire != null)
			{
				_cachedTerminalWiringDictionary[item] = wire.Terminals.Select((Terminal t) => t.ConnectedTerminal).Cast<WireableTerminal>().ToList();
			}
		}
	}

	private string GetUniqueName(string name, IEnumerable<string> nameList)
	{
		string text = name;
		int num = 1;
		while (nameList.Contains(text))
		{
			text = name + num;
			num++;
		}
		return text;
	}

	private void ToggleOneTerminalButtonUntoggleAllOthers(MyBlockBuilderTerminalViewModel terminalViewModel)
	{
		foreach (MyBlockBuilderTerminalViewModel terminal in ViewModel.Terminals)
		{
			terminal.IsToggled = false;
		}
		if (terminalViewModel != null)
		{
			terminalViewModel.IsToggled = true;
		}
	}

	private void ToggleTerminalButton(MyBlockBuilderTerminalViewModel terminalViewModel)
	{
		ToggleOneTerminalButtonUntoggleAllOthers(terminalViewModel);
		ViewModel.CurrentTerminal = terminalViewModel;
		UpdateTerminalVisual();
	}

	private void TerminalToggleButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ToggleButton val = (ToggleButton)sender;
		ToggleTerminalButton((MyBlockBuilderTerminalViewModel)((FrameworkElement)val).DataContext);
	}

	private void AddTerminalButton_Click(object sender, RoutedEventArgs e)
	{
		if (ViewModel.Terminals.Count < 10)
		{
			ViewModel.CurrentTerminal = null;
			MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel = new MyBlockBuilderTerminalViewModel();
			myBlockBuilderTerminalViewModel.Name = string.Empty;
			MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel2 = myBlockBuilderTerminalViewModel;
			ViewModel.Terminals.Add(myBlockBuilderTerminalViewModel2);
			ToggleTerminalButton(myBlockBuilderTerminalViewModel2);
		}
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.CurrentTerminal.TerminalDataType = (X3Type)Enum.Parse(typeof(X3Type), (string)((FrameworkElement)(ComboBoxItem)((Selector)_dataTypeComboBox).SelectedItem).Tag, ignoreCase: false);
		UpdateTerminalVisual();
	}

	private void InputRadioButton_Click(object sender, RoutedEventArgs e)
	{
		((MyBlockBuilderTerminalViewModel)((FrameworkElement)(FakeRadioButton)sender).DataContext).IsInput = true;
		UpdateTerminalVisual();
	}

	private void OutputRadioButton_Click(object sender, RoutedEventArgs e)
	{
		((MyBlockBuilderTerminalViewModel)((FrameworkElement)(FakeRadioButton)sender).DataContext).IsInput = false;
		UpdateTerminalVisual();
	}

	private void _booleanDefaultValueTrueRadio_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.CurrentTerminal.DefaultValueBoolean = true;
	}

	private void _booleanDefaultValueFalseRadio_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.CurrentTerminal.DefaultValueBoolean = false;
	}

	private void UpdateTerminalVisual()
	{
		if (ViewModel.CurrentTerminal == null)
		{
			X3Log.DebugLog.Assert(condition: false, " Shouldn't be calling UpdateVisual when we don't have a terminal selected");
			return;
		}
		((UIElement)_addTerminalButton).Visibility = (Visibility)1;
		CollapseNumberDefaultValue();
		CollapseBooleanDefaultValue();
		CollapseTextDefaultValue();
		CollapseNumericArrayDefaultValue();
		CollapseBooleanArrayDefaultValue();
		((UIElement)_terminalPopupAdornerGrid).Visibility = (Visibility)1;
		CollapseMinMax();
		if (ViewModel.Terminals.Count < 10)
		{
			((UIElement)_addTerminalButton).Visibility = (Visibility)0;
		}
		((TextBox)_numberDefaultValueTextBox).Text = ConfiguredValueUtilities.GetUserValueString(0);
		((TextBox)_maxTextBox).Text = ConfiguredValueUtilities.GetUserValueString(100);
		((TextBox)_minTextBox).Text = ConfiguredValueUtilities.GetUserValueString(-100);
		((TextBox)_numericArrayDefaultValueTextBox).Text = UnFixArrayString(ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString("[1,2,3]", BuiltinDataType.SingleArray1D));
		((TextBox)_booleanArrayDefaultValueTextBox).Text = UnFixArrayString(ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString("[true,true,false]", BuiltinDataType.BooleanArray1D));
		switch (ViewModel.CurrentTerminal.TerminalDataType)
		{
		case X3Type.X3Numeric:
			((Selector)_dataTypeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)_dataTypeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "X3Numeric";
			}).Single();
			if (ViewModel.CurrentTerminal.IsInput)
			{
				((TextBox)_numberDefaultValueTextBox).Text = ViewModel.CurrentTerminal.DefaultValueNumber;
				((TextBox)_maxTextBox).Text = ViewModel.CurrentTerminal.Max;
				((TextBox)_minTextBox).Text = ViewModel.CurrentTerminal.Min;
				ShowNumberDefaultValue();
				((UIElement)_terminalPopupAdornerGrid).Visibility = (Visibility)0;
				SelectCurrentPopup(ViewModel.CurrentTerminal.AdornerPopupType);
				if (ViewModel.CurrentTerminal.HasMaxAndMin)
				{
					ShowMinMax();
				}
			}
			break;
		case X3Type.X3Boolean:
			((Selector)_dataTypeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)_dataTypeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "X3Boolean";
			}).Single();
			if (ViewModel.CurrentTerminal.IsInput)
			{
				ShowBooleanDefaultValue();
			}
			break;
		case X3Type.X3String:
			((Selector)_dataTypeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)_dataTypeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "X3String";
			}).Single();
			if (ViewModel.CurrentTerminal.IsInput)
			{
				ShowTextDefaultValue();
			}
			break;
		case X3Type.X3NumericArray:
			((Selector)_dataTypeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)_dataTypeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "X3NumericArray";
			}).Single();
			if (ViewModel.CurrentTerminal.IsInput)
			{
				((TextBox)_numericArrayDefaultValueTextBox).Text = ViewModel.CurrentTerminal.DefaultValueNumericArray;
				ShowNumericArrayDefaultValue();
			}
			break;
		case X3Type.X3BooleanArray:
			((Selector)_dataTypeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)_dataTypeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "X3BooleanArray";
			}).Single();
			if (ViewModel.CurrentTerminal.IsInput)
			{
				((TextBox)_booleanArrayDefaultValueTextBox).Text = ViewModel.CurrentTerminal.DefaultValueBooleanArray;
				ShowBooleanArrayDefaultValue();
			}
			break;
		default:
			throw new ArgumentException("Invalid Case");
		}
		string fileName = ((ViewModel.CurrentTerminal.IconUri != null) ? Path.GetFileName(ViewModel.CurrentTerminal.IconUri.LocalPath) : string.Empty);
		ViewModel.CurrentTerminal.IconUri = SetSelectedItemAndIndexInListBox(_myTerminalIconListBox, fileName);
		ValidateInput();
	}

	private Uri SetSelectedItemAndIndexInListBox(ListBox listbox, string fileName)
	{
		if (listbox != null)
		{
			bool flag = false;
			int num = 0;
			if (!string.IsNullOrEmpty(fileName))
			{
				foreach (Uri item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)listbox).Items)
				{
					string fileName2 = Path.GetFileName(item.LocalPath);
					if (fileName.Equals(fileName2))
					{
						((Selector)listbox).SelectedItem = item;
						((Selector)listbox).SelectedIndex = num;
						flag = true;
						break;
					}
					num++;
				}
			}
			if (!flag)
			{
				((Selector)listbox).SelectedIndex = 0;
				((Selector)listbox).SelectedItem = (Uri)((PresentationFrameworkCollection<object>)(object)((ItemsControl)listbox).Items)[0];
			}
			return (Uri)((Selector)listbox).SelectedItem;
		}
		return null;
	}

	private void ShowNumberDefaultValue()
	{
		((UIElement)_numberDefaultValueLabel).Visibility = (Visibility)0;
		((UIElement)_numberDefaultValueTextBox).Visibility = (Visibility)0;
	}

	private void ShowTextDefaultValue()
	{
		((UIElement)_textDefaultValueLabel).Visibility = (Visibility)0;
		((UIElement)_textDefaultValueTextBox).Visibility = (Visibility)0;
	}

	private void ShowBooleanDefaultValue()
	{
		((UIElement)_booleanDefaultValueLabel).Visibility = (Visibility)0;
		((UIElement)_booleanDefaultValueTrueRadio).Visibility = (Visibility)0;
		((UIElement)_booleanDefaultValueFalseRadio).Visibility = (Visibility)0;
	}

	private void ShowNumericArrayDefaultValue()
	{
		((UIElement)_numericArrayDefaultValueLabel).Visibility = (Visibility)0;
		((UIElement)_numericArrayDefaultValueTextBox).Visibility = (Visibility)0;
	}

	private void ShowBooleanArrayDefaultValue()
	{
		((UIElement)_booleanArrayDefaultValueLabel).Visibility = (Visibility)0;
		((UIElement)_booleanArrayDefaultValueTextBox).Visibility = (Visibility)0;
	}

	private void CollapseNumberDefaultValue()
	{
		((UIElement)_numberDefaultValueLabel).Visibility = (Visibility)1;
		((UIElement)_numberDefaultValueTextBox).Visibility = (Visibility)1;
	}

	private void CollapseTextDefaultValue()
	{
		((UIElement)_textDefaultValueLabel).Visibility = (Visibility)1;
		((UIElement)_textDefaultValueTextBox).Visibility = (Visibility)1;
	}

	private void CollapseBooleanDefaultValue()
	{
		((UIElement)_booleanDefaultValueLabel).Visibility = (Visibility)1;
		((UIElement)_booleanDefaultValueTrueRadio).Visibility = (Visibility)1;
		((UIElement)_booleanDefaultValueFalseRadio).Visibility = (Visibility)1;
	}

	private void CollapseNumericArrayDefaultValue()
	{
		((UIElement)_numericArrayDefaultValueLabel).Visibility = (Visibility)1;
		((UIElement)_numericArrayDefaultValueTextBox).Visibility = (Visibility)1;
	}

	private void CollapseBooleanArrayDefaultValue()
	{
		((UIElement)_booleanArrayDefaultValueLabel).Visibility = (Visibility)1;
		((UIElement)_booleanArrayDefaultValueTextBox).Visibility = (Visibility)1;
	}

	private void ShowMinMax()
	{
		((UIElement)_minTextBlock).Visibility = (Visibility)0;
		((UIElement)_minTextBox).Visibility = (Visibility)0;
		((UIElement)_maxTextBlock).Visibility = (Visibility)0;
		((UIElement)_maxTextBox).Visibility = (Visibility)0;
	}

	private void CollapseMinMax()
	{
		((UIElement)_minTextBlock).Visibility = (Visibility)1;
		((UIElement)_minTextBox).Visibility = (Visibility)1;
		((UIElement)_maxTextBlock).Visibility = (Visibility)1;
		((UIElement)_maxTextBox).Visibility = (Visibility)1;
	}

	private void _terminalPopupAdornerListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			ViewModel.CurrentTerminal.AdornerPopupType = ((MyBlockBuilderAdornerPopupViewModel)e.AddedItems[0]).AdornerPopupType;
		}
		UpdateTerminalVisual();
	}

	private void SelectCurrentPopup(MyBlockAdornerPopupType myBlockAdornerPopup)
	{
		MyBlockBuilderAdornerPopupViewModel selectedItem = _adornerList.Where((MyBlockBuilderAdornerPopupViewModel a) => a.AdornerPopupType == myBlockAdornerPopup).First();
		((Selector)_terminalPopupAdornerListBox).SelectedItem = selectedItem;
	}

	private void DeleteTerminal_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Button val = (Button)sender;
		MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel = (MyBlockBuilderTerminalViewModel)((FrameworkElement)val).DataContext;
		if (myBlockBuilderTerminalViewModel.CanDelete)
		{
			int num = ViewModel.Terminals.IndexOf(myBlockBuilderTerminalViewModel);
			X3Log.DebugLog.Assert(num >= 0, "Warning: index < 0");
			X3Log.DebugLog.Assert(num < ViewModel.Terminals.Count, "Warning: index >= ViewModel.Terminals.Count");
			ViewModel.Terminals.RemoveAt(num);
			if (num >= 0 && num < ViewModel.Terminals.Count)
			{
				ToggleTerminalButton(ViewModel.Terminals[num]);
			}
			else if (num > 0 && num == ViewModel.Terminals.Count)
			{
				ToggleTerminalButton(ViewModel.Terminals[num - 1]);
			}
			else
			{
				ViewModel.CurrentTerminal = null;
			}
		}
	}

	private void MoveTerminalLeft_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Button val = (Button)sender;
		MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel = (MyBlockBuilderTerminalViewModel)((FrameworkElement)val).DataContext;
		X3Log.DebugLog.Assert(ViewModel.CurrentTerminal == myBlockBuilderTerminalViewModel, "Warning: ViewModel.CurrentTerminal == terminal");
		int num = ViewModel.Terminals.IndexOf(myBlockBuilderTerminalViewModel);
		if (num > 0 && num < ViewModel.Terminals.Count)
		{
			ViewModel.Terminals.RemoveAt(num);
			ViewModel.Terminals.Insert(num - 1, myBlockBuilderTerminalViewModel);
		}
	}

	private void MoveTerminalRight_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Button val = (Button)sender;
		MyBlockBuilderTerminalViewModel myBlockBuilderTerminalViewModel = (MyBlockBuilderTerminalViewModel)((FrameworkElement)val).DataContext;
		X3Log.DebugLog.Assert(ViewModel.CurrentTerminal == myBlockBuilderTerminalViewModel, "Warning: ViewModel.CurrentTerminal == terminal");
		int num = ViewModel.Terminals.IndexOf(myBlockBuilderTerminalViewModel);
		if (num >= 0 && num < ViewModel.Terminals.Count - 1)
		{
			ViewModel.Terminals.RemoveAt(num);
			ViewModel.Terminals.Insert(num + 1, myBlockBuilderTerminalViewModel);
		}
	}

	private void Finish_Click(object sender, RoutedEventArgs e)
	{
		XDocument xDocument = new XDocument();
		XElement xElement = new XElement("EditorDefinitions");
		xDocument.Add(xElement);
		XElement xElement2 = new XElement("PolyGroups");
		xElement.Add(xElement2);
		XElement xElement3 = new XElement("PolyGroup", new XAttribute("BlockFamily", "My"));
		if (ViewModel.IconUri != null && ViewModel.IconUri.LocalPath != null)
		{
			string fileName = Path.GetFileName(ViewModel.IconUri.LocalPath);
			string value = fileName[..fileName.LastIndexOf("_Diagram")];
			xElement3.Add(new XAttribute("IconBaseName", value));
		}
		xElement2.Add(xElement3);
		XElement xElement4 = new XElement("Block");
		xElement3.Add(xElement4);
		xElement4.Add(new XElement("Mode", "MyBlock"));
		xElement4.Add(new XElement("Description", ViewModel.Description));
		xElement4.Add(new XElement("Reference", new XAttribute("Type", "VILib")));
		XElement content = new XElement("PaletteInfo", new XAttribute("Weight", "0.5"));
		xElement4.Add(content);
		foreach (MyBlockBuilderTerminalViewModel terminal in ViewModel.Terminals)
		{
			XElement xElement5 = new XElement("ParamInfo");
			xElement4.Add(xElement5);
			xElement5.Add(new XAttribute("Name", terminal.Name), new XAttribute("DisplayName", terminal.Name), new XAttribute("Direction", terminal.IsInput ? "Input" : "Output"));
			if (terminal.IconUri != null && terminal.IconUri.LocalPath != null)
			{
				xElement5.Add(new XAttribute("Identification", Path.GetFileName(terminal.IconUri.LocalPath)));
			}
			switch (terminal.TerminalDataType)
			{
			case X3Type.X3Numeric:
				xElement5.Add(new XAttribute("DataType", "Single"));
				if (terminal.IsInput)
				{
					xElement5.Add(new XAttribute("DefaultValue", ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(terminal.DefaultValueNumber, BuiltinDataType.Single)));
					if (terminal.AdornerPopupType == MyBlockAdornerPopupType.VerticalSlider)
					{
						xElement5.Add(new XAttribute("Configuration", "SliderVertical.custom"));
						xElement5.Add(new XAttribute("MinValue", ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(terminal.Min, BuiltinDataType.Single)));
						xElement5.Add(new XAttribute("MaxValue", ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(terminal.Max, BuiltinDataType.Single)));
					}
					else if (terminal.AdornerPopupType == MyBlockAdornerPopupType.HorizontalSlider)
					{
						xElement5.Add(new XAttribute("Configuration", "SliderHorizontal.custom"));
						xElement5.Add(new XAttribute("MinValue", ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(terminal.Min, BuiltinDataType.Single)));
						xElement5.Add(new XAttribute("MaxValue", ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(terminal.Max, BuiltinDataType.Single)));
					}
				}
				break;
			case X3Type.X3Boolean:
				xElement5.Add(new XAttribute("DataType", "Boolean"));
				if (terminal.IsInput)
				{
					xElement5.Add(new XAttribute("DefaultValue", terminal.DefaultValueBoolean.ToString()));
				}
				break;
			case X3Type.X3String:
				xElement5.Add(new XAttribute("DataType", "String"));
				if (terminal.IsInput)
				{
					xElement5.Add(new XAttribute("DefaultValue", terminal.DefaultValueText));
				}
				break;
			case X3Type.X3NumericArray:
				xElement5.Add(new XAttribute("DataType", "Single[]"));
				if (terminal.IsInput)
				{
					string userValueString2 = FixArrayString(terminal.DefaultValueNumericArray);
					string serializedValueStringFromUserValueString2 = ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(userValueString2, X3DataTypeHelper.GetDataTypeFromX3Type(X3Type.X3NumericArray));
					xElement5.Add(new XAttribute("DefaultValue", (serializedValueStringFromUserValueString2 == null) ? string.Empty : serializedValueStringFromUserValueString2));
				}
				break;
			case X3Type.X3BooleanArray:
				xElement5.Add(new XAttribute("DataType", "Boolean[]"));
				if (terminal.IsInput)
				{
					string userValueString = FixArrayString(terminal.DefaultValueBooleanArray);
					string serializedValueStringFromUserValueString = ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(userValueString, X3DataTypeHelper.GetDataTypeFromX3Type(X3Type.X3BooleanArray));
					xElement5.Add(new XAttribute("DefaultValue", (serializedValueStringFromUserValueString == null) ? string.Empty : serializedValueStringFromUserValueString));
				}
				break;
			}
		}
		_canceled = false;
		_xml = xDocument;
		_parentChildWindow.Close();
	}

	public static string FixArrayString(string s)
	{
		if (s.Length > 0 && s[s.Length - 1] == ';')
		{
			s = s.Substring(0, s.Length - 1);
		}
		if (s.Length > 0 && s[0] != '[')
		{
			s = '[' + s;
		}
		if (s.Length > 0 && s[s.Length - 1] != ']')
		{
			s += ']';
		}
		return s;
	}

	public static string UnFixArrayString(string s)
	{
		return s.Replace("[", string.Empty).Replace("]", string.Empty);
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void _parentChildWindow_Closed(object sender, EventArgs e)
	{
		_parentChildWindow.Closed -= _parentChildWindow_Closed;
		_wizardData.UserResponse = (ViewModel.IsNewMyBlock ? _wizardData.UserResponse : CreateSubVIFromSelectionValidationIssueResponse.ContinueUpdatingSubVI);
		if (_canceled)
		{
			_wizardData.UserResponse = ((!ViewModel.IsNewMyBlock) ? CreateSubVIFromSelectionValidationIssueResponse.CancelButKeepSubVI : CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI);
			_selectionTool.DeselectAll();
		}
		else
		{
			string newName = GetNewName();
			TransformIntoX3Diagram();
			UpdateXML(newName);
			UpdateBlockCollection(newName);
			RenameSubVi(newName);
		}
		bool done = false;
		Document document = null;
		_postWizardExecute((CreateSubVIFromSelectionResult result, Document newDocument, MethodCall newMethodCall) =>
		{
			document = newDocument;
			done = true;
		}, _wizardData);
		while (!done)
		{
			Thread.Sleep(1);
		}
		if (!_canceled && document != null && !ViewModel.IsNewMyBlock)
		{
			DocumentManager.SaveDocument(document, null, null);
		}
		if (!_canceled && document != null && ViewModel.Terminals.Where((MyBlockBuilderTerminalViewModel a) => a.CanDelete).Any())
		{
			DocumentManager.EditDocument(document, activateExisting: true);
		}
	}

	private static Point GetHorizontalExtremePoint(BlockDiagram blockDiagram, bool onlyDisconnected, bool sequenceInTerminals, bool negative)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Point> enumerable = ((!sequenceInTerminals) ? GetSequenceOutTerminals(blockDiagram, onlyDisconnected).Select((NodeTerminal t) =>
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			return t.HotspotDiagramPoint.Point;
		}) : GetSequenceInTerminals(blockDiagram, onlyDisconnected).Select((NodeTerminal t) =>
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			return t.HotspotDiagramPoint.Point;
		}));
		if (enumerable.Any())
		{
			Point result = (negative ? new Point(double.PositiveInfinity, 0.0) : new Point(double.NegativeInfinity, 0.0));
			{
				foreach (Point item in enumerable)
				{
					Point current = item;
					int num = result.X.CompareTo(current.X);
					if ((num > 0 && negative) || (num < 0 && !negative))
					{
						result = current;
					}
				}
				return result;
			}
		}
		double num2 = (negative ? double.PositiveInfinity : double.NegativeInfinity);
		foreach (Element child in blockDiagram.Children)
		{
			if (child is Node node)
			{
				Rect bounds = node.Bounds;
				int num3 = num2.CompareTo(bounds.Left);
				if ((num3 > 0 && negative) || (num3 < 0 && !negative))
				{
					Rect bounds2 = node.Bounds;
					num2 = bounds2.Left;
				}
			}
		}
		if (!num2.IsNanOrInf())
		{
			return new Point(num2, 0.0);
		}
		return new Point(0.0, 0.0);
	}

	private static List<NodeTerminal> GetSequenceInTerminals(BlockDiagram blockDiagram, bool onlyDisconnected)
	{
		return (from a in blockDiagram.Children.Select((Element a) =>
			{
				if (a is ConfigurableMethodCall { SequenceInTerminal: not null } configurableMethodCall && (!configurableMethodCall.SequenceInTerminal.Connected || !onlyDisconnected))
				{
					return configurableMethodCall.SequenceInTerminal;
				}
				return (a is ConfigurableWhileLoop { SequenceInTerminal: not null } configurableWhileLoop && (!configurableWhileLoop.SequenceInTerminal.Connected || !onlyDisconnected)) ? configurableWhileLoop.SequenceInTerminal : null;
			})
			where a != null
			select a).ToList();
	}

	private static List<NodeTerminal> GetSequenceOutTerminals(BlockDiagram blockDiagram, bool onlyDisconnected)
	{
		return (from a in blockDiagram.Children.Select((Element a) =>
			{
				if (a is ConfigurableMethodCall { SequenceOutTerminal: not null } configurableMethodCall && (!configurableMethodCall.SequenceOutTerminal.Connected || !onlyDisconnected))
				{
					return configurableMethodCall.SequenceOutTerminal;
				}
				if (a is ConfigurableWhileLoop { SequenceOutTerminal: not null } configurableWhileLoop && (!configurableWhileLoop.SequenceOutTerminal.Connected || !onlyDisconnected))
				{
					return configurableWhileLoop.SequenceOutTerminal;
				}
				if (a is ConfigurableCaseStructure { SequenceOutTerminal: not null } configurableCaseStructure && (!configurableCaseStructure.SequenceOutTerminal.Connected || !onlyDisconnected))
				{
					return configurableCaseStructure.SequenceOutTerminal;
				}
				return (a is ConfigurableFlatCaseStructure { SequenceOutTerminal: not null } configurableFlatCaseStructure && (!configurableFlatCaseStructure.SequenceOutTerminal.Connected || !onlyDisconnected)) ? configurableFlatCaseStructure.SequenceOutTerminal : null;
			})
			where a != null
			select a).ToList();
	}

	private void _myBlockIconListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			Uri iconUri = (Uri)e.AddedItems[0];
			ViewModel.IconUri = iconUri;
		}
	}

	private void _myTerminalIconListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1 && ViewModel.CurrentTerminal != null)
		{
			Uri iconUri = (Uri)e.AddedItems[0];
			ViewModel.CurrentTerminal.IconUri = iconUri;
		}
	}

	private void UpdateBlockCollection(string name)
	{
		if (!ViewModel.IsNewMyBlock)
		{
			string nameOriginalValue = ViewModel.NameOriginalValue;
			if (!string.IsNullOrEmpty(nameOriginalValue))
			{
				string text = AddProgramExtension(nameOriginalValue);
				name = text;
				string blockDefinitionNameFromProgramName = BlockCollectionModel.GetBlockDefinitionNameFromProgramName(text);
				BlockDefinition myBlock = BlockCollectionModel.GetMyBlock(nameOriginalValue);
				BlockCollectionModel.RemoveMyBlock(myBlock);
				if (ArbitraryFileHelper.DoesFileExistInProject(blockDefinitionNameFromProgramName))
				{
					ArbitraryFileHelper.DeleteFileFromProject(blockDefinitionNameFromProgramName);
				}
			}
		}
		string blockDefinitionNameFromProgramName2 = BlockCollectionModel.GetBlockDefinitionNameFromProgramName(name);
		MemoryStream memoryStream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		XmlWriterSettings settings = xmlWriterSettings;
		using (XmlWriter writer = XmlWriter.Create(memoryStream, settings))
		{
			_xml.WriteTo(writer);
		}
		ArbitraryFileHelper.AddFileToProject(blockDefinitionNameFromProgramName2, memoryStream);
		BlockCollectionModel.MyBlockReadAndParseEditorDefinitions(blockDefinitionNameFromProgramName2);
	}

	private void UpdateXML(string name)
	{
		IEnumerable<XAttribute> first = (from t in _xml.Descendants()
			where t.Name.ToString() == "ParamInfo"
			select t).Attributes("Name");
		IEnumerable<KeyValuePair<XAttribute, MyBlockBuilderTerminalViewModel>> items = first.Zip(ViewModel.Terminals);
		items.ForEach((KeyValuePair<XAttribute, MyBlockBuilderTerminalViewModel> pair) =>
		{
			pair.Key.SetValue(pair.Value.Name);
		});
	}

	private string GetNewName()
	{
		string filename = "MyBlock";
		if (!string.IsNullOrEmpty(ViewModel.Name))
		{
			filename = ViewModel.Name;
		}
		if (ViewModel.IsNewMyBlock || (!ViewModel.IsNewMyBlock && ViewModel.NameOriginalValue != ViewModel.Name))
		{
			return _wizardData.NewDocument.Envoy.Project.GetUniqueStorageName(AddProgramExtension(filename));
		}
		return AddProgramExtension(filename);
	}

	private string RenameSubVi(string name)
	{
		using IActiveTransaction activeTransaction = _wizardData.DiagramToOwnNewSubVICall.TransactionManager.BeginTransaction("Deal with any resolve", TransactionPurpose.NonUser);
		using (IActiveTransaction activeTransaction2 = _wizardData.NewDocument.Envoy.TransactionManager.BeginTransaction("Update MyBlock Name", TransactionPurpose.NonUser))
		{
			((SourceFileReference)_wizardData.NewDocument.Envoy).FullStoragePath = name;
			activeTransaction2.Commit();
		}
		activeTransaction.Commit();
		return name;
	}

	private string AddProgramExtension(string filename)
	{
		string text = ".ev3p";
		if (filename.EndsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			return filename;
		}
		return filename + text;
	}

	private void TransformIntoX3Diagram()
	{
		VirtualInstrument virtualInstrument = ((VIDocument)_wizardData.NewDocument).VirtualInstrument;
		using IActiveTransaction activeTransaction = virtualInstrument.TransactionManager.BeginTransaction("Transform into X3 diagram", TransactionPurpose.NonUser);
		if (!ViewModel.IsNewMyBlock)
		{
			RemoveAllOldTerminals(virtualInstrument);
		}
		RenameTerminals();
		AddNewTerminals(virtualInstrument);
		RenameDataTerminalNames(virtualInstrument);
		if (ViewModel.IsNewMyBlock)
		{
			CleanupSequenceTerminals(virtualInstrument);
		}
		CreateStartAccessorsInterrupt(virtualInstrument);
		activeTransaction.Commit();
	}

	private void RenameTerminals()
	{
		foreach (MyBlockBuilderTerminalViewModel terminal in ViewModel.Terminals)
		{
			string text = terminal.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = ((!terminal.IsInput) ? NationalInstruments.X3.Localization.MyBlockBuilder.OutputRadioButtonLabel : NationalInstruments.X3.Localization.MyBlockBuilder.InputRadioButtonLabel);
				switch (terminal.TerminalDataType)
				{
				case X3Type.X3Numeric:
					text = text + " " + NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeNumber;
					break;
				case X3Type.X3String:
					text = text + " " + NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeText;
					break;
				case X3Type.X3Boolean:
					text = text + " " + NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeBoolean;
					break;
				case X3Type.X3NumericArray:
					text = text + " " + NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeNumericArray;
					break;
				case X3Type.X3BooleanArray:
					text = text + " " + NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeBooleanArray;
					break;
				}
			}
			terminal.Name = GetUniqueName(text, from a in ViewModel.Terminals.TakeWhile((MyBlockBuilderTerminalViewModel a) => a != terminal)
				select a.Name);
		}
	}

	private void AddNewTerminals(VirtualInstrument vi)
	{
		foreach (MyBlockBuilderTerminalViewModel terminal in ViewModel.Terminals)
		{
			if (!terminal.CanDelete)
			{
				continue;
			}
			X3Type terminalDataType = terminal.TerminalDataType;
			IDataType dataTypeFromX3Type = X3DataTypeHelper.GetDataTypeFromX3Type(terminalDataType);
			DataAccessor dataAccessor = DataAccessor.Create(vi, vi.BlockDiagram, terminal.Name, dataTypeFromX3Type, terminal.IsInput, null, null);
			terminal.Name = dataAccessor.DataItemName;
			dataAccessor.DataItem.CallDirection = (terminal.IsInput ? ParameterCallDirection.Input : ParameterCallDirection.Output);
			if (terminal.IsInput)
			{
				switch (terminalDataType)
				{
				case X3Type.X3Numeric:
				{
					object value3 = null;
					ConfiguredValueUtilities.TryParseUserValueString(terminal.DefaultValueNumber, BuiltinDataType.Single, out value3);
					dataAccessor.DataItem.DefaultValue = value3;
					break;
				}
				case X3Type.X3String:
					dataAccessor.DataItem.DefaultValue = terminal.DefaultValueText;
					break;
				case X3Type.X3Boolean:
					dataAccessor.DataItem.DefaultValue = terminal.DefaultValueBoolean;
					break;
				case X3Type.X3NumericArray:
				{
					string userValueString2 = FixArrayString(terminal.DefaultValueNumericArray);
					object value2 = null;
					ConfiguredValueUtilities.TryParseUserValueString(userValueString2, BuiltinDataType.SingleArray1D, out value2);
					dataAccessor.DataItem.DefaultValue = value2;
					break;
				}
				case X3Type.X3BooleanArray:
				{
					string userValueString = FixArrayString(terminal.DefaultValueBooleanArray);
					object value = null;
					ConfiguredValueUtilities.TryParseUserValueString(userValueString, BuiltinDataType.BooleanArray1D, out value);
					dataAccessor.DataItem.DefaultValue = value;
					break;
				}
				}
			}
		}
	}

	private void RemoveAllOldTerminals(VirtualInstrument vi)
	{
		foreach (MyBlockBuilderTerminalViewModel cachedTerminalViewModel in _cachedTerminalViewModels)
		{
			string nameOriginalValue = cachedTerminalViewModel.NameOriginalValue;
			nameOriginalValue = (string.IsNullOrEmpty(nameOriginalValue) ? cachedTerminalViewModel.Name : cachedTerminalViewModel.NameOriginalValue);
			DeleteNamedDataItem(vi, cachedTerminalViewModel.NameOriginalValue);
			DeleteWires(vi, nameOriginalValue);
		}
		GetMegaAccessor(vi, ConfigurableMegaAccessorType.Input)?.ForceDelete();
		GetMegaAccessor(vi, ConfigurableMegaAccessorType.Output)?.ForceDelete();
	}

	private void DeleteTerminalsFromMegaAccessor(ConfigurableMegaAccessor megaAccessor, string name)
	{
		if (megaAccessor != null)
		{
			Terminal terminal = megaAccessor.Terminals.FirstOrDefault((Terminal di) => di.Name.ToString() == name);
			if (terminal != null && terminal.CanDelete)
			{
				terminal.Delete();
			}
		}
	}

	private void DeleteWires(VirtualInstrument vi, string name)
	{
		for (int i = 0; i < vi.BlockDiagram.Wires.Count; i++)
		{
			Wire wire = vi.BlockDiagram.Wires[i];
			IEnumerable<Terminal> source = wire.Terminals.Where((Terminal terminal) => terminal.Name.ToString() == name);
			if (source.Any() && wire.CanDelete)
			{
				wire.Delete();
			}
		}
	}

	private void DeleteNamedDataItem(VirtualInstrument vi, string name)
	{
		vi.DataItems.FirstOrDefault((DataItem di) => di.Name.ToString() == name)?.Delete();
		DeleteTerminalsFromMegaAccessor(GetMegaAccessor(vi, ConfigurableMegaAccessorType.Input), name);
		DeleteTerminalsFromMegaAccessor(GetMegaAccessor(vi, ConfigurableMegaAccessorType.Output), name);
	}

	private void RenameDataTerminalNames(VirtualInstrument vi)
	{
		IEnumerable<DataAccessor> source = vi.BlockDiagram.Children.Where((Element a) => a is DataAccessor).Cast<DataAccessor>();
		foreach (MyBlockBuilderTerminalViewModel child in ViewModel.Terminals)
		{
			if (child.DataItem != null)
			{
				DataAccessor dataAccessor = source.Where((DataAccessor a) => a.DataItem == child.DataItem).FirstOrDefault();
				if (dataAccessor != null)
				{
					dataAccessor.DataItemName = child.Name;
				}
			}
		}
	}

	private static void CleanupSequenceTerminals(VirtualInstrument vi)
	{
		List<DataAccessor> list = new List<DataAccessor>();
		foreach (Element child in vi.BlockDiagram.Children)
		{
			if (child is DataAccessor)
			{
				DataAccessor dataAccessor = (DataAccessor)child;
				if (X3DataTypeHelper.GetX3TypeFromDataType(dataAccessor.DataItem.DataType) == X3Type.X3Sequence)
				{
					list.Add(dataAccessor);
				}
			}
		}
		DataItem dataItem = (from t in list
			where t.DataItem.CallDirection == ParameterCallDirection.Input
			select t.DataItem).FirstOrDefault();
		int num = dataItem?.CallIndex ?? (-1);
		(from t in list
			where t.DataItem.CallDirection == ParameterCallDirection.Output
			select t.DataItem).FirstOrDefault();
		int num2 = dataItem?.CallIndex ?? (-1);
		foreach (DataAccessor item in list)
		{
			if (item.Terminal.ConnectedWireTerminal != null)
			{
				item.Terminal.ConnectedWireTerminal.Wire.Delete();
			}
			item.Delete();
		}
		DataItem dataItem2 = DataItem.Create(vi, "SequenceIn", X3SequenceWireDataType.DataType, isInput: true, null, null);
		dataItem2.IsSelfSustaining = true;
		dataItem2.CallDirection = ParameterCallDirection.Input;
		if (num != -1)
		{
			dataItem2.CallIndex = num;
		}
		DataItem dataItem3 = DataItem.Create(vi, "SequenceOut", X3SequenceWireDataType.DataType, isInput: false, null, null);
		dataItem3.IsSelfSustaining = true;
		dataItem3.CallDirection = ParameterCallDirection.Output;
		if (num2 != -1)
		{
			dataItem2.CallIndex = num2;
		}
	}

	private ConfigurableMegaAccessor GetMegaAccessor(VirtualInstrument vi, ConfigurableMegaAccessorType direction)
	{
		return (ConfigurableMegaAccessor)vi.BlockDiagram.Children.FirstOrDefault((Element c) => c is ConfigurableMegaAccessor && ((ConfigurableMegaAccessor)c).ConfigurableMegaAccessorType == direction);
	}

	private void CreateStartAccessorsInterrupt(VirtualInstrument vi)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		StartBlock startBlock = (StartBlock)vi.BlockDiagram.Children.FirstOrDefault((Element a) => a is StartBlock);
		List<NodeTerminal> sequenceInTerminals = GetSequenceInTerminals(vi.BlockDiagram, onlyDisconnected: true);
		Point horizontalExtremePoint = GetHorizontalExtremePoint(vi.BlockDiagram, onlyDisconnected: false, sequenceInTerminals: true, negative: true);
		double top = horizontalExtremePoint.Y - 42.0;
		if (startBlock != null)
		{
			if (ViewModel.IsNewMyBlock)
			{
				_ = vi.BlockDiagram.Children;
				startBlock.Left = horizontalExtremePoint.X - 60.0;
				startBlock.Top = top;
				foreach (NodeTerminal item in sequenceInTerminals)
				{
					vi.BlockDiagram.WireWithin(startBlock.SequenceOutTerminal, item);
				}
			}
			else
			{
				top = startBlock.Top;
			}
		}
		ConfigurableMegaAccessor configurableMegaAccessor = ConfigurableMethodCall.Create<ConfigurableMegaAccessor>(Host);
		configurableMegaAccessor.ConfigurableMegaAccessorType = ConfigurableMegaAccessorType.Input;
		configurableMegaAccessor.FreshlyCreatedMyBlock = true;
		vi.BlockDiagram.Children.Add(configurableMegaAccessor);
		Point horizontalExtremePoint2 = GetHorizontalExtremePoint(vi.BlockDiagram, onlyDisconnected: false, sequenceInTerminals: true, negative: true);
		configurableMegaAccessor.Top = top;
		configurableMegaAccessor.Left = horizontalExtremePoint2.X - 120.0 - (double)(31 * Enumerable.Count(configurableMegaAccessor.OutputTerminals));
		ConfigurableMegaAccessor configurableMegaAccessor2 = ConfigurableMethodCall.Create<ConfigurableMegaAccessor>(Host);
		configurableMegaAccessor2.ConfigurableMegaAccessorType = ConfigurableMegaAccessorType.Output;
		vi.BlockDiagram.Children.Add(configurableMegaAccessor2);
		configurableMegaAccessor2.FreshlyCreatedMyBlock = true;
		Point horizontalExtremePoint3 = GetHorizontalExtremePoint(vi.BlockDiagram, onlyDisconnected: false, sequenceInTerminals: false, negative: false);
		configurableMegaAccessor2.Top = top;
		configurableMegaAccessor2.Left = horizontalExtremePoint3.X + 80.0;
		if (!ViewModel.IsNewMyBlock)
		{
			configurableMegaAccessor.Left -= 56.0;
			configurableMegaAccessor2.Left -= 56.0;
		}
		IEnumerable<Terminal> enumerable = configurableMegaAccessor.OutputTerminals.Concat(configurableMegaAccessor2.InputTerminals);
		_ = vi.DefaultWiringBehavior;
		Dictionary<WireableTerminal, List<WireableTerminal>> dictionary = new Dictionary<WireableTerminal, List<WireableTerminal>>();
		foreach (WireableTerminal terminal in enumerable)
		{
			IEnumerable<DataAccessor> dataAccessors = vi.GetDataItem(terminal.Identifier).DataAccessors;
			Func<DataAccessor, bool> predicate = (DataAccessor t) => t.Parent != terminal;
			DataAccessor dataAccessor = dataAccessors.Where(predicate).Single();
			Wire wire = ((dataAccessor.Terminal.ConnectedWireTerminal != null) ? dataAccessor.Terminal.ConnectedWireTerminal.Wire : null);
			dataAccessor.DataItem.IsSelfSustaining = true;
			dataAccessor.Delete();
			if (wire != null)
			{
				dictionary[terminal] = wire.Terminals.Select((Terminal t) => t.ConnectedTerminal).Cast<WireableTerminal>().ToList();
				wire.Delete();
			}
		}
		foreach (KeyValuePair<WireableTerminal, List<WireableTerminal>> item2 in dictionary)
		{
			foreach (WireableTerminal item3 in item2.Value)
			{
				item2.Key.Diagram.WireWithin(item2.Key, item3);
			}
		}
		if (!configurableMegaAccessor.Terminals.Any())
		{
			configurableMegaAccessor.ForceDelete();
		}
		if (!configurableMegaAccessor2.Terminals.Any())
		{
			configurableMegaAccessor2.ForceDelete();
		}
		if (ViewModel.IsNewMyBlock)
		{
			InterruptsToListenForDataItem.Create(vi);
			return;
		}
		RewireMegaAccessor(configurableMegaAccessor, Direction.Input);
		RewireMegaAccessor(configurableMegaAccessor2, Direction.Output);
	}

	private void RewireMegaAccessor(ConfigurableMegaAccessor accessor, Direction direction)
	{
		if (accessor.Diagram == null)
		{
			return;
		}
		IEnumerable<WireableTerminal> enumerable;
		IEnumerable<WireableTerminal> enumerable2;
		if (direction == Direction.Input)
		{
			enumerable = accessor.OutputTerminals.Cast<WireableTerminal>();
			enumerable2 = _cachedTerminalWiringDictionary.Keys.Where((WireableTerminal t) => t.Direction == Direction.Output).ToList();
		}
		else
		{
			enumerable = accessor.InputTerminals.Cast<WireableTerminal>();
			enumerable2 = _cachedTerminalWiringDictionary.Keys.Where((WireableTerminal t) => t.Direction == Direction.Input).ToList();
		}
		foreach (WireableTerminal accessorTerminal in enumerable)
		{
			IEnumerable<WireableTerminal> source = enumerable2;
			Func<WireableTerminal, bool> predicate = (WireableTerminal t) => t.Name == accessorTerminal.Name && t.DataType == accessorTerminal.DataType;
			WireableTerminal wireableTerminal = source.FirstOrDefault(predicate);
			if (wireableTerminal == null)
			{
				MyBlockBuilderTerminalViewModel matchingRenamedTerminalViewModel = _cachedTerminalViewModels.FirstOrDefault((MyBlockBuilderTerminalViewModel t) => t.Name == accessorTerminal.Name);
				if (matchingRenamedTerminalViewModel != null)
				{
					wireableTerminal = enumerable2.FirstOrDefault((WireableTerminal t) => t.Name == matchingRenamedTerminalViewModel.NameOriginalValue && t.DataType == accessorTerminal.DataType);
				}
			}
			if (wireableTerminal == null)
			{
				continue;
			}
			foreach (WireableTerminal item in _cachedTerminalWiringDictionary[wireableTerminal])
			{
				if (item.Diagram != null)
				{
					if (item.ConnectedWireTerminal != null && item.ConnectedWireTerminal.Wire != null)
					{
						item.ConnectedWireTerminal.Wire.Delete();
					}
					accessorTerminal.Diagram.WireWithin(accessorTerminal, item);
				}
			}
		}
	}

	private void _myBlockNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (((TextBox)_myBlockNameTextBox).Text.Length > 26)
		{
			int selectionStart = ((TextBox)_myBlockNameTextBox).SelectionStart;
			((TextBox)_myBlockNameTextBox).Text = ((TextBox)_myBlockNameTextBox).Text.Substring(0, 26);
			((TextBox)_myBlockNameTextBox).SelectionStart = selectionStart;
		}
		ViewModel.Name = ((TextBox)_myBlockNameTextBox).Text;
		ValidateInput();
	}

	private void _numberDefaultValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		ViewModel.CurrentTerminal.DefaultValueNumber = ((TextBox)_numberDefaultValueTextBox).Text;
		ValidateInput();
	}

	private void _maxTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		ViewModel.CurrentTerminal.Max = ((TextBox)_maxTextBox).Text;
		ValidateInput();
	}

	private void _minTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		ViewModel.CurrentTerminal.Min = ((TextBox)_minTextBox).Text;
		ValidateInput();
	}

	private void _numericArrayDefaultValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		ViewModel.CurrentTerminal.DefaultValueNumericArray = ((TextBox)_numericArrayDefaultValueTextBox).Text;
		ValidateInput();
	}

	private void _booleanArrayDefaultValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		ViewModel.CurrentTerminal.DefaultValueBooleanArray = ((TextBox)_booleanArrayDefaultValueTextBox).Text;
		ValidateInput();
	}

	private void ValidateInput()
	{
		bool isEnabled = true;
		if (!ValidateMyBlockName())
		{
			isEnabled = false;
		}
		if (!ValidateTerminals())
		{
			isEnabled = false;
		}
		ShowCurrentTerminalValidationErrors();
		((Control)_finishButton).IsEnabled = isEnabled;
	}

	private bool ValidateMyBlockName()
	{
		if (string.IsNullOrWhiteSpace(ViewModel.Name))
		{
			if (!_firstLoad)
			{
				_myBlockNameTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockNameEmptyWarning;
				_myBlockNameTextBox.ShowValidationMessage();
			}
			_firstLoad = false;
			return false;
		}
		if (Regex.IsMatch(ViewModel.Name, "[^a-zA-Z0-9_]"))
		{
			_myBlockNameTextBox.ValidationMessage = string.Format(MessagesWarningsErrors.StringValidationMyBlockName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789_");
			_myBlockNameTextBox.ShowValidationMessage();
			return false;
		}
		if (ViewModel.IsNewMyBlock || (!ViewModel.IsNewMyBlock && ViewModel.NameOriginalValue != ViewModel.Name))
		{
			string text = AddProgramExtension(ViewModel.Name);
			string uniqueStorageName = _wizardData.NewDocument.Envoy.Project.GetUniqueStorageName(text);
			if (text != uniqueStorageName)
			{
				_myBlockNameTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockNameConflictWarning;
				_myBlockNameTextBox.ShowValidationMessage();
				return false;
			}
		}
		_myBlockNameTextBox.HideValidationMessage();
		return true;
	}

	private bool ValidateTerminals()
	{
		bool result = true;
		foreach (MyBlockBuilderTerminalViewModel terminal in ViewModel.Terminals)
		{
			terminal.HasValidationError = false;
			if (terminal.IsInput)
			{
				switch (terminal.TerminalDataType)
				{
				case X3Type.X3Numeric:
					terminal.HasValidationError = !ValidateNumericInputTerminal(terminal);
					break;
				case X3Type.X3NumericArray:
					terminal.HasValidationError = !ValidateNumericArrayInputTerminal(terminal);
					break;
				case X3Type.X3BooleanArray:
					terminal.HasValidationError = !ValidateBooleanArrayInputTerminal(terminal);
					break;
				}
			}
			if (terminal.HasValidationError)
			{
				result = false;
			}
		}
		return result;
	}

	private void ShowCurrentTerminalValidationErrors()
	{
		if (ViewModel.CurrentTerminal != null && ViewModel.CurrentTerminal.IsInput)
		{
			switch (ViewModel.CurrentTerminal.TerminalDataType)
			{
			case X3Type.X3Numeric:
				ShowCurrentNumericInputTerminalValidationErrors();
				break;
			case X3Type.X3NumericArray:
				ShowCurrentNumericArrayInputTerminal();
				break;
			case X3Type.X3BooleanArray:
				ShowCurrentBooleanArrayInputTerminal();
				break;
			case X3Type.X3Unknown:
			case X3Type.X3String:
			case X3Type.X3Boolean:
			case X3Type.X3Sequence:
				break;
			}
		}
	}

	private bool ValidateNumericInputTerminal(MyBlockBuilderTerminalViewModel terminal)
	{
		if (!ConfiguredValueUtilities.TryParseUserValueString(terminal.DefaultValueNumber, BuiltinDataType.Single, out var value))
		{
			return false;
		}
		if (terminal.HasMaxAndMin)
		{
			if (!ConfiguredValueUtilities.TryParseUserValueString(terminal.Min, BuiltinDataType.Single, out var value2))
			{
				return false;
			}
			if (!ConfiguredValueUtilities.TryParseUserValueString(terminal.Max, BuiltinDataType.Single, out var value3))
			{
				return false;
			}
			if ((float)value > (float)value3)
			{
				return false;
			}
			if ((float)value < (float)value2)
			{
				return false;
			}
			if ((float)value2 > (float)value3)
			{
				return false;
			}
		}
		return true;
	}

	private bool ValidateNumericArrayInputTerminal(MyBlockBuilderTerminalViewModel terminal)
	{
		if (!ConfiguredValueUtilities.TryParseUserValueString(FixArrayString(terminal.DefaultValueNumericArray), BuiltinDataType.SingleArray1D, out var _))
		{
			return false;
		}
		return true;
	}

	private bool ValidateBooleanArrayInputTerminal(MyBlockBuilderTerminalViewModel terminal)
	{
		if (!ConfiguredValueUtilities.TryParseUserValueString(FixArrayString(terminal.DefaultValueBooleanArray), BuiltinDataType.BooleanArray1D, out var _))
		{
			return false;
		}
		return true;
	}

	private void ShowCurrentNumericInputTerminalValidationErrors()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = !ConfiguredValueUtilities.TryParseUserValueString(ViewModel.CurrentTerminal.DefaultValueNumber, BuiltinDataType.Single, out var value);
		if (flag4)
		{
			_numberDefaultValueTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidNumericValidationWarning;
			_numberDefaultValueTextBox.ShowValidationMessage();
			flag = true;
		}
		if (ViewModel.CurrentTerminal.HasMaxAndMin)
		{
			bool flag5 = false;
			bool flag6 = false;
			if (!ConfiguredValueUtilities.TryParseUserValueString(ViewModel.CurrentTerminal.Min, BuiltinDataType.Single, out var value2))
			{
				_minTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidNumericValidationWarning;
				_minTextBox.ShowValidationMessage();
				flag5 = true;
				flag2 = true;
			}
			if (!ConfiguredValueUtilities.TryParseUserValueString(ViewModel.CurrentTerminal.Max, BuiltinDataType.Single, out var value3))
			{
				_maxTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidNumericValidationWarning;
				_maxTextBox.ShowValidationMessage();
				flag6 = true;
				flag3 = true;
			}
			if (!flag5 && !flag6 && (float)value2 > (float)value3)
			{
				_maxTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidMaxValidationWarning;
				_maxTextBox.ShowValidationMessage();
				_minTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidMinValidationWarning;
				_minTextBox.ShowValidationMessage();
				flag2 = true;
				flag3 = true;
			}
			if (!flag5 && !flag6 && !flag4 && ((float)value < (float)value2 || (float)value > (float)value3))
			{
				_numberDefaultValueTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidNumericRangeValidationWarning;
				_numberDefaultValueTextBox.ShowValidationMessage();
				flag = true;
			}
		}
		if (!flag2)
		{
			_minTextBox.HideValidationMessage();
		}
		if (!flag3)
		{
			_maxTextBox.HideValidationMessage();
		}
		if (!flag)
		{
			_numberDefaultValueTextBox.HideValidationMessage();
		}
	}

	private void ShowCurrentNumericArrayInputTerminal()
	{
		if (!ConfiguredValueUtilities.TryParseUserValueString(FixArrayString(ViewModel.CurrentTerminal.DefaultValueNumericArray), BuiltinDataType.SingleArray1D, out var _))
		{
			_numericArrayDefaultValueTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidNumericArrayValidationWarning;
			_numericArrayDefaultValueTextBox.ShowValidationMessage();
		}
		else
		{
			_numericArrayDefaultValueTextBox.HideValidationMessage();
		}
	}

	private void ShowCurrentBooleanArrayInputTerminal()
	{
		if (!ConfiguredValueUtilities.TryParseUserValueString(FixArrayString(ViewModel.CurrentTerminal.DefaultValueBooleanArray), BuiltinDataType.BooleanArray1D, out var _))
		{
			_booleanArrayDefaultValueTextBox.ValidationMessage = MessagesWarningsErrors.MyBlockInvalidBooleanArrayValidationWarning;
			_booleanArrayDefaultValueTextBox.ShowValidationMessage();
		}
		else
		{
			_booleanArrayDefaultValueTextBox.HideValidationMessage();
		}
	}

}
