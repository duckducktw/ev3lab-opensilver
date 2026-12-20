using System;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal sealed class AnalogWaveformPropertyManager : ISerializable, ICloneable
{
	private const string ExtendedPropertiesKey = "ExtendedProperties";

	private const string TimingKey = "Timing";

	private const string ComplexScaleModeKey = "ComplexScaleMode";

	private const string ScaleModeKey = "ScaleMode";

	private const string ExtendedPropertiesChannelName = "NI_ChannelName";

	private const string ExtendedPropertiesUnitDescription = "NI_UnitDescription";

	private const string DefaultExtendedPropertiesChannelName = "";

	private const string DefaultExtendedPropertiesUnitDescription = "";

	private static readonly WaveformScaleMode DefaultWaveformScaleMode = WaveformScaleMode.None;

	private static readonly ComplexWaveformScaleMode DefaultComplexWaveformScaleMode = ComplexWaveformScaleMode.None;

	private ExtendedPropertyDictionary _extendedProperties;

	private WaveformTiming _timing;

	private ComplexWaveformScaleMode _complexScaleMode;

	private WaveformScaleMode _scaleMode;

	public WaveformScaleMode ScaleMode
	{
		get
		{
			return _scaleMode;
		}
		set
		{
			_scaleMode = value;
		}
	}

	public ComplexWaveformScaleMode ComplexScaleMode
	{
		get
		{
			return _complexScaleMode;
		}
		set
		{
			_complexScaleMode = value;
		}
	}

	public string ChannelName
	{
		get
		{
			return WaveformUtility.GetExtendedStringProperty(ExtendedProperties, "NI_ChannelName");
		}
		set
		{
			WaveformUtility.SetExtendedStringProperty(ExtendedProperties, "NI_ChannelName", value, "");
		}
	}

	public string UnitDescription
	{
		get
		{
			return WaveformUtility.GetExtendedStringProperty(ExtendedProperties, "NI_UnitDescription");
		}
		set
		{
			WaveformUtility.SetExtendedStringProperty(ExtendedProperties, "NI_UnitDescription", value, "");
		}
	}

	public WaveformTiming Timing
	{
		get
		{
			return _timing;
		}
		set
		{
			_timing = value;
		}
	}

	public ExtendedPropertyDictionary ExtendedProperties => _extendedProperties;

	public AnalogWaveformPropertyManager()
	{
		_extendedProperties = new ExtendedPropertyDictionary();
		_timing = WaveformTiming.Empty;
		_complexScaleMode = DefaultComplexWaveformScaleMode;
		_scaleMode = DefaultWaveformScaleMode;
		ExtendedProperties["NI_ChannelName"] = "";
		ExtendedProperties["NI_UnitDescription"] = "";
	}

	private AnalogWaveformPropertyManager(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_timing = (WaveformTiming)info.GetValue("Timing", typeof(WaveformTiming));
		_complexScaleMode = (ComplexWaveformScaleMode)info.GetValue("ComplexScaleMode", typeof(ComplexWaveformScaleMode));
		_extendedProperties = (ExtendedPropertyDictionary)info.GetValue("ExtendedProperties", typeof(ExtendedPropertyDictionary));
		_scaleMode = (WaveformScaleMode)info.GetValue("ScaleMode", typeof(WaveformScaleMode));
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	public AnalogWaveformPropertyManager Clone()
	{
		AnalogWaveformPropertyManager analogWaveformPropertyManager = new AnalogWaveformPropertyManager();
		analogWaveformPropertyManager._timing = _timing;
		analogWaveformPropertyManager._complexScaleMode = _complexScaleMode;
		analogWaveformPropertyManager._extendedProperties = _extendedProperties.Clone();
		analogWaveformPropertyManager._scaleMode = _scaleMode;
		return analogWaveformPropertyManager;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}
}
