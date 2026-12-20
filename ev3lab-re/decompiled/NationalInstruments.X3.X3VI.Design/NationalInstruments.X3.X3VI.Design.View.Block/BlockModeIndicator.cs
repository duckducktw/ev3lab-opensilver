using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class BlockModeIndicator : UserControl, ICreatePopup<BlockDefinition>
{
	internal class BlockModeIndicatorConfiguratorHelper : ConfiguratorHelper<BlockDefinition>
	{
		private BlockModeIndicator _blockModeIndicator;

		private BlockNodeViewModel ViewModel => _blockModeIndicator.ViewModel;

		public BlockModeIndicatorConfiguratorHelper(BlockModeIndicator blockModeIndicator)
			: base((ICreatePopup<BlockDefinition>)blockModeIndicator)
		{
			_blockModeIndicator = blockModeIndicator;
		}

		protected override PopupControlAndPlacementInfo<BlockDefinition> CreatePopupControlAndPlacementInfo(Point point)
		{
			Placement placement = Placement.Custom;
			double customLeft = 4.0;
			double customTop = 23.0;
			ModeSelectorCategory modeSelectorRootCategory = ViewModel.ModeSelectorRootCategory;
			PopupControlAndPlacementInfo<BlockDefinition> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<BlockDefinition>();
			popupControlAndPlacementInfo.ThePopupControl = new ModePickerPopup(modeSelectorRootCategory, ViewModel.BlockDefinition);
			popupControlAndPlacementInfo.Placement = placement;
			popupControlAndPlacementInfo.CustomTop = customTop;
			popupControlAndPlacementInfo.CustomLeft = customLeft;
			return popupControlAndPlacementInfo;
		}
	}

	private BlockModeIndicatorConfiguratorHelper _configuratorHelper;





	internal BlockNodeViewModel ViewModel => ((FrameworkElement)this).DataContext as BlockNodeViewModel;

	public ITransactionManager TransactionManager => ViewModel.TransactionManager;

	public FrameworkElement ClickableUIElement => (FrameworkElement)(object)this;

	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)this;

	public bool CanBeConfigured => true;

	public bool OnDiagramCanvas => true;

	public BlockModeIndicator()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		InitializeComponent();
		_configuratorHelper = new BlockModeIndicatorConfiguratorHelper(this);
		((FrameworkElement)this).Loaded += BlockModeIndicator_FirstLoaded;
		BlockModeIndicatorConfiguratorHelper configuratorHelper = _configuratorHelper;
		EventHandler value = (object sender, EventArgs e) =>
		{
			ClearModeSelectorTooltip();
		};
		configuratorHelper.ConfigurationStarted += value;
		_configuratorHelper.ConfigurationDone += (object sender, EventArgs e) =>
		{
			SetModeSelectorTooltip();
		};
	}

	private void BlockModeIndicator_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= BlockModeIndicator_FirstLoaded;
		SetModeSelectorTooltip();
	}

	private void SetModeSelectorTooltip()
	{
		ToolTipService.SetToolTip((DependencyObject)(object)this, (object)((ViewModel != null) ? ViewModel.BlockModeIndicatorTooltip : null));
	}

	private void ClearModeSelectorTooltip()
	{
		ToolTipService.SetToolTip((DependencyObject)(object)this, (object)null);
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	public BlockDefinition GetCurrentValue()
	{
		return null;
	}

	public void SetConfiguredValue(BlockDefinition configuredValue)
	{
		ViewModel.BlockDefinition = configuredValue;
	}

	public void OnMouseEnter()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BackgroundImage.Source = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/block-mode-indicator-mouseover.png", UriKind.Relative));
		ViewModel.MouseOver = true;
	}

	public void OnMouseLeave()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BackgroundImage.Source = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/block-mode-indicator.png", UriKind.Relative));
		ViewModel.MouseOver = false;
	}

	public void OnMouseLeftButtonDown()
	{
		ViewModel.MouseOver = false;
	}

}
