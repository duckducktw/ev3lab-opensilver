using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Model.Behavior;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class ConfigurableWhileLoopViewModel : ElementBoundsViewModel, IShiftableViewModel
{
	public class ImageUriCreatorHelper
	{
		private ConfigurableWhileLoopViewModel _viewModel;

		public Uri LoopTopLeftCorner => X3ViewHelper.NameToUri(TransformName("LoopTopLeftCorner"));

		public Uri LoopLeftBracket => X3ViewHelper.NameToUri(TransformName("LoopLeftBracket"));

		public Uri LoopLeftTriangle => X3ViewHelper.NameToUri(TransformName("LoopLeftTriangle"));

		public Uri LoopBottomLeftCorner => X3ViewHelper.NameToUri(TransformName("LoopBottomLeftCorner"));

		public Uri LoopLeftUpperStroke => X3ViewHelper.NameToUri(TransformName("LoopLeftUpperStroke"));

		public Uri LoopLeftLowerStroke => X3ViewHelper.NameToUri(TransformName("LoopLeftLowerStroke"));

		public Uri LoopTopRightCorner => X3ViewHelper.NameToUri(TransformName("LoopTopRightCorner"));

		public Uri LoopRightTriangle => X3ViewHelper.NameToUri(TransformName("LoopRightTriangle"));

		public Uri LoopRightBracket => X3ViewHelper.NameToUri(TransformName("LoopRightBracket"));

		public Uri LoopBottomRightCorner => X3ViewHelper.NameToUri(TransformName("LoopBottomRightCorner"));

		public Uri LoopRightUpperStroke => X3ViewHelper.NameToUri(TransformName("LoopRightUpperStroke"));

		public Uri LoopRightLowerStroke => X3ViewHelper.NameToUri(TransformName("LoopRightLowerStroke"));

		public Uri LoopTopStroke => X3ViewHelper.NameToUri(TransformName("LoopTopStroke"));

		public Uri LoopBottomStroke => X3ViewHelper.NameToUri(TransformName("LoopBottomStroke"));

		public Uri LoopInterruptLeft => X3ViewHelper.NameToUri(TransformName("LoopInterruptLeft"));

		public Uri LoopInterruptMiddle => X3ViewHelper.NameToUri(TransformName("LoopInterruptMiddle"));

		public Uri LoopInterruptRight => X3ViewHelper.NameToUri(TransformName("LoopInterruptRight"));

		public ImageUriCreatorHelper(ConfigurableWhileLoopViewModel viewModel)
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

	public const string IsSelectedPropertyName = "IsSelected";

	public const string IsDisabledPropertyName = "IsDisabled";

	public const string SequenceTerminalOutMarginPropertyName = "SequenceTerminalOutMargin";

	public const string AboveBracketHeightPropertyName = "AboveBracketHeight";

	public const string InterruptNamePropertyName = "InterruptName";

	public const string ImageUriCreatorPropertyName = "ImageUriCreator";

	private bool _isSelected;

	private bool _isDisabled;

	private Thickness _sequenceTerminalOutMargin;

	private GridLength _aboveBracketHeight;

	private double _canvasOffsetLeft;

	private double _canvasOffsetTop;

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

	public ConfigurableWhileLoop ConfigurableWhileLoop => (ConfigurableWhileLoop)Element;

	public string InterruptName => ConfigurableWhileLoop.InterruptName;

	public ImageUriCreatorHelper ImageUriCreator { get; private set; }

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

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public ConfigurableWhileLoopViewModel(Element viewElement)
		: base(viewElement)
	{
		ImageUriCreator = new ImageUriCreatorHelper(this);
		Initialize(null, viewElement);
	}

	private void Initialize(Element oldElement, Element newElement)
	{
		AddRemoveListeners(oldElement, newElement);
		RefreshTerminalMargins();
		RefreshIsDisabled();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void AddRemoveListeners(Element oldElement, Element newElement)
	{
		if (oldElement != null)
		{
			ConfigurableWhileLoop configurableWhileLoop = (ConfigurableWhileLoop)oldElement;
			PropertyChangedEventManager.RemoveListener(configurableWhileLoop, this, string.Empty);
			PropertyChangedEventManager.RemoveListener(configurableWhileLoop.BuiltInMethodLoopIndex, this, "Bounds");
			PropertyChangedEventManager.RemoveListener(configurableWhileLoop.BuiltInMethodStopCondition, this, "Bounds");
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(configurableWhileLoop.Messages, this);
		}
		if (newElement != null)
		{
			ConfigurableWhileLoop configurableWhileLoop2 = (ConfigurableWhileLoop)newElement;
			PropertyChangedEventManager.AddListener(configurableWhileLoop2, this, string.Empty);
			PropertyChangedEventManager.AddListener(configurableWhileLoop2.BuiltInMethodLoopIndex, this, "Bounds");
			PropertyChangedEventManager.AddListener(configurableWhileLoop2.BuiltInMethodStopCondition, this, "Bounds");
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(configurableWhileLoop2.Messages, this);
		}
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
			if (sender is BuiltInConfigurableMethodCall)
			{
				RefreshTerminalMargins();
			}
			else if (sender == ConfigurableWhileLoop && propertyName == "InterruptName")
			{
				NotifyPropertyChanged("InterruptName");
			}
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager) && sender == ConfigurableWhileLoop.Messages)
		{
			RefreshIsDisabled();
		}
		return base.ReceiveWeakEvent(managerType, sender, e);
	}

	private void RefreshTerminalMargins()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		SequenceTerminalOutMargin = new Thickness(0.0, ConfigurableWhileLoop.SequenceOutTerminal.Top, 0.0, 0.0);
		double num = Math.Max(0.0, Math.Round(ConfigurableWhileLoop.SequenceOutTerminal.Top + ConfigurableWhileLoop.SequenceOutTerminal.Height / 2.0 - 42.0 - 28.0 - 22.0 + 1.0));
		AboveBracketHeight = new GridLength(num);
	}

	private void RefreshIsDisabled()
	{
		IsDisabled = ConfigurableWhileLoop.Messages.Where((Message a) => a.FormattedText == "UnwiredSequence").Any();
	}

	public void SetInterruptName(string interruptName)
	{
		if (ConfigurableWhileLoop.InterruptName != interruptName)
		{
			using (IActiveTransaction activeTransaction = ConfigurableWhileLoop.TransactionManager.BeginTransaction("SetInterruptName", TransactionPurpose.NonUser))
			{
				ConfigurableWhileLoop.InterruptName = interruptName;
				activeTransaction.Commit();
			}
		}
	}
}
