using System;
using System.ComponentModel;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<SpeedometerScaleType>))]
public abstract class SpeedometerScaleType : EnumObject
{
	private class MphScale : SpeedometerScaleType
	{
		private static readonly ScaleToScaleMap _mphToKphFactor = ScaleToScaleMap.CreateConstantFactor("1.609344");

		public override string Name => "Mph";

		protected override void UpdatePrimaryScale(PrimaryNumericScale primaryScale)
		{
		}

		protected override void UpdateDependentScale(DependentNumericScale dependentScale)
		{
			dependentScale.Map = _mphToKphFactor;
		}
	}

	private class KphScale : SpeedometerScaleType
	{
		private static readonly ScaleToScaleMap _kphToMphFactor = ScaleToScaleMap.CreateConstantFactor("0.621371192");

		public override string Name => "Kph";

		protected override void UpdatePrimaryScale(PrimaryNumericScale primaryScale)
		{
		}

		protected override void UpdateDependentScale(DependentNumericScale dependentScale)
		{
			dependentScale.Map = _kphToMphFactor;
		}
	}

	private static readonly MphScale _mphInstance = new MphScale();

	private static readonly KphScale _kphInstance = new KphScale();

	public static SpeedometerScaleType Mph => _mphInstance;

	public static SpeedometerScaleType Kph => _kphInstance;

	public sealed override Type UnderlyingType => typeof(SpeedometerScaleType);

	public void UpdateScales(Speedometer speedometer)
	{
		speedometer.GuardParam("speedometer").NotNull();
		PrimaryNumericScale scale = speedometer.Scale;
		if (scale != null && !scale.IsFrozen)
		{
			UpdatePrimaryScale(scale);
		}
		DependentNumericScale dependentScale = scale.DependentScale;
		if (dependentScale != null && !dependentScale.IsFrozen)
		{
			UpdateDependentScale(dependentScale);
		}
	}

	protected abstract void UpdatePrimaryScale(PrimaryNumericScale primaryScale);

	protected abstract void UpdateDependentScale(DependentNumericScale dependentScale);
}
