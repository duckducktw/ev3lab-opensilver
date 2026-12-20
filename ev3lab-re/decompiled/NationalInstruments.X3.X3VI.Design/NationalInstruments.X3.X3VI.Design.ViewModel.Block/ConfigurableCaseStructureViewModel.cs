using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Model.Behavior;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class ConfigurableCaseStructureViewModel : ElementBoundsViewModel, IShiftableViewModel
{
	public class ImageUriCreatorHelper
	{
		private ConfigurableCaseStructureViewModel _viewModel;

		public Uri CaseTopLeftCorner => X3ViewHelper.NameToUri(TransformName("CaseTopLeftCorner"));

		public Uri CaseLeftBracket => X3ViewHelper.NameToUri(TransformName("CaseLeftBracket"));

		public Uri CaseBottomLeftCorner => X3ViewHelper.NameToUri(TransformName("CaseBottomLeftCorner"));

		public Uri CaseLeftStroke => X3ViewHelper.NameToUri(TransformName("CaseLeftStroke"));

		public Uri CaseTopRightCorner => X3ViewHelper.NameToUri(TransformName("CaseTopRightCorner"));

		public Uri CaseRightBracket => X3ViewHelper.NameToUri(TransformName("CaseRightBracket"));

		public Uri CaseBottomRightCorner => X3ViewHelper.NameToUri(TransformName("CaseBottomRightCorner"));

		public Uri CaseRightStroke => X3ViewHelper.NameToUri(TransformName("CaseRightStroke"));

		public Uri CaseTopStroke => X3ViewHelper.NameToUri(TransformName("CaseTopStroke"));

		public Uri CaseBottomStroke => X3ViewHelper.NameToUri(TransformName("CaseBottomStroke"));

		public Uri FlatCaseTopStroke => X3ViewHelper.NameToUri(TransformName("FlatCaseTopStroke"));

		public Uri FlatCaseBottomStroke => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomStroke"));

		public Uri FlatCaseTabLeft => X3ViewHelper.NameToUri(TransformName("FlatCaseTabLeft"));

		public Uri FlatCaseTabMiddle => X3ViewHelper.NameToUri(TransformName("FlatCaseTabMiddle"));

		public Uri FlatCaseTabRight => X3ViewHelper.NameToUri(TransformName("FlatCaseTabRight"));

		public Uri FlatCaseRightNub => X3ViewHelper.NameToUri(TransformName("FlatCaseRightNub"));

		public Uri FlatCaseLeftNub => X3ViewHelper.NameToUri(TransformName("FlatCaseLeftNub"));

		public Uri FlatCaseLeftBottomBracket => X3ViewHelper.NameToUri(TransformName("FlatCaseLeftBottomBracket"));

		public Uri FlatCaseBottomLeftCornerThin => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomLeftCornerThin"));

		public Uri FlatCaseTopLeftCornerThick => X3ViewHelper.NameToUri(TransformName("FlatCaseTopLeftCornerThick"));

		public Uri FlatCaseBottomLeftCornerThick => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomLeftCornerThick"));

		public Uri FlatCaseTopRightCornerThin => X3ViewHelper.NameToUri(TransformName("FlatCaseTopRightCornerThin"));

		public Uri FlatCaseTopLeftCornerThin => X3ViewHelper.NameToUri(TransformName("FlatCaseTopLeftCornerThin"));

		public Uri FlatCaseTopLeftCornerThickFirst => X3ViewHelper.NameToUri(TransformName("FlatCaseTopLeftCornerThickFirst"));

		public Uri FlatCaseBottomLeftCornerThickFirst => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomLeftCornerThickFirst"));

		public Uri FlatCaseLeftStrokeThick => X3ViewHelper.NameToUri(TransformName("FlatCaseLeftStrokeThick"));

		public Uri FlatCaseLeftTopBracket => X3ViewHelper.NameToUri(TransformName("FlatCaseLeftTopBracket"));

		public Uri FlatCaseBottomRightCornerThin => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomRightCornerThin"));

		public Uri FlatCaseRightBottomBracket => X3ViewHelper.NameToUri(TransformName("FlatCaseRightBottomBracket"));

		public Uri FlatCaseTopRightCornerThick => X3ViewHelper.NameToUri(TransformName("FlatCaseTopRightCornerThick"));

		public Uri FlatCaseTopRightCornerThickFirst => X3ViewHelper.NameToUri(TransformName("FlatCaseTopRightCornerThickFirst"));

		public Uri FlatCaseBottomRightCornerThick => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomRightCornerThick"));

		public Uri FlatCaseBottomRightCornerThickFirst => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomRightCornerThickFirst"));

		public Uri FlatCaseRightStrokeThick => X3ViewHelper.NameToUri(TransformName("FlatCaseRightStrokeThick"));

		public Uri FlatCaseRightTopBracket => X3ViewHelper.NameToUri(TransformName("FlatCaseRightTopBracket"));

		public Uri FlatCaseBottomStrokeLast => X3ViewHelper.NameToUri(TransformName("FlatCaseBottomStrokeLast"));

		public Uri FlatCaseTopStrokeFirst => X3ViewHelper.NameToUri(TransformName("FlatCaseTopStrokeFirst"));

		public Uri FlatCaseRightStrokeThin => X3ViewHelper.NameToUri(TransformName("FlatCaseRightStrokeThin"));

		public Uri FlatCaseLeftStrokeThin => X3ViewHelper.NameToUri(TransformName("FlatCaseLeftStrokeThin"));

		public ImageUriCreatorHelper(ConfigurableCaseStructureViewModel viewModel)
		{
			_viewModel = viewModel;
		}

		private string TransformName(string name)
		{
			name = X3ViewHelper.AppendIfTrue(name, "_Disabled", _viewModel.IsDisabled);
			name = X3ViewHelper.AppendIfTrue(name, "_Highlighted", _viewModel.IsSelected);
			return name;
		}
	}

	public const string MaxCaseSelectorWidthPropertyName = "MaxCasePatternWidth";

	public const string SequenceTerminalOutMarginPropertyName = "SequenceTerminalOutMargin";

	public const string AddDiagramMarginPropertyName = "AddDiagramMargin";

	public const string AboveBracketHeightPropertyName = "AboveBracketHeight";

	public const string AboveBracketHitRectMarginPropertyName = "AboveBracketHitRectMargin";

	public const string CasePickerViewModelPropertyName = "CasePickerViewModel";

	public const string IsSelectedPropertyName = "IsSelected";

	public const string IsDisabledPropertyName = "IsDisabled";

	public const string ImageUriCreatorPropertyName = "ImageUriCreator";

	private ICompositionHost _host;

	private double _maxCasePatternWidth;

	private Thickness _sequenceTerminalOutMargin;

	private Thickness _addDiagramMargin;

	private GridLength _aboveBracketHeight;

	private Thickness _aboveBracketHitRectMargin;

	private CasePickerViewModel _casePickerViewModel;

	private double _canvasOffsetLeft;

	private double _canvasOffsetTop;

	private bool _isSelected;

	private bool _isDisabled;

	public double MaxCasePatternWidth
	{
		get
		{
			return _maxCasePatternWidth;
		}
		set
		{
			if (_maxCasePatternWidth != value)
			{
				_maxCasePatternWidth = value;
				NotifyPropertyChanged("MaxCasePatternWidth");
			}
		}
	}

	public Thickness CasePatternMargin
	{
		get
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			if (!(ConfigurableCaseStructure is ConfigurableFlatCaseStructure))
			{
				return new Thickness(4.0, 0.0, 10.0, 0.0);
			}
			return new Thickness(4.0, 0.0, 0.0, 0.0);
		}
	}

	public Thickness SequenceTerminalOutMargin
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _sequenceTerminalOutMargin;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_sequenceTerminalOutMargin == value))
			{
				_sequenceTerminalOutMargin = value;
				NotifyPropertyChanged("SequenceTerminalOutMargin");
			}
		}
	}

	public Thickness AddDiagramMargin
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _addDiagramMargin;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_addDiagramMargin == value))
			{
				_addDiagramMargin = value;
				NotifyPropertyChanged("AddDiagramMargin");
			}
		}
	}

	public GridLength AboveBracketHeight
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _aboveBracketHeight;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_aboveBracketHeight == value))
			{
				_aboveBracketHeight = value;
				NotifyPropertyChanged("AboveBracketHeight");
			}
		}
	}

	public Thickness AboveBracketHitRectMargin
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _aboveBracketHitRectMargin;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_aboveBracketHitRectMargin == value))
			{
				_aboveBracketHitRectMargin = value;
				NotifyPropertyChanged("AboveBracketHitRectMargin");
			}
		}
	}

	public CasePickerViewModel CasePickerViewModel
	{
		get
		{
			return _casePickerViewModel;
		}
		set
		{
			if (_casePickerViewModel != value)
			{
				_casePickerViewModel = value;
				NotifyPropertyChanged("CasePickerViewModel");
			}
		}
	}

	public ConfigurableCaseStructure ConfigurableCaseStructure => (ConfigurableCaseStructure)Element;

	public double CanvasOffsetLeft
	{
		get
		{
			return _canvasOffsetLeft;
		}
		set
		{
			if (value != _canvasOffsetLeft)
			{
				_canvasOffsetLeft = value;
				NotifyPropertyChanged("CanvasOffsetLeft");
			}
		}
	}

	public double CanvasOffsetTop
	{
		get
		{
			return _canvasOffsetTop;
		}
		set
		{
			if (value != _canvasOffsetTop)
			{
				_canvasOffsetTop = value;
				NotifyPropertyChanged("CanvasOffsetTop");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				NotifyPropertyChanged("IsSelected");
				NotifyPropertyChanged("ImageUriCreator");
			}
		}
	}

	public bool IsDisabled
	{
		get
		{
			return _isDisabled;
		}
		set
		{
			if (_isDisabled != value)
			{
				_isDisabled = value;
				NotifyPropertyChanged("IsDisabled");
				NotifyPropertyChanged("ImageUriCreator");
			}
		}
	}

	public ImageUriCreatorHelper ImageUriCreator { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public ConfigurableCaseStructureViewModel(ICompositionHost host, Element viewElement)
		: base(viewElement)
	{
		ImageUriCreator = new ImageUriCreatorHelper(this);
		_host = host;
		Initialize(null, viewElement);
	}

	private void Initialize(Element oldElement, Element newElement)
	{
		CasePickerViewModel = new CasePickerViewModel(_host, (ConfigurableCaseStructure)newElement, this);
		RefreshTerminalMargins();
		if (oldElement != null)
		{
			ConfigurableCaseStructure configurableCaseStructure = (ConfigurableCaseStructure)oldElement;
			PropertyChangedEventManager.RemoveListener(configurableCaseStructure.SequenceOutTerminal, this, "Bounds");
			PropertyChangedEventManager.RemoveListener(configurableCaseStructure, this, string.Empty);
			PropertyChangedEventManager.RemoveListener(configurableCaseStructure.PairedConfigurableMethodCall, this, "Bounds");
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(configurableCaseStructure.Messages, this);
		}
		if (newElement != null)
		{
			ConfigurableCaseStructure configurableCaseStructure2 = (ConfigurableCaseStructure)newElement;
			PropertyChangedEventManager.AddListener(configurableCaseStructure2.SequenceOutTerminal, this, "Bounds");
			PropertyChangedEventManager.AddListener(configurableCaseStructure2, this, string.Empty);
			PropertyChangedEventManager.AddListener(configurableCaseStructure2.PairedConfigurableMethodCall, this, "Bounds");
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(configurableCaseStructure2.Messages, this);
		}
		RefreshIsDisabled();
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		Initialize(oldElement, newElement);
	}

	public override bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if ((sender == ConfigurableCaseStructure.SequenceOutTerminal || sender == ConfigurableCaseStructure || sender == ConfigurableCaseStructure.PairedConfigurableMethodCall) && propertyName == "Bounds")
			{
				RefreshTerminalMargins();
			}
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager) && sender == ConfigurableCaseStructure.Messages)
		{
			RefreshIsDisabled();
		}
		return base.ReceiveWeakEvent(managerType, sender, e);
	}

	private void RefreshTerminalMargins()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		MaxCasePatternWidth = Math.Max(40.0, ConfigurableCaseStructure.Width - 56.0);
		SequenceTerminalOutMargin = new Thickness(0.0, ConfigurableCaseStructure.SequenceOutTerminal.Top, 0.0, 0.0);
		GridLength aboveNubResizableHeight = CasePickerViewModel.Items[0].AboveNubResizableHeight;
		AddDiagramMargin = new Thickness(0.0, aboveNubResizableHeight.Value + 53.0, 0.0, 0.0);
		double num = Math.Max(0.0, Math.Round(ConfigurableCaseStructure.SequenceOutTerminal.Top + ConfigurableCaseStructure.SequenceOutTerminal.Height / 2.0 - 55.0));
		double num2 = Math.Max(0.0, num - 23.0);
		AboveBracketHitRectMargin = new Thickness(0.0, num, 0.0, 0.0);
		AboveBracketHeight = new GridLength(num2);
	}

	private void RefreshIsDisabled()
	{
		IsDisabled = ConfigurableCaseStructure.Messages.Where((Message a) => a.FormattedText == "UnwiredSequence").Any();
	}
}
