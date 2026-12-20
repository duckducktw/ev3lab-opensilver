using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public sealed class DataRequirements
{
	internal static readonly DataRequirements Empty = new DataRequirements(DataCulling.None, DataDecimation.None, new DataDimension[0]);

	private readonly DataCulling _privateBackingFieldForProperty_Culling;

	private readonly DataDecimation _privateBackingFieldForProperty_Decimation;

	private readonly ReadOnlyCollection<DataDimension> _privateBackingFieldForProperty_Dimensions;

	public DataCulling Culling => _privateBackingFieldForProperty_Culling;

	public DataDecimation Decimation => _privateBackingFieldForProperty_Decimation;

	public ReadOnlyCollection<DataDimension> Dimensions => _privateBackingFieldForProperty_Dimensions;

	public DataRequirements(DataCulling culling, DataDecimation decimation, params DataDimension[] dimensions)
		: this(culling, decimation, dimensions.GuardParam("dimensions").NotNull().NoNullElements()
			.Value.ToArray().ToReadOnlyCollection())
	{
		for (int i = 0; i < dimensions.Length; i++)
		{
			DataDimension dataDimension = dimensions[i];
			if (dataDimension.Index < 0)
			{
				dataDimension.Index = i;
			}
		}
	}

	public override string ToString()
	{
		return "{0}: Culling={1}, Decimation={2}, Dimensions={3}".FormatWithCurrentCulture(GetType().Name, Culling, Decimation, Dimensions.Count);
	}

	private DataRequirements(DataCulling culling, DataDecimation decimation, ReadOnlyCollection<DataDimension> dimensions)
	{
		culling.GuardParam("culling").NotNull();
		decimation.GuardParam("decimation").NotNull();
		_privateBackingFieldForProperty_Culling = culling;
		_privateBackingFieldForProperty_Decimation = decimation;
		_privateBackingFieldForProperty_Dimensions = dimensions;
	}
}
