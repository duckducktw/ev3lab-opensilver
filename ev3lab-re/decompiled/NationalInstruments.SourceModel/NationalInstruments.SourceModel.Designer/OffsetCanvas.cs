using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public class OffsetCanvas : Panel
{
	public static readonly DependencyProperty LeftProperty = DependencyProperty.RegisterAttached("Left", typeof(double), typeof(OffsetCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(double.NaN, OnPositionChanged));

	public static readonly DependencyProperty TopProperty = DependencyProperty.RegisterAttached("Top", typeof(double), typeof(OffsetCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(double.NaN, OnPositionChanged));

	private Point _offset;

	private Point _trimmedOffset;

	private bool _autoOffsetEnabled;

	private bool _suspendAutoOffset;

	private Point _computedOffset;

	private bool _pendingOffsetChange;

	private Point _pendingOldOffset;

	private Point _pendingNewOffset;

	public bool AutoOffsetEnabled
	{
		get
		{
			return _autoOffsetEnabled;
		}
		set
		{
			_autoOffsetEnabled = value;
		}
	}

	public Thickness OffsetPadding
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Point Offset
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _offset;
		}
	}

	internal bool PendingOffsetChange => _pendingOffsetChange;

	public event EventHandler<OffsetChangedEventsArgs> OffsetChanged;

	public static double GetLeft(DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (double)element.GetValue(LeftProperty);
	}

	public static void SetLeft(DependencyObject element, double length)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		element.SetValue(LeftProperty, (object)length);
	}

	public static double GetTop(DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (double)element.GetValue(TopProperty);
	}

	public static void SetTop(DependencyObject element, double length)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		element.SetValue(TopProperty, (object)length);
	}

	public OffsetCanvas()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		_autoOffsetEnabled = true;
		_suspendAutoOffset = false;
		OffsetPadding = new Thickness(0.0);
	}

	public void AddOffset(Point offsetAdjust)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Point offset = _offset;
		offset.X += offsetAdjust.X;
		offset.Y += offsetAdjust.Y;
		Point offset2 = _offset;
		_offset.X = Math.Round(offset.X);
		_offset.Y = Math.Round(offset.Y);
		OnOffsetChanged(new OffsetChangedEventsArgs(offset2, _offset, requested: true));
		((UIElement)this).InvalidateMeasure();
		((UIElement)this).InvalidateArrange();
		((UIElement)this).UpdateLayout();
	}

	public void EnableAutoOffset(bool enable)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (enable != _autoOffsetEnabled)
		{
			_autoOffsetEnabled = enable;
			if (!_autoOffsetEnabled)
			{
				_offset = new Point(0.0, 0.0);
			}
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
		}
	}

	public void SuspendAutoOffset(bool suspend)
	{
		if (_suspendAutoOffset != suspend)
		{
			_suspendAutoOffset = suspend;
			if (!_suspendAutoOffset)
			{
				((UIElement)this).InvalidateMeasure();
				((UIElement)this).InvalidateArrange();
			}
		}
	}

	private static void OnPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		UIElement val = (UIElement)(object)((d is UIElement) ? d : null);
		if (val == null)
		{
			return;
		}
		if (VisualTreeWalker.GetParent((DependencyObject)(object)val) is OffsetCanvas offsetCanvas)
		{
			((UIElement)offsetCanvas).InvalidateArrange();
			return;
		}
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val);
		ContentPresenter val2 = (ContentPresenter)(object)((parent is ContentPresenter) ? parent : null);
		while (val2 != null)
		{
			OffsetCanvas offsetCanvas2 = VisualTreeWalker.GetParent((DependencyObject)(object)val2) as OffsetCanvas;
			DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)val2);
			val2 = (ContentPresenter)(object)((parent2 is ContentPresenter) ? parent2 : null);
			if (offsetCanvas2 != null)
			{
				((UIElement)offsetCanvas2).InvalidateArrange();
			}
		}
	}

	protected virtual void OnOffsetChanged(OffsetChangedEventsArgs args)
	{
		if (OffsetChanged != null)
		{
			OffsetChanged(this, args);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		Point offset = _offset;
		Point offset2 = _offset;
		if (_autoOffsetEnabled && !_suspendAutoOffset)
		{
			offset2.X = double.PositiveInfinity;
			offset2.Y = double.PositiveInfinity;
		}
		Size val = new Size(double.PositiveInfinity, double.PositiveInfinity);
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count == 0)
		{
			offset2.X = 0.0;
			offset2.Y = 0.0;
		}
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item == null)
			{
				continue;
			}
			item.Measure(val);
			if (!_autoOffsetEnabled || _suspendAutoOffset)
			{
				continue;
			}
			double left = GetLeft((DependencyObject)(object)item);
			if (!(item is WireControl) && !double.IsInfinity(left) && !double.IsNaN(left))
			{
				Thickness offsetPadding = OffsetPadding;
				if (left - offsetPadding.Left < offset2.X)
				{
					Thickness offsetPadding2 = OffsetPadding;
					offset2.X = left - offsetPadding2.Left;
				}
			}
			double top = GetTop((DependencyObject)(object)item);
			if (!(item is WireControl) && !double.IsInfinity(top) && !double.IsNaN(top))
			{
				Thickness offsetPadding3 = OffsetPadding;
				if (top - offsetPadding3.Top < offset2.Y)
				{
					Thickness offsetPadding4 = OffsetPadding;
					offset2.Y = top - offsetPadding4.Top;
				}
			}
		}
		if (double.IsInfinity(offset2.X) || double.IsNaN(offset2.X))
		{
			offset2.X = 0.0;
		}
		if (double.IsInfinity(offset2.Y) || double.IsNaN(offset2.Y))
		{
			offset2.Y = 0.0;
		}
		offset2.X = Math.Round(offset2.X);
		offset2.Y = Math.Round(offset2.Y);
		if (_autoOffsetEnabled && !_suspendAutoOffset && offset2 != _computedOffset)
		{
			_computedOffset = offset2;
			offset2.X = 0.0 - offset2.X;
			offset2.Y = 0.0 - offset2.Y;
			if (offset != offset2)
			{
				_pendingOffsetChange = true;
				_pendingOldOffset = offset;
				_pendingNewOffset = offset2;
				((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
				{
					ProcessPendingOffsetChanges();
				}));
			}
		}
		return default;
	}

	public void ProcessPendingOffsetChanges()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (_pendingOffsetChange)
		{
			_pendingOffsetChange = false;
			Point val = TrimOffset(_pendingOldOffset, _pendingNewOffset);
			_trimmedOffset.X = _pendingNewOffset.X - val.X;
			_trimmedOffset.Y = _pendingNewOffset.Y - val.Y;
			_offset = new Point(Math.Round(val.X), Math.Round(val.Y));
			if (_pendingOldOffset != _offset)
			{
				OnOffsetChanged(new OffsetChangedEventsArgs(_pendingOldOffset, _offset, requested: false));
			}
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
		}
	}

	protected virtual Point TrimOffset(Point oldOffset, Point newOffset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return newOffset;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override Size ArrangeOverride(Size arrangeSize)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item != null)
			{
				double num = 0.0;
				double num2 = 0.0;
				double left = GetLeft((DependencyObject)(object)item);
				if (!double.IsNaN(left))
				{
					num = left;
				}
				double top = GetTop((DependencyObject)(object)item);
				if (!double.IsNaN(top))
				{
					num2 = top;
				}
				num += _offset.X;
				num2 += _offset.Y;
				item.Arrange(new Rect(new Point(num, num2), item.DesiredSize));
			}
		}
		return arrangeSize;
	}

	internal void ResetMeasuredOffset()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		_computedOffset = new Point(double.NaN, double.NaN);
	}

	static OffsetCanvas()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
	}
}
