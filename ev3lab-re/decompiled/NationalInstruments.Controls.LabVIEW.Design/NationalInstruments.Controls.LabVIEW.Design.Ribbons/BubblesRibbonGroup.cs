using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class BubblesRibbonGroup : RibbonGroup, IWeakEventListener
{
	private static PropertyIdentifier _bubbleCountId = new PropertyIdentifier("BubbleCount");

	private static PropertyIdentifier _bubbleSizeId = new PropertyIdentifier("BubbleSize");

	private static PropertyIdentifier _bubbleGrowTimeId = new PropertyIdentifier("BubbleGrowTime");

	private static PropertyIdentifier _bubbleRiseTimeId = new PropertyIdentifier("BubbleRiseTime");

	private static PropertyIdentifier _fluidHeightId = new PropertyIdentifier("FluidHeight");

	private IList<FrameworkElement> _selectedElements;

	private bool _lastValuesInitialized;

	private double _lastBubbleCount = 10.0;

	private bool _bubbleCountMixed;

	private double _lastBubbleSize = 10.0;

	private bool _bubbleSizeMixed;

	private double _lastBubbleGrowTime = 10.0;

	private bool _bubbleGrowTimeMixed;

	private double _lastBubbleRiseTime = 10.0;

	private bool _bubbleRiseTimeMixed;

	private double _lastFluidHeight = 0.5;

	private bool _fluidHeightMixed;

	public static readonly DependencyProperty BubbleCountProperty = DependencyProperty.Register("BubbleCount", typeof(int), typeof(BubblesRibbonGroup), new PropertyMetadata((PropertyChangedCallback)BubbleCountChanged));

	public static readonly DependencyProperty BubbleSizeProperty = DependencyProperty.Register("BubbleSize", typeof(double), typeof(BubblesRibbonGroup), new PropertyMetadata((PropertyChangedCallback)BubbleSizeChanged));

	public static readonly DependencyProperty BubbleGrowTimeProperty = DependencyProperty.Register("BubbleGrowTime", typeof(int), typeof(BubblesRibbonGroup), new PropertyMetadata((PropertyChangedCallback)BubbleGrowTimeChanged));

	public static readonly DependencyProperty BubbleRiseTimeProperty = DependencyProperty.Register("BubbleRiseTime", typeof(int), typeof(BubblesRibbonGroup), new PropertyMetadata((PropertyChangedCallback)BubbleRiseTimeChanged));

	public static readonly DependencyProperty FluidHeightProperty = DependencyProperty.Register("FluidHeight", typeof(double), typeof(BubblesRibbonGroup), new PropertyMetadata((PropertyChangedCallback)FluidHeightChanged));








	public int BubbleCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleCountProperty, (object)value);
		}
	}

	public double BubbleSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BubbleSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleSizeProperty, (object)value);
		}
	}

	public int BubbleGrowTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleGrowTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleGrowTimeProperty, (object)value);
		}
	}

	public int BubbleRiseTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleRiseTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleRiseTimeProperty, (object)value);
		}
	}

	public double FluidHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(FluidHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FluidHeightProperty, (object)value);
		}
	}

	public BubblesRibbonGroup(IEnumerable<FrameworkElement> elements)
	{
		_selectedElements = elements.ToList();
		InitializeComponent();
	}

	public void InitializeFromElements(IEnumerable<FrameworkElement> elements)
	{
		_selectedElements = elements.ToList();
		InitializeAllRibbonControls();
		RegisterForPropertyChanges();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		InitializeAllRibbonControls();
		RegisterForPropertyChanges();
	}

	private void RegisterForPropertyChanges()
	{
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement sender = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			PropertyChangedEventManager.AddListener(sender, this, string.Empty);
		}
	}

	private void InitializeAllRibbonControls()
	{
		_lastValuesInitialized = false;
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			InitializeBubbleCount(xamlElement);
			InitializeBubbleSize(xamlElement);
			InitializeBubbleGrowTime(xamlElement);
			InitializeBubbleRiseTime(xamlElement);
			if ((object)xamlElement.ReflectedType != typeof(Bubbles))
			{
				InitializeFluidHeight(xamlElement);
			}
			else
			{
				((UIElement)_fluidHeightTextBox).Visibility = (Visibility)1;
				((UIElement)_fluidHeightLabel).Visibility = (Visibility)1;
			}
			_lastValuesInitialized = true;
		}
	}

	private void InitializeBubbleCount(XamlElement dp)
	{
		int num = (int)dp.GetValueProperty(_bubbleCountId);
		if (!_lastValuesInitialized)
		{
			_lastBubbleCount = num;
			BubbleCount = num;
		}
		else if (!_bubbleCountMixed && (double)num != _lastBubbleCount)
		{
			_bubbleCountMixed = true;
			_bubbleCountTextBox.Value = null;
		}
	}

	private static void BubbleCountChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		BubblesRibbonGroup bubblesRibbonGroup = (BubblesRibbonGroup)(object)obj;
		bubblesRibbonGroup.UpdateBubbleCount((int)e.NewValue);
	}

	public void UpdateBubbleCount(int newValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set numeric format", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_bubbleCountId, newValue);
		}
		activeTransaction.Commit();
	}

	private void InitializeBubbleSize(XamlElement dp)
	{
		double num = (double)dp.GetValueProperty(_bubbleSizeId);
		if (!_lastValuesInitialized)
		{
			_lastBubbleSize = num;
			BubbleSize = num;
		}
		else if (!_bubbleSizeMixed && num != _lastBubbleSize)
		{
			_bubbleSizeMixed = true;
			_bubbleSizeTextBox.Value = null;
		}
	}

	private static void BubbleSizeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		BubblesRibbonGroup bubblesRibbonGroup = (BubblesRibbonGroup)(object)obj;
		bubblesRibbonGroup.UpdateBubbleSize((double)e.NewValue);
	}

	public void UpdateBubbleSize(double newValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set numeric format", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_bubbleSizeId, newValue);
		}
		activeTransaction.Commit();
	}

	private void InitializeBubbleGrowTime(XamlElement dp)
	{
		int num = (int)dp.GetValueProperty(_bubbleGrowTimeId);
		if (!_lastValuesInitialized)
		{
			_lastBubbleGrowTime = num;
			BubbleGrowTime = num;
		}
		else if (!_bubbleGrowTimeMixed && (double)num != _lastBubbleGrowTime)
		{
			_bubbleGrowTimeMixed = true;
			_bubbleGrowTimeTextBox.Value = null;
		}
	}

	private static void BubbleGrowTimeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		BubblesRibbonGroup bubblesRibbonGroup = (BubblesRibbonGroup)(object)obj;
		bubblesRibbonGroup.UpdateBubbleGrowTime((int)e.NewValue);
	}

	public void UpdateBubbleGrowTime(int newValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set numeric format", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_bubbleGrowTimeId, newValue);
		}
		activeTransaction.Commit();
	}

	private void InitializeBubbleRiseTime(XamlElement dp)
	{
		int num = (int)dp.GetValueProperty(_bubbleRiseTimeId);
		if (!_lastValuesInitialized)
		{
			_lastBubbleRiseTime = num;
			BubbleRiseTime = num;
		}
		else if (!_bubbleRiseTimeMixed && (double)num != _lastBubbleRiseTime)
		{
			_bubbleRiseTimeMixed = true;
			_bubbleRiseTimeTextBox.Value = null;
		}
	}

	private static void BubbleRiseTimeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		BubblesRibbonGroup bubblesRibbonGroup = (BubblesRibbonGroup)(object)obj;
		bubblesRibbonGroup.UpdateBubbleRiseTime((int)e.NewValue);
	}

	public void UpdateBubbleRiseTime(int newValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set numeric format", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_bubbleRiseTimeId, newValue);
		}
		activeTransaction.Commit();
	}

	private void InitializeFluidHeight(XamlElement dp)
	{
		double num = (double)dp.GetValueProperty(_fluidHeightId);
		if (!_lastValuesInitialized)
		{
			_lastFluidHeight = num;
			FluidHeight = num;
		}
		else if (!_fluidHeightMixed && num != _lastFluidHeight)
		{
			_fluidHeightMixed = true;
			_fluidHeightTextBox.Value = null;
		}
	}

	private static void FluidHeightChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		BubblesRibbonGroup bubblesRibbonGroup = (BubblesRibbonGroup)(object)obj;
		bubblesRibbonGroup.UpdateFluidHeight((double)e.NewValue);
	}

	public void UpdateFluidHeight(double newValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set numeric format", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_fluidHeightId, newValue);
		}
		activeTransaction.Commit();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			OnModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		return false;
	}

	private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		_lastValuesInitialized = false;
		if (e.PropertyName == "BubbleCount")
		{
			foreach (FrameworkElement selectedElement in _selectedElements)
			{
				XamlElement dp = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
				InitializeBubbleCount(dp);
			}
		}
		else if (e.PropertyName == "BubbleSize")
		{
			foreach (FrameworkElement selectedElement2 in _selectedElements)
			{
				XamlElement dp2 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement2);
				InitializeBubbleSize(dp2);
			}
		}
		else if (e.PropertyName == "BubbleGrowTime")
		{
			foreach (FrameworkElement selectedElement3 in _selectedElements)
			{
				XamlElement dp3 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement3);
				InitializeBubbleGrowTime(dp3);
			}
		}
		else if (e.PropertyName == "BubbleRiseTime")
		{
			foreach (FrameworkElement selectedElement4 in _selectedElements)
			{
				XamlElement dp4 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement4);
				InitializeBubbleRiseTime(dp4);
			}
		}
		else if (e.PropertyName == "FluidHeight")
		{
			foreach (FrameworkElement selectedElement5 in _selectedElements)
			{
				XamlElement dp5 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement5);
				InitializeFluidHeight(dp5);
			}
		}
		_lastValuesInitialized = true;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((FrameworkElement)this).DataContext = this;
	}

	[DebuggerNonUserCode]
	static BubblesRibbonGroup()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
	}
}
