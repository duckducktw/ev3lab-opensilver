using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

internal class DefinitionSpec
{
	public double Extent { get; set; }

	public GridUnitType Unit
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

	public double MinExtent { get; set; }

	public double MaxExtent { get; set; }

	public DefinitionSpec(GridUnitType unit, double pixelExtent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Extent = pixelExtent;
		Unit = unit;
		MinExtent = 0.0;
		MaxExtent = double.PositiveInfinity;
	}

	public DefinitionSpec(ColumnDefinition cd)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Extent = cd.ActualWidth;
		GridLength width = cd.Width;
		Unit = width.GridUnitType;
		MinExtent = cd.MinWidth;
		MaxExtent = cd.MaxWidth;
	}

	public DefinitionSpec(RowDefinition rd)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Extent = rd.ActualHeight;
		GridLength height = rd.Height;
		Unit = height.GridUnitType;
		MinExtent = rd.MinHeight;
		MaxExtent = rd.MaxHeight;
	}
}
