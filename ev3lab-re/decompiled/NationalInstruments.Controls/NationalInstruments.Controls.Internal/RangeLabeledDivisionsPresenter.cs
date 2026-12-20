using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class RangeLabeledDivisionsPresenter<TData> : ScaleDivisionsPresenter<TData>
{
	private sealed class SavedRelativeOrientation : RelativeOrientation
	{
		public double BaseAngle { get; set; }

		public override double GetRotationAngle(double baseAngle)
		{
			BaseAngle = baseAngle;
			return 0.0;
		}
	}

	private enum EditorPosition
	{
		Minimum = 1,
		Maximum
	}

	private const int MinimumLabelCount = 2;

	private const int EditorIndex = 0;

	private const int MinimumIndex = 1;

	private const int MaximumIndex = 2;

	private string _toolTipMaximumValueLabel = string.Empty;

	private string _toolTipMinimumValueLabel = string.Empty;

	private DependencyProperty _contextHelpIdProperty;

	private static readonly Thickness _labelOcclusionMargin;

	private int _divisionsEstimate = 2;

	private ValuePresenterArgs _presenterArgs;

	private UIElement _editedLabel1;

	private UIElement _editedLabel2;

	private ScaleLabeledDivisions _privateBackingFieldForProperty_ScaleDivisions;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	private static readonly DependencyProperty IsRangeEditableProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	private static readonly DependencyProperty ExtremeLabelInfoProperty;

	private ValuePresenter _privateBackingFieldForProperty_DefaultPresenter;

	private TextBox _privateBackingFieldForProperty_Editor;

	private ValueFormatter EditRangeValueFormatter => (ScaleDivisions.LabelPresenter as ValueFormatter) ?? (DefaultPresenter as ValueFormatter);

	private UIElement EditorParent => ((FrameworkElement)Editor).Parent.AssertType<UIElement>(new string[0]);

	private ScaleLabeledDivisions ScaleDivisions
	{
		get
		{
			return _privateBackingFieldForProperty_ScaleDivisions;
		}
		set
		{
			if (!EqualityComparer<ScaleLabeledDivisions>.Default.Equals(_privateBackingFieldForProperty_ScaleDivisions, value))
			{
				_privateBackingFieldForProperty_ScaleDivisions = value;
			}
		}
	}

	private bool IsRangeEditable
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsRangeEditableProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsRangeEditableProperty, (object)value);
		}
	}

	private ValuePresenter DefaultPresenter
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DefaultPresenter, null))
			{
				DefaultPresenter = CreateDefaultPresenter();
			}
			return _privateBackingFieldForProperty_DefaultPresenter;
		}
		set
		{
			if (!EqualityComparer<ValuePresenter>.Default.Equals(_privateBackingFieldForProperty_DefaultPresenter, value))
			{
				_privateBackingFieldForProperty_DefaultPresenter = value;
			}
		}
	}

	private TextBox Editor
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_Editor, null))
			{
				Editor = CreateTextEditor();
			}
			return _privateBackingFieldForProperty_Editor;
		}
		set
		{
			if (!EqualityComparer<TextBox>.Default.Equals(_privateBackingFieldForProperty_Editor, value))
			{
				_privateBackingFieldForProperty_Editor = value;
			}
		}
	}

	public RangeLabeledDivisionsPresenter()
		: base("MajorLabels")
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Edge.Parent = "MajorTicks";
		((FrameworkElement)Edge).Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
	}

	public void UpdateSettings(RangeLabeledDivisions scaleDivisions, bool isRangeEditable, IRangeDataMapper<TData> dataMapper, RangeDivisionsMode mode)
	{
		UpdateSettings(dataMapper, mode);
		ScaleDivisions = scaleDivisions;
		IsRangeEditable = isRangeEditable;
	}

	protected override void InitializeElements(RegionChildLayoutInfo info)
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		Brush val = ScaleDivisions.LabelBrush ?? Presenter.Owner.GetValueOrDefault((Control o) => o.Foreground);
		if (_presenterArgs == null || _presenterArgs.Culture != currentCulture || _presenterArgs.Foreground != val)
		{
			_presenterArgs = new ValuePresenterArgs(currentCulture, val);
		}
		base.InitializeElements(info);
	}

	protected override IList<TData> GetDivisions(RegionChildLayoutInfo info)
	{
		if (Mode.RequiresDivisionsEstimate)
		{
			_divisionsEstimate = CalculateDivisionsEstimate(info);
		}
		return Mode.GetDivisions(DataMapper, _divisionsEstimate);
	}

	protected override IEnumerable<TData> GetVisibleDivisions(IEnumerable<TData> divisions)
	{
		TData[] standardDivisions = GetStandardDivisions(DataMapper.Range);
		IEnumerable<TData> visibleDivisions = base.GetVisibleDivisions(divisions);
		return standardDivisions.Concat(visibleDivisions.Except(standardDivisions.Skip(1)));
	}

	protected override void UpdateVisual(int index, TData division, ScalePresenter presenter, ref UIElement visual)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		if (presenter != null && string.IsNullOrEmpty(_toolTipMaximumValueLabel))
		{
			_toolTipMinimumValueLabel = presenter.ToolTipMinimumValueLabel;
			_toolTipMaximumValueLabel = presenter.ToolTipMaximumValueLabel;
			_contextHelpIdProperty = (DependencyProperty)presenter.ContextHelpIdProperty;
		}
		if (index == 0)
		{
			visual = EditorParent;
			return;
		}
		ValuePresenter valuePresenter = ScaleDivisions.LabelPresenter ?? DefaultPresenter;
		UIElement val = valuePresenter.Visualize(division, _presenterArgs, visual);
		if (!object.ReferenceEquals(visual, val))
		{
			if (visual != null)
			{
				visual.MouseLeftButtonDown -= OnLabelMouseLeftButtonDown;
				((DependencyObject)visual).ClearValue(ExtremeLabelInfoProperty);
			}
			ScaleDivisions.SetLabelBindings(val, presenter);
			RegionPanel.SetOcclusionMargin(val, _labelOcclusionMargin);
			RegionPanel.SetRelativeHorizontalAlignment(val, RelativeAlignment.Center);
			RegionPanel.SetLayoutOptions(val, RegionLayoutOptions.ClipLayout);
			if (index <= 2)
			{
				RegionPanel.SetRelativeHorizontalAlignment(val, (index != 1) ? RelativeAlignment.Far : RelativeAlignment.Near);
				val.MouseLeftButtonDown += OnLabelMouseLeftButtonDown;
				RegionPanel.SetZIndex(val, 1);
				SetExtremeLabelInfo(val, Tuple.Create(this, (EditorPosition)index));
				FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
				if (val2 != null)
				{
					MatchedValueConverter matchedValueConverter = new MatchedValueConverter();
					matchedValueConverter.DefaultValue = false;
					matchedValueConverter.DefaultResult = DependencyProperty.UnsetValue;
					MatchedValueConverter matchedValueConverter2 = matchedValueConverter;
					matchedValueConverter2.Matches.Add(new MatchPair
					{
						Value = true,
						Result = Cursors.IBeam
					});
					Binding val3 = this.CreateBinding(IsRangeEditableProperty);
					val3.Converter = (IValueConverter)(object)matchedValueConverter2;
					val2.SetBinding(FrameworkElement.CursorProperty, val3);
				}
			}
		}
		visual = val;
		base.UpdateVisual(index, division, presenter, ref visual);
	}

	private static void InitializeType()
	{
		IsRangeEditableProperty.RegisterNonPublicDependencyProperty("IsRangeEditable", typeof(RangeLabeledDivisionsPresenter<TData>));
	}

	private static TData[] GetStandardDivisions(Range<TData> range)
	{
		return new TData[3]
		{
			default,
			range.Minimum,
			range.Maximum
		};
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ValueFormatter CreateDefaultPresenter()
	{
		Type typeFromHandle = typeof(TData);
		if ((object)typeFromHandle == typeof(double) || (object)typeFromHandle == typeof(float) || (object)typeFromHandle == typeof(decimal))
		{
			return new GeneralValueFormatter("0.##");
		}
		if ((object)typeFromHandle == typeof(DateTime) || (object)typeFromHandle == typeof(TimeSpan))
		{
			return new GeneralValueFormatter("H:mm:ss.fff");
		}
		return new GeneralValueFormatter("G");
	}

	private int CalculateDivisionsEstimate(RegionChildLayoutInfo info)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		TData[] standardDivisions = GetStandardDivisions(DataMapper.Range);
		UpdateVisuals(info, standardDivisions, standardDivisions.Length);
		Rect transformedBounds = GetTransformedBounds(info.ParentGeometry);
		bool flag = transformedBounds.Width < transformedBounds.Height;
		double num = (flag ? transformedBounds.Height : transformedBounds.Width);
		IList<RegionElement> elements = info.Elements;
		double edgeLength = GetEdgeLength(info.MeasureReferenceElement(elements[1].Element), flag);
		double edgeLength2 = GetEdgeLength(info.MeasureReferenceElement(elements[2].Element), flag);
		if (edgeLength <= 0.0 || edgeLength2 <= 0.0 || num <= 0.0)
		{
			return _divisionsEstimate;
		}
		double num2;
		for (num2 = Math.Max(edgeLength, edgeLength2); num2 < 0.025 * num; num2 *= 2.0)
		{
		}
		int val = (int)Math.Ceiling(num / (num2 * 2.9));
		return Math.Max(val, 2);
	}

	private static Rect GetTransformedBounds(RegionGeometry geometry)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Rect screenLayoutBounds = geometry.GetScreenLayoutBounds();
		Transform val = geometry.UpdateElementTransform(null);
		return ((GeneralTransform)val).TransformBounds(screenLayoutBounds);
	}

	private static double GetEdgeLength(Size transformedBounds, bool useHeight)
	{
		if (!useHeight)
		{
			return transformedBounds.Width;
		}
		return transformedBounds.Height;
	}

	private TextBox CreateTextEditor()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		TextBox val = new TextBox();
		((UIElement)val).Visibility = (Visibility)1;
		TextBox val2 = val;
		Canvas val3 = new Canvas();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val3).Children).Add((UIElement)(object)val2);
		Canvas element = val3;
		Canvas.SetZIndex((UIElement)(object)val2, 9);
		((UIElement)val2).KeyDown += EditorKeyDown;
		((UIElement)val2).LostFocus += EditorLostFocus;
		((FrameworkElement)val2).SizeChanged += OnEditorSizeChanged;
		((FrameworkElement)val2).SizeChanged += (object sender, SizeChangedEventArgs args) =>
		{
			((Control)Editor).Focus();
		};
		RegionPanel.SetZIndex((UIElement)(object)element, 2);
		RegionPanel.SetOcclusionMargin((UIElement)(object)element, new Thickness(0.0));
		RegionPanel.SetLayoutOptions((UIElement)(object)element, RegionLayoutOptions.ClipLayout);
		RegionPanel.SetRelativeOrientation((UIElement)(object)element, new SavedRelativeOrientation());
		RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)element, RelativeAlignment.Center);
		return val2;
	}

	private static void OnEditorSizeChanged(object sender, EventArgs e)
	{
		FrameworkElement val = sender.AssertType<FrameworkElement>(new string[0]);
		UIElement element = val.Parent.AssertType<UIElement>(new string[0]);
		EditorPosition editorPosition = val.Tag.AssertType<EditorPosition>(new string[0]);
		SavedRelativeOrientation savedRelativeOrientation = RegionPanel.GetRelativeOrientation(element).AssertType<SavedRelativeOrientation>(new string[0]);
		int num = (int)AngleUtility.ModAngleToBetween0And360(savedRelativeOrientation.BaseAngle);
		bool flag;
		bool flag2;
		if (num % 180 == 0)
		{
			flag = editorPosition == EditorPosition.Minimum;
			flag2 = num == 0;
		}
		else
		{
			flag = num == 90;
			flag2 = editorPosition == EditorPosition.Minimum;
		}
		double num2 = (flag ? (-5.0) : (5.0 - val.ActualWidth));
		double num3 = (flag2 ? (3.0 - val.ActualHeight) : (-3.0));
		Canvas.SetLeft((UIElement)(object)val, num2);
		Canvas.SetTop((UIElement)(object)val, num3);
	}

	private void OnLabelMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		UIElement val = sender.AssertType<UIElement>(new string[0]);
		if (_editedLabel1 == null)
		{
			_editedLabel1 = val;
		}
		else
		{
			if (!object.ReferenceEquals(_editedLabel1, val))
			{
				_editedLabel2 = val;
			}
			_editedLabel1.Opacity = 1.0;
		}
		if (_editedLabel2 != null)
		{
			_editedLabel2.Opacity = 1.0;
		}
		Tuple<RangeLabeledDivisionsPresenter<TData>, EditorPosition> extremeLabelInfo = GetExtremeLabelInfo(val);
		if (extremeLabelInfo != null)
		{
			RangeLabeledDivisionsPresenter<TData> item = extremeLabelInfo.Item1;
			bool flag;
			if (item.IsEditing)
			{
				Range<TData> range = item.DataMapper.Range;
				item.OnEditorTextChanged();
				flag = range != item.DataMapper.Range;
			}
			else
			{
				flag = false;
			}
			if (!flag && item.IsRangeEditable)
			{
				val.Opacity = 0.0;
				item.StartTextEditor(extremeLabelInfo.Item2);
			}
		}
		e.Handled = true;
	}

	private void StartTextEditor(EditorPosition labelPosition)
	{
		IsEditing = true;
		((FrameworkElement)Editor).Tag = labelPosition;
		TData value = VisibleDivisions[(int)labelPosition];
		double value2 = DataMapper.Map(value);
		RegionPanel.SetRelativeHorizontalPosition(EditorParent, value2);
		if (labelPosition == EditorPosition.Maximum)
		{
			ToolTipService.SetToolTip((DependencyObject)(object)Editor, (object)_toolTipMaximumValueLabel);
			if (_contextHelpIdProperty != null)
			{
				((DependencyObject)Editor).SetValue(_contextHelpIdProperty, (object)"DataloggingMaximumValue");
			}
		}
		else
		{
			ToolTipService.SetToolTip((DependencyObject)(object)Editor, (object)_toolTipMinimumValueLabel);
			if (_contextHelpIdProperty != null)
			{
				((DependencyObject)Editor).SetValue(_contextHelpIdProperty, (object)"DataloggingMinimumValue");
			}
		}
		InitializeEditorText(labelPosition);
		((UIElement)Editor).Visibility = (Visibility)0;
		OnEditorSizeChanged(Editor, EventArgs.Empty);
		Editor.SelectAll();
		((Control)Editor).Focus();
	}

	private void InitializeEditorText(EditorPosition editorPosition)
	{
		TData value = ((editorPosition == EditorPosition.Minimum) ? DataMapper.Range.Minimum : DataMapper.Range.Maximum);
		string text = EditRangeValueFormatter.Format(value, _presenterArgs);
		Editor.Text = text;
	}

	private void EndTextEditor()
	{
		((UIElement)Editor).Visibility = (Visibility)1;
		((FrameworkElement)Editor).Tag = null;
		IsEditing = false;
		if (_editedLabel1 != null)
		{
			_editedLabel1.Opacity = 1.0;
		}
		if (_editedLabel2 != null)
		{
			_editedLabel2.Opacity = 1.0;
		}
	}

	private void EditorKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		Key key = e.Key;
		if ((int)key != 3)
		{
			if ((int)key == 8)
			{
				EndTextEditor();
			}
		}
		else
		{
			OnEditorTextChanged();
		}
	}

	private void EditorLostFocus(object sender, RoutedEventArgs e)
	{
		if (IsEditing)
		{
			if (object.ReferenceEquals(Editor, FocusManager.GetFocusedElement()))
			{
				((Control)Editor).Focus();
			}
			else
			{
				OnEditorTextChanged();
			}
		}
	}

	private void OnEditorTextChanged()
	{
		if (EditRangeValueFormatter.TryParse<TData>(Editor.Text, new ValuePresenterArgs(CultureInfo.CurrentCulture), out var parsedValue))
		{
			Range<TData> range = DataMapper.Range;
			Range<TData> range2;
			if (object.Equals(((FrameworkElement)Editor).Tag, EditorPosition.Minimum))
			{
				range2 = ((range.Comparer.Compare(parsedValue, range.Maximum) >= 0) ? new Range<TData>(range.Minimum, parsedValue) : new Range<TData>(parsedValue, range.Maximum));
			}
			else
			{
				range2 = ((range.Comparer.Compare(parsedValue, range.Minimum) < 0) ? new Range<TData>(parsedValue, range.Maximum) : new Range<TData>(range.Minimum, parsedValue));
			}
			range2 = DataMapper.CoerceRange(range2);
			DataMapper.Range = range2;
		}
		EndTextEditor();
	}

	private void OnIsRangeEditableChanged()
	{
		if (!IsRangeEditable && IsEditing)
		{
			EndTextEditor();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeLabeledDivisionsPresenter()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		_labelOcclusionMargin = new Thickness(0.0, -3.5, 0.0, -3.5);
		ExtremeLabelInfoProperty = DependencyProperty.RegisterAttached("ExtremeLabelInfo", typeof(Tuple<RangeLabeledDivisionsPresenter<TData>, EditorPosition>), typeof(RangeLabeledDivisionsPresenter<TData>), new PropertyMetadata((object)null));
		IsRangeEditableProperty = DependencyProperty.Register("IsRangeEditable", typeof(bool), typeof(RangeLabeledDivisionsPresenter<TData>), new PropertyMetadata((object)false, (PropertyChangedCallback)IsRangeEditableChangedShim));
		InitializeType();
	}

	private static void IsRangeEditableChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeLabeledDivisionsPresenter<TData> rangeLabeledDivisionsPresenter = (RangeLabeledDivisionsPresenter<TData>)(object)d;
		rangeLabeledDivisionsPresenter.OnIsRangeEditableChanged();
	}

	private static Tuple<RangeLabeledDivisionsPresenter<TData>, EditorPosition> GetExtremeLabelInfo(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (Tuple<RangeLabeledDivisionsPresenter<TData>, EditorPosition>)((DependencyObject)element).GetValue(ExtremeLabelInfoProperty);
	}

	private static void SetExtremeLabelInfo(UIElement element, Tuple<RangeLabeledDivisionsPresenter<TData>, EditorPosition> value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(ExtremeLabelInfoProperty, (object)value);
	}
}
