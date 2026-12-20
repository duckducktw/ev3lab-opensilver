using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.Controls.LabVIEW.Design;

[Export(typeof(IRegisterAdaptableControls))]
public class NumericAdaptableControlsRegistrar : IRegisterAdaptableControls
{
	private Dictionary<Type, string> _registry;

	private void GenerateRegistryIfNeeded()
	{
		if (_registry == null)
		{
			_registry = new Dictionary<Type, string>();
			_registry[typeof(DoubleTank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(SingleTank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(Int64Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(Int32Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(Int16Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(Int8Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(UInt64Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(UInt32Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(UInt16Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(UInt8Tank)] = "NationalInstruments.Controls.Tank";
			_registry[typeof(DoubleGlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(SingleGlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(Int64GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(Int32GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(Int16GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(Int8GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(UInt64GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(UInt32GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(UInt16GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(UInt8GlassTank)] = "NationalInstruments.Controls.GlassTank";
			_registry[typeof(DoubleSlider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(SingleSlider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(Int64Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(Int32Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(Int16Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(Int8Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(UInt64Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(UInt32Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(UInt16Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(UInt8Slider)] = "NationalInstruments.Controls.Slider";
			_registry[typeof(DoubleGauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(SingleGauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(Int64Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(Int32Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(Int16Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(Int8Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(UInt64Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(UInt32Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(UInt16Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(UInt8Gauge)] = "NationalInstruments.Controls.Gauge";
			_registry[typeof(DoubleKnob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(SingleKnob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(Int64Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(Int32Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(Int16Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(Int8Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(UInt64Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(UInt32Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(UInt16Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(UInt8Knob)] = "NationalInstruments.Controls.Knob";
			_registry[typeof(DoubleMeter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(SingleMeter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(Int64Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(Int32Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(Int16Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(Int8Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(UInt64Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(UInt32Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(UInt16Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(UInt8Meter)] = "NationalInstruments.Controls.Meter";
			_registry[typeof(DoubleQuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(SingleQuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(Int64QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(Int32QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(Int16QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(Int8QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(UInt64QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(UInt32QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(UInt16QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(UInt8QuarterGauge)] = "NationalInstruments.Controls.QuarterGauge";
			_registry[typeof(DoubleNumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(SingleNumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(Int64NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(Int32NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(Int16NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(Int8NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(UInt64NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(UInt32NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(UInt16NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(UInt8NumericTextBox)] = "NationalInstruments.Controls.NumericTextBox";
			_registry[typeof(Int64RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(Int32RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(Int16RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(Int8RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(UInt64RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(UInt32RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(UInt16RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(UInt8RadixNumericTextBox)] = "NationalInstruments.Controls.RadixNumericTextBox";
			_registry[typeof(Int64BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(Int32BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(Int16BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(Int8BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(UInt64BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(UInt32BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(UInt16BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
			_registry[typeof(UInt8BitSwitchNumeric)] = "NationalInstruments.Controls.Booleans.BitSwitchNumeric";
		}
	}

	public IEnumerable<KeyValuePair<Type, string>> GetRegistry()
	{
		GenerateRegistryIfNeeded();
		return _registry;
	}
}
