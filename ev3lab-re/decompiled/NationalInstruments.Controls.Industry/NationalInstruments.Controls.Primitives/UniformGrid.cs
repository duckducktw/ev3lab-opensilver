using System;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public class UniformGrid : Panel
{
	public static readonly DependencyProperty FirstColumnProperty = DependencyProperty.Register("FirstColumn", typeof(int), typeof(UniformGrid), new PropertyMetadata((object)0, (PropertyChangedCallback)OnIntegerDependencyPropertyChanged));

	public static readonly DependencyProperty ColumnsProperty = DependencyProperty.Register("Columns", typeof(int), typeof(UniformGrid), new PropertyMetadata((object)0, (PropertyChangedCallback)OnIntegerDependencyPropertyChanged));

	public static readonly DependencyProperty RowsProperty = DependencyProperty.Register("Rows", typeof(int), typeof(UniformGrid), new PropertyMetadata((object)0, (PropertyChangedCallback)OnIntegerDependencyPropertyChanged));

	private int ComputedRows { get; set; }

	private int ComputedColumns { get; set; }

	public int FirstColumn
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(FirstColumnProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FirstColumnProperty, (object)value);
		}
	}

	public int Columns
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ColumnsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColumnsProperty, (object)value);
		}
	}

	public int Rows
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(RowsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RowsProperty, (object)value);
		}
	}

	private static void OnIntegerDependencyPropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (!(e.NewValue is int) || (int)e.NewValue < 0)
		{
			o.SetValue(e.Property, e.OldValue);
		}
		else if (o is UniformGrid uniformGrid)
		{
			((UIElement)uniformGrid).InvalidateMeasure();
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		UpdateComputedValues();
		Size val = new Size(availableSize.Width / (double)ComputedColumns, availableSize.Height / (double)ComputedRows);
		double num = 0.0;
		double num2 = 0.0;
		int i = 0;
		for (int count = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count; i < count; i++)
		{
			UIElement val2 = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[i];
			val2.Measure(val);
			Size desiredSize = val2.DesiredSize;
			if (num < desiredSize.Width)
			{
				num = desiredSize.Width;
			}
			if (num2 < desiredSize.Height)
			{
				num2 = desiredSize.Height;
			}
		}
		return new Size(num * (double)ComputedColumns, num2 * (double)ComputedRows);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(0.0, 0.0, finalSize.Width / (double)ComputedColumns, finalSize.Height / (double)ComputedRows);
		double width = val.Width;
		double num = finalSize.Width - 1.0;
		val.X += val.Width * (double)FirstColumn;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Arrange(val);
			if ((int)item.Visibility != 1)
			{
				val.X += width;
				if (val.X >= num)
				{
					val.Y += val.Height;
					val.X = 0.0;
				}
			}
		}
		return finalSize;
	}

	private void UpdateComputedValues()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		ComputedColumns = Columns;
		ComputedRows = Rows;
		if (FirstColumn >= ComputedColumns)
		{
			FirstColumn = 0;
		}
		if (ComputedRows != 0 && ComputedColumns != 0)
		{
			return;
		}
		int num = 0;
		int i = 0;
		for (int count = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count; i < count; i++)
		{
			UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[i];
			if ((int)val.Visibility != 1)
			{
				num++;
			}
		}
		if (num == 0)
		{
			num = 1;
		}
		if (ComputedRows == 0)
		{
			if (ComputedColumns > 0)
			{
				ComputedRows = (num + FirstColumn + (ComputedColumns - 1)) / ComputedColumns;
				return;
			}
			ComputedRows = (int)Math.Sqrt(num);
			if (ComputedRows * ComputedRows < num)
			{
				ComputedRows++;
			}
			ComputedColumns = ComputedRows;
		}
		else if (ComputedColumns == 0)
		{
			ComputedColumns = (num + (ComputedRows - 1)) / ComputedRows;
		}
	}

	static UniformGrid()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
	}
}
