using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ArrayPanel : Panel
{
	private Size _internalCellSize;

	public static readonly DependencyProperty VisibleRowsProperty;

	public static readonly DependencyProperty VisibleColumnsProperty;

	public static readonly DependencyProperty ArrayRankProperty;

	public static readonly DependencyProperty FirstIndexProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty CellWidthProperty;

	public static readonly DependencyProperty CellHeightProperty;

	private static readonly DependencyProperty ActualRowsPropertyKey;

	internal static readonly DependencyProperty ActualRowsProperty;

	private static readonly DependencyProperty ActualColumnsPropertyKey;

	internal static readonly DependencyProperty ActualColumnsProperty;

	private bool _privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL;

	public int ActualRows
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ActualRowsProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualRowsPropertyKey, (object)value);
		}
	}

	public int ActualColumns
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ActualColumnsProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualColumnsPropertyKey, (object)value);
		}
	}

	public int VisibleRows
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(VisibleRowsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VisibleRowsProperty, (object)value);
		}
	}

	public int VisibleColumns
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(VisibleColumnsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VisibleColumnsProperty, (object)value);
		}
	}

	public int ArrayRank
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ArrayRankProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrayRankProperty, (object)value);
		}
	}

	public ArrayElementIndex FirstIndex
	{
		get
		{
			return (ArrayElementIndex)((DependencyObject)this).GetValue(FirstIndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FirstIndexProperty, (object)value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	public double CellWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CellWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CellWidthProperty, (object)value);
		}
	}

	public double CellHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CellHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CellHeightProperty, (object)value);
		}
	}

	private void OnFirstIndexChanged()
	{
		((IEnumerable)((Panel)this).Children).OfType<ArrayElement>().FirstOrDefault((ArrayElement element) => element.IsEditing)?.EndEdit();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		ArrayViewer ancestor = ((DependencyObject)(object)this).GetAncestor<ArrayViewer>();
		ArrayElementGenerator valueOrDefault = ancestor.GetValueOrDefault((ArrayViewer o) => o.ElementGenerator);
		_internalCellSize = CalculateCellSize(valueOrDefault, CellWidth, CellHeight, (Control)(object)ancestor);
		int num = CalculateRowCount(availableSize.Height);
		int num2 = CalculateColumnCount(availableSize.Width);
		ActualRows = num;
		ActualColumns = num2;
		if (valueOrDefault != null)
		{
			UIElementCollection children = ((Panel)this).Children;
			ArrayElementIndex arrayElementIndex = FirstIndex ?? ArrayElementIndex.Empty;
			valueOrDefault.BeginGeneration();
			VirtualizeElements(valueOrDefault, children, arrayElementIndex, num, num2);
			RealizeElements(valueOrDefault, children, arrayElementIndex, num, num2, (Control)(object)ancestor);
			valueOrDefault.EndGeneration();
		}
		double num3 = _internalCellSize.Width * (double)num2;
		double num4 = _internalCellSize.Height * (double)num;
		return new Size(num3, num4);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		int actualColumns = ActualColumns;
		UIElementCollection children = ((Panel)this).Children;
		for (int i = 0; i < ((PresentationFrameworkCollection<UIElement>)(object)children).Count; i++)
		{
			UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)children)[i];
			int num = i / actualColumns;
			int num2 = i % actualColumns;
			double num3 = (double)num2 * _internalCellSize.Width;
			double num4 = (double)num * _internalCellSize.Height;
			Rect val2 = new Rect(num3, num4, _internalCellSize.Width, _internalCellSize.Height);
			val.Arrange(val2);
		}
		return finalSize;
	}

	private Size CalculateCellSize(ArrayElementGenerator generator, double desiredWidth, double desiredHeight, Control owner)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Size val = new Size(desiredWidth, desiredHeight);
		if (double.IsInfinity(val.Width) || double.IsInfinity(val.Height))
		{
			Size val2 = default;
			FrameworkElement valueOrDefault = generator.GetValueOrDefault((ArrayElementGenerator g) => g.Generate(ArrayElementIndex.Empty, out var _));
			if (valueOrDefault != null)
			{
				UIElementCollection children = ((Panel)this).Children;
				((UIElement)valueOrDefault).Opacity = 0.0;
				valueOrDefault.Margin = owner.Padding;
				((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)(object)valueOrDefault);
				((UIElement)valueOrDefault).Measure(val);
				val2 = ((UIElement)valueOrDefault).DesiredSize;
				RemoveChildRange(generator, children, ((PresentationFrameworkCollection<UIElement>)(object)children).Count - 1, 1);
			}
			if (double.IsInfinity(val.Width))
			{
				val.Width = val2.Width;
			}
			if (double.IsInfinity(val.Height))
			{
				val.Height = val2.Height;
			}
		}
		return val;
	}

	private static void VirtualizeElements(ArrayElementGenerator generator, UIElementCollection children, ArrayElementIndex firstIndex, int rows, int columns)
	{
		int num = -1;
		int num2 = -1;
		for (int num3 = ((PresentationFrameworkCollection<UIElement>)(object)children).Count - 1; num3 >= 0; num3--)
		{
			ArrayElementIndex valueOrDefault = ((PresentationFrameworkCollection<UIElement>)(object)children)[num3].GetValueOrDefault((UIElement child) => ArrayElementGenerator.IndexFromElement(child));
			bool flag;
			if (valueOrDefault != null && IndexInsideViewport(firstIndex, rows, columns, valueOrDefault))
			{
				flag = num2 >= 0;
			}
			else
			{
				num = num3;
				num2 = Math.Max(num2, num3);
				flag = num3 == 0;
			}
			if (flag)
			{
				int elementCount = 1 + num2 - num;
				RemoveChildRange(generator, children, num, elementCount);
				num = -1;
				num2 = -1;
			}
		}
	}

	private void RealizeElements(ArrayElementGenerator generator, UIElementCollection children, ArrayElementIndex start, int rows, int columns, Control owner)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (start.IsEmpty)
		{
			return;
		}
		int[] array = start.IndexData.ToArray();
		int num = array.Length - 1;
		int num2 = array.Length - 2;
		if (num2 < 0)
		{
			int num3 = (((int)Orientation == 1) ? columns : rows);
			array[num] += num3 - 1;
		}
		else
		{
			array[num2] += rows - 1;
			array[num] += columns - 1;
		}
		int num4 = 0;
		ArrayElementIndex end = new ArrayElementIndex(array);
		foreach (ArrayElementIndex item in start.EnumerateIndexBlockInternal(end))
		{
			FrameworkElement val = generator.Generate(item, out var isNewlyRealized);
			if (isNewlyRealized)
			{
				Binding val2 = owner.CreateBinding(Control.PaddingProperty);
				val.SetBinding(FrameworkElement.MarginProperty, val2);
				Binding val3 = owner.CreateBinding(Control.HorizontalContentAlignmentProperty);
				val.SetBinding(FrameworkElement.HorizontalAlignmentProperty, val3);
				Binding val4 = owner.CreateBinding(Control.VerticalContentAlignmentProperty);
				val.SetBinding(FrameworkElement.VerticalAlignmentProperty, val4);
				((PresentationFrameworkCollection<UIElement>)(object)children).Insert(num4, (UIElement)(object)val);
			}
			((UIElement)val).Measure(_internalCellSize);
			num4++;
		}
	}

	private static bool IndexInsideViewport(ArrayElementIndex firstIndex, int rows, int columns, ArrayElementIndex index)
	{
		ReadOnlyCollection<int> firstIndicies = firstIndex.IndexData;
		ReadOnlyCollection<int> indicies = index.IndexData;
		if (rows == 0 || columns == 0 || index.IsEmpty || firstIndicies.Count != indicies.Count)
		{
			return false;
		}
		return Enumerable.Range(0, indicies.Count).All((int dimension) => IsDimensionInViewport(firstIndicies, dimension, rows, columns, indicies));
	}

	private static bool IsDimensionInViewport(ReadOnlyCollection<int> firstIndicies, int dimension, int rows, int columns, ReadOnlyCollection<int> indicies)
	{
		int num = indicies[dimension];
		int num2 = firstIndicies[dimension];
		int num3 = indicies.Count - 2;
		if (dimension >= num3)
		{
			int num4;
			if (indicies.Count != 1)
			{
				num4 = ((dimension == num3) ? rows : columns);
			}
			else
			{
				num4 = Math.Max(rows, columns);
			}
			int num5 = num2 + num4;
			if (num >= num2)
			{
				return num < num5;
			}
			return false;
		}
		return num == num2;
	}

	private int CalculateRowCount(double height)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (ArrayRank == 1 && (int)Orientation == 1)
		{
			return 1;
		}
		if (VisibleRows != 0)
		{
			return VisibleRows;
		}
		return CalculateDimension(_internalCellSize.Height, height);
	}

	private int CalculateColumnCount(double width)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (ArrayRank == 1 && (int)Orientation == 0)
		{
			return 1;
		}
		if (VisibleColumns != 0)
		{
			return VisibleColumns;
		}
		return CalculateDimension(_internalCellSize.Width, width);
	}

	private static int CalculateDimension(double cellSize, double constraintSize)
	{
		if (double.IsInfinity(constraintSize))
		{
			return 1;
		}
		if (cellSize <= 0.0)
		{
			return 0;
		}
		int val = (int)Math.Floor(constraintSize / cellSize);
		return Math.Max(1, val);
	}

	private static void RemoveChildRange(ArrayElementGenerator generator, UIElementCollection children, int elementIndex, int elementCount)
	{
		IEnumerable<UIElement> enumerable = (from i in Enumerable.Range(elementIndex, elementCount)
			select ((PresentationFrameworkCollection<UIElement>)(object)children)[i]).WhereNotNull();
		foreach (UIElement child in enumerable)
		{
			((DependencyObject)(object)child).ClearBinding(FrameworkElement.MarginProperty);
			Action<ArrayElementGenerator> action = (ArrayElementGenerator g) =>
			{
				g.Remove(child);
			};
			generator.IfNotNull(action);
		}
		((IList)children).RemoveRange(elementIndex, elementCount);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ArrayPanel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected Obj, but got Unknown
		ActualRowsPropertyKey = DependencyProperty.Register("ActualRows", typeof(int), typeof(ArrayPanel), new PropertyMetadata((object)0));
		ActualRowsProperty = ActualRowsPropertyKey;
		ActualColumnsPropertyKey = DependencyProperty.Register("ActualColumns", typeof(int), typeof(ArrayPanel), new PropertyMetadata((object)0));
		ActualColumnsProperty = ActualColumnsPropertyKey;
		VisibleRowsProperty = DependencyProperty.Register("VisibleRows", typeof(int), typeof(ArrayPanel), new PropertyMetadata((object)0, (PropertyChangedCallback)VisibleRowsChangedShim));
		VisibleColumnsProperty = DependencyProperty.Register("VisibleColumns", typeof(int), typeof(ArrayPanel), new PropertyMetadata((object)0, (PropertyChangedCallback)VisibleColumnsChangedShim));
		ArrayRankProperty = DependencyProperty.Register("ArrayRank", typeof(int), typeof(ArrayPanel), new PropertyMetadata((object)0, (PropertyChangedCallback)ArrayRankChangedShim));
		FirstIndexProperty = DependencyProperty.Register("FirstIndex", typeof(ArrayElementIndex), typeof(ArrayPanel), new PropertyMetadata((object)new ArrayElementIndex(new int[1]), (PropertyChangedCallback)FirstIndexChangedShim));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(ArrayPanel), new PropertyMetadata((object)(Orientation)1, (PropertyChangedCallback)OrientationChangedShim));
		CellWidthProperty = DependencyProperty.Register("CellWidth", typeof(double), typeof(ArrayPanel), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)CellWidthChangedShim));
		CellHeightProperty = DependencyProperty.Register("CellHeight", typeof(double), typeof(ArrayPanel), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)CellHeightChangedShim));
	}

	private static void VisibleRowsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		((UIElement)arrayPanel).InvalidateMeasure();
	}

	private static void VisibleColumnsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		((UIElement)arrayPanel).InvalidateMeasure();
	}

	private static void ArrayRankChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		((UIElement)arrayPanel).InvalidateMeasure();
	}

	private static void FirstIndexChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		arrayPanel.OnFirstIndexChanged();
		((UIElement)arrayPanel).InvalidateMeasure();
	}

	private static void OrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		if (!arrayPanel._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Orientation>(newValue))
			{
				arrayPanel._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)arrayPanel).SetValue(OrientationProperty, e.OldValue);
				arrayPanel._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Orientation'.", newValue);
			}
			((UIElement)arrayPanel).InvalidateMeasure();
		}
	}

	private static void CellWidthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		((UIElement)arrayPanel).InvalidateMeasure();
	}

	private static void CellHeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayPanel arrayPanel = (ArrayPanel)(object)d;
		((UIElement)arrayPanel).InvalidateMeasure();
	}
}
