using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class TerminalControl : UserControl, ITerminalVisual, INotifyPropertyChanged, IWeakEventListener
{
	private bool _highlighted;

	private double _scale = 1.0;






	public Brush SelectionFill
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			if (!_highlighted)
			{
				return (Brush)new SolidColorBrush(Color.FromArgb((byte)1, (byte)128, (byte)128, (byte)128));
			}
			return (Brush)new SolidColorBrush(Color.FromArgb((byte)128, (byte)128, (byte)128, (byte)128));
		}
	}

	public Thickness LeftBackgroundMargin
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			return new Thickness(-6.0, -3.0, InsideThinkness, -3.0);
		}
	}

	public Thickness RightBackgroundMargin
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			return new Thickness(InsideThinkness, -3.0, -6.0, -3.0);
		}
	}

	public Thickness TopBackgroundMargin
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			return new Thickness(-3.0, -6.0, -3.0, InsideThinkness);
		}
	}

	public Thickness BottomBackgroundMargin
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			return new Thickness(-3.0, InsideThinkness, -3.0, -6.0);
		}
	}

	private WireableTerminal Terminal => ((FrameworkElement)this).DataContext as WireableTerminal;

	private double InsideThinkness
	{
		get
		{
			if (UseWideTerminals)
			{
				if (IsTransactionStarted)
				{
					return -14.0 * _scale;
				}
				return -6.0 * _scale;
			}
			if (IsTransactionStarted)
			{
				return -8.0 * _scale;
			}
			return -4.0 * _scale;
		}
	}

	private bool UseWideTerminals
	{
		get
		{
			if (Terminal != null && Terminal.Parent != null && Terminal.Parent is IViewElement { Width: >=28.0 })
			{
				return true;
			}
			return false;
		}
	}

	private bool IsTransactionStarted
	{
		get
		{
			if (Terminal != null && Terminal.Parent != null && Terminal.Parent.TransactionManager != null)
			{
				return Terminal.Parent.TransactionManager.IsTransactionStarted;
			}
			return false;
		}
	}

	public bool ShouldShowTerminalNames => true;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalControl()
	{
		InitializeComponent();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("RootBinding")).Value = this;
	}

	private void NotifyMarginChanged()
	{
		NotifyPropertyChanged("LeftBackgroundMargin");
		NotifyPropertyChanged("RightBackgroundMargin");
		NotifyPropertyChanged("TopBackgroundMargin");
		NotifyPropertyChanged("BottomBackgroundMargin");
	}

	public void Initialize(TerminalVisualPositioning positioning)
	{
		switch (positioning)
		{
		case TerminalVisualPositioning.Above:
		case TerminalVisualPositioning.Below:
			((UIElement)_horizontalGrid).Visibility = (Visibility)1;
			((UIElement)_verticalGrid).Visibility = (Visibility)0;
			break;
		case TerminalVisualPositioning.LeftOf:
		case TerminalVisualPositioning.RightOf:
			((UIElement)_horizontalGrid).Visibility = (Visibility)0;
			((UIElement)_verticalGrid).Visibility = (Visibility)1;
			break;
		}
		if (Terminal != null)
		{
			WeakEventManagerBase<ITransactionManager, TransactionStartedEventManager>.AddListener(Terminal.TransactionManager, this);
			WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>.AddListener(Terminal.TransactionManager, this);
			WeakEventManagerBase<ITransactionManager, TransactionEndedEventManager>.AddListener(Terminal.TransactionManager, this);
		}
		NotifyMarginChanged();
	}

	public bool ScaleTo(double scale)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (_scale != scale)
		{
			_scale = scale;
			NotifyMarginChanged();
		}
		((FrameworkElement)_horizontalGrid).Width = 10.0 * scale;
		((FrameworkElement)_horizontalGrid).Height = 8.0 * scale;
		((PresentationFrameworkCollection<ColumnDefinition>)(object)_horizontalGrid.ColumnDefinitions)[1].Width = new GridLength(4.0 * scale);
		((PresentationFrameworkCollection<ColumnDefinition>)(object)_horizontalGrid.ColumnDefinitions)[2].Width = new GridLength(4.0 * scale);
		((FrameworkElement)_verticalGrid).Width = 8.0 * scale;
		((FrameworkElement)_verticalGrid).Height = 10.0 * scale;
		((PresentationFrameworkCollection<RowDefinition>)(object)_verticalGrid.RowDefinitions)[1].Height = new GridLength(4.0 * scale);
		((PresentationFrameworkCollection<RowDefinition>)(object)_verticalGrid.RowDefinitions)[2].Height = new GridLength(4.0 * scale);
		return true;
	}

	public void HighlightTerminal(bool highlight)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_highlighted = highlight;
		if (highlight)
		{
			((Shape)_horizontalTerminal).Stroke = (Brush)(object)Brushes.Black;
			((FrameworkElement)_horizontalTerminal).Margin = new Thickness(-1.0);
			((Shape)_verticalTerminal).Stroke = (Brush)(object)Brushes.Black;
			((FrameworkElement)_verticalTerminal).Margin = new Thickness(-1.0);
		}
		else
		{
			((FrameworkElement)_horizontalTerminal).Margin = new Thickness(0.0);
			((Shape)_horizontalTerminal).Stroke = (Brush)(object)Brushes.Gray;
			((FrameworkElement)_horizontalTerminal).Margin = new Thickness(0.0);
			((FrameworkElement)_verticalTerminal).Margin = new Thickness(0.0);
			((Shape)_verticalTerminal).Stroke = (Brush)(object)Brushes.Gray;
			((FrameworkElement)_verticalTerminal).Margin = new Thickness(0.0);
		}
		NotifyPropertyChanged("SelectionFill");
	}

	public Rect UpdateArrangeRect(Rect defaultArrangeRect, Point transfomredHotspot, TerminalVisualPositioning determinedPositioning, Terminal terminal, bool isHighlighted)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return defaultArrangeRect;
	}

	protected void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(TransactionStartedEventManager))
		{
			TransactionEventArgs e2 = (TransactionEventArgs)e;
			if (e2.Scope == TransactionScope.Outer)
			{
				NotifyMarginChanged();
			}
			return true;
		}
		if ((object)managerType == typeof(TransactionStateChangedEventManager))
		{
			TransactionEventArgs e3 = (TransactionEventArgs)e;
			if (e3.Scope == TransactionScope.Outer)
			{
				NotifyMarginChanged();
			}
			return true;
		}
		if ((object)managerType == typeof(TransactionEndedEventManager))
		{
			TransactionEventArgs e4 = (TransactionEventArgs)e;
			if (e4.Scope == TransactionScope.Outer)
			{
				NotifyMarginChanged();
			}
			return true;
		}
		return false;
	}

}
