using System;
using System.ComponentModel;
using System.Windows.Media;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

[TypeConverter(typeof(EnumObjectConverter<RenderTargetOptionsSetting>))]
public abstract class RenderTargetOptionsSetting : EnumObject
{
	private sealed class FillRuleSetting : RenderTargetOptionsSetting
	{
		public static readonly FillRuleSetting Instance = new FillRuleSetting();

		public override string Name => "FillRule";

		public override object DefaultValue => (object)(FillRule)0;

		private FillRuleSetting()
		{
		}

		public override bool IsValid(object value)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			Color? val = value as Color?;
			if (val.HasValue)
			{
				return ((Enum)(object)val.Value).IsDefined();
			}
			return false;
		}
	}

	private sealed class BooleanSetting : RenderTargetOptionsSetting
	{
		public static readonly RenderTargetOptionsSetting IsClosedInstance = new BooleanSetting("IsClosed", defaultValue: false);

		public static readonly RenderTargetOptionsSetting EnableHitTestingInstance = new BooleanSetting("EnableHitTesting", defaultValue: true);

		private readonly string _name;

		private readonly bool _defaultValue;

		public override string Name => _name;

		public override object DefaultValue => _defaultValue;

		private BooleanSetting(string name, bool defaultValue)
		{
			_name = name;
			_defaultValue = defaultValue;
		}

		public override bool IsValid(object value)
		{
			return value is bool;
		}
	}

	private sealed class ZIndexSetting : RenderTargetOptionsSetting
	{
		public static readonly ZIndexSetting Instance = new ZIndexSetting();

		public override string Name => "ZIndex";

		public override object DefaultValue => 0;

		private ZIndexSetting()
		{
		}

		public override bool IsValid(object value)
		{
			return value is int;
		}
	}

	public static RenderTargetOptionsSetting FillRule => FillRuleSetting.Instance;

	public static RenderTargetOptionsSetting IsClosed => BooleanSetting.IsClosedInstance;

	public static RenderTargetOptionsSetting EnableHitTesting => BooleanSetting.EnableHitTestingInstance;

	public static RenderTargetOptionsSetting ZIndex => ZIndexSetting.Instance;

	public sealed override Type UnderlyingType => typeof(RenderTargetOptionsSetting);

	public abstract object DefaultValue { get; }

	public abstract bool IsValid(object value);

	private RenderTargetOptionsSetting()
	{
	}
}
