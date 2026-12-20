using System;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableMethodTerminal : NodeTerminal
{
	public const string SpecialWiredOptionConfiguredValue = "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF";

	private string _configuredValue;

	public ConfigurableMethodCall ConfigurableMethodCall => Node as ConfigurableMethodCall;

	public bool HasDirectiveToHide
	{
		get
		{
			if (ConfigurableMethodCall != null)
			{
				return ConfigurableMethodCall.BlockInfoForDFIR.TerminalHasDirectiveToHide(Name);
			}
			return false;
		}
	}

	public string ConfiguredValue
	{
		get
		{
			return _configuredValue;
		}
		set
		{
			if (!(_configuredValue != value))
			{
				return;
			}
			if (_configuredValue != null && _configuredValue.Equals("Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF") && ConnectedWireTerminal != null)
			{
				Wire wire = ConnectedWireTerminal.Wire;
				ConnectedWireTerminal.Delete();
				if (wire != null)
				{
					RemoveDanglingWireEnds(wire);
				}
			}
			string configuredValue = _configuredValue;
			_configuredValue = value;
			TransactionRecruiter.EnlistPropertyItem(this, "ConfiguredValue", configuredValue, _configuredValue, (string t, TransactionItemCallbackReason _) =>
			{
				_configuredValue = t;
			}, TransactionHints.Semantic | TransactionHints.Visual);
			TransactionRecruiter.EnlistPropertyChanged(this, "InMemoryConfiguredValue");
		}
	}

	public object InMemoryConfiguredValue
	{
		get
		{
			if (ConfiguredValue == null)
			{
				return null;
			}
			if (ConfiguredValue.Equals("Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF"))
			{
				return WiredValue.Singleton;
			}
			return X3Serialization.Parse(ConfiguredValue, DataType);
		}
		set
		{
			if (value == WiredValue.Singleton)
			{
				ConfiguredValue = "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF";
				return;
			}
			if (value != null && value.GetDataType() != DataType)
			{
				throw new InvalidOperationException("Wrong DataType for setting InMemoryConfiguredValue");
			}
			ConfiguredValue = X3Serialization.NullSafeSerialize(value);
		}
	}

	public string InMemoryStringConfiguredValue
	{
		get
		{
			if (DataType != BuiltinDataType.String)
			{
				throw new InvalidOperationException("Can only be called on ConfigurableMethodTerminals that are string datatype");
			}
			return (string)InMemoryConfiguredValue;
		}
	}

	public ConfigurableMethodTerminal()
	{
	}

	public ConfigurableMethodTerminal(Direction direction, IDataType dataType, string name, TerminalGeometry geometry)
		: base(direction, dataType, name, geometry)
	{
	}

	public ConfigurableMethodTerminal(Direction direction, IDataType dataType, string identifier, string name, TerminalGeometry geometry)
		: base(direction, dataType, identifier, name, geometry)
	{
	}

	public ConfigurableMethodTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotPoint)
		: base(direction, dataType, identifier, name, bounds, hotPoint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
	}

	public bool HasDirective(X3TerminalCompilerDirective directive)
	{
		if (ConfigurableMethodCall != null)
		{
			return ConfigurableMethodCall.BlockInfoForDFIR.TerminalHasDirective(Name, directive);
		}
		return false;
	}

	public static bool RemoveDanglingWireEnds(Wire wire)
	{
		if (wire.ConnectedWireables.Count() <= 1 || !wire.Terminals.Where((Terminal t) => t.Direction != Direction.Output).Any())
		{
			wire.Delete();
			return true;
		}
		wire.GetWiringBehavior().SimplifyWire(wire, null, WireOverlapHandling.Collapse, WireDanglingEndHandling.Clip);
		return false;
	}

	public override bool IsEquivalentForUpdateTerminals(Terminal other)
	{
		return base.IsEquivalentForUpdateTerminals(other);
	}

	public override void CopyOtherIntoThisForUpdateTerminals(Terminal other)
	{
		base.CopyOtherIntoThisForUpdateTerminals(other);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableMethodTerminal(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}
}
