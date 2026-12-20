using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

public class ParamInfo
{
	public PortType PortType => BlockCollectionModel.GetPortTypeFromDirectives(CompilerDirectives);

	public bool IsPort => PortType != PortType.None;

	public string Name { get; set; }

	public string DisplayName { get; set; }

	public string LinkOverride { get; set; }

	public string Description { get; set; }

	public ParamVisibilityType Visibility { get; set; }

	public string ConfigurationPath { get; set; }

	public string IdentificationPath { get; set; }

	public string ValueDisplayPath { get; set; }

	public string DataType { get; set; }

	public IDataType ParsedDataType { get; set; }

	public string DefaultValue { get; set; }

	public TerminalDirection Direction { get; set; }

	public Direction SourceModelDirection { get; set; }

	public TerminalConfigurationType ConfigurationType { get; set; }

	public IEnumerable<X3TerminalCompilerDirective> CompilerDirectives { get; set; }

	public Dictionary<string, string> Attributes { get; set; }

	public bool ModeCanSpecifyProperties { get; set; }

	public int MaxInputLength { get; set; }

	public bool SpecialTerminalIsBrickFileName { get; set; }

	public string MinValue { get; set; }

	public string MaxValue { get; set; }

	public ParamInfo(string name, string displayName, string linkOverride, string description, string visibility, string identificationPath, string configurationPath, string valueDisplayPath, string dataType, string defaultValue, string minValue, string maxValue, string direction, string configurationType, string maxInputLength, string specialTerminalIsBrickFileName, IEnumerable<X3TerminalCompilerDirective> compilerDirectives, Dictionary<string, string> attributes, bool modeCanSpecifyProperties, bool sanityCheckParameter)
	{
		Name = name;
		DisplayName = displayName;
		LinkOverride = linkOverride;
		Description = description;
		IdentificationPath = identificationPath;
		ValueDisplayPath = valueDisplayPath;
		ConfigurationPath = configurationPath;
		CompilerDirectives = compilerDirectives;
		ModeCanSpecifyProperties = modeCanSpecifyProperties;
		MaxValue = maxValue;
		MinValue = minValue;
		if (Enum.TryParse<ParamVisibilityType>(visibility, out var result))
		{
			Visibility = result;
		}
		else if (IsPort)
		{
			Visibility = ParamVisibilityType.Special;
		}
		else
		{
			Visibility = ParamVisibilityType.Visible;
		}
		if (int.TryParse(maxInputLength, out var result2))
		{
			MaxInputLength = result2;
		}
		else
		{
			MaxInputLength = -1;
		}
		if (bool.TryParse(specialTerminalIsBrickFileName, out var result3))
		{
			SpecialTerminalIsBrickFileName = result3;
		}
		else
		{
			SpecialTerminalIsBrickFileName = false;
		}
		ApplyDataType(dataType);
		DefaultValue = defaultValue;
		Attributes = attributes;
		ApplyDirection(direction);
		if (configurationType != null)
		{
			if (!Enum.TryParse<TerminalConfigurationType>(configurationType, out var result4))
			{
				throw new ArgumentException("configuration type is not a valid enum value");
			}
			ConfigurationType = result4;
		}
		if (sanityCheckParameter)
		{
			SanityCheck();
		}
	}

	private void ApplyDirection(string direction)
	{
		if (direction != null)
		{
			Direction = ParseDirection(direction);
		}
		switch (Direction)
		{
		case TerminalDirection.Input:
			SourceModelDirection = NationalInstruments.SourceModel.Modeling.Direction.Input;
			break;
		case TerminalDirection.Output:
			SourceModelDirection = NationalInstruments.SourceModel.Modeling.Direction.Output;
			break;
		default:
			SourceModelDirection = NationalInstruments.SourceModel.Modeling.Direction.Unknown;
			break;
		}
	}

	private void ApplyDataType(string dataType)
	{
		if (IsPort)
		{
			if (dataType != null)
			{
				throw new ArgumentException("DataType attribute should not be specified for a port - Single is implied");
			}
			DataType = "Single";
		}
		else
		{
			DataType = dataType;
		}
		IDataType dataType2 = null;
		BlockCollectionParserCore.TryParseDataType(DataType, out dataType2);
		ParsedDataType = dataType2;
	}

	private TerminalDirection ParseDirection(string direction)
	{
		if (Enum.TryParse<TerminalDirection>(direction, out var result))
		{
			return result;
		}
		throw new ArgumentException("direction is not a valid enum value");
	}

	public bool TrySanityCheck()
	{
		try
		{
			SanityCheck();
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}

	private void SanityCheck()
	{
		if (ModeCanSpecifyProperties)
		{
			return;
		}
		if (ParsedDataType == null)
		{
			throw new ArgumentException("Unrecognized dataType " + DataType);
		}
		if (Direction == TerminalDirection.Input)
		{
			if (DefaultValue == null || DataType == null)
			{
				throw new ArgumentException("null default value or DataType on input terminal");
			}
			object result;
			if (IsPort)
			{
				if (!ParsedDataType.Equals(BuiltinDataType.FromType(typeof(float))))
				{
					throw new ArgumentException("Port parameters must always be Single type.");
				}
			}
			else if (!X3Serialization.TryParse(DefaultValue, ParsedDataType, out result))
			{
				throw new ArgumentException("Can't parse default value on input terminal");
			}
		}
		else
		{
			if (Direction != TerminalDirection.Output)
			{
				throw new ArgumentException("UnknownDirection?");
			}
			if (DefaultValue != null)
			{
				throw new ArgumentException("non-null default value on output terminal??");
			}
		}
	}

	public ParamInfo CloneForMode(string defaultValue, string dataType, string compilerDirectives, string direction, string identification, string configuration)
	{
		try
		{
			ParamInfo paramInfo = (ParamInfo)MemberwiseClone();
			paramInfo.ModeCanSpecifyProperties = false;
			if (defaultValue != null)
			{
				paramInfo.DefaultValue = defaultValue;
			}
			if (dataType != null)
			{
				paramInfo.ApplyDataType(dataType);
			}
			if (compilerDirectives != null)
			{
				paramInfo.CompilerDirectives = BlockCollectionParserCore.ParseCompilerDirectives(compilerDirectives);
			}
			if (direction != null)
			{
				paramInfo.ApplyDirection(direction);
			}
			if (identification != null)
			{
				paramInfo.IdentificationPath = identification;
			}
			if (configuration != null)
			{
				paramInfo.ConfigurationPath = configuration;
			}
			paramInfo.SanityCheck();
			return paramInfo;
		}
		catch (ArgumentException)
		{
			X3Log.DebugLog.Assert(condition: false, " Failure cloning Parameter");
			return null;
		}
	}
}
