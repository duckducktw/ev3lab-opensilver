using System;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class DigitalStateUtility
{
	private static readonly bool[,] StateTestTable = new bool[8, 8]
	{
		{ true, false, false, true, false, true, false, true },
		{ false, true, false, false, true, true, false, true },
		{ false, false, true, false, false, true, true, false },
		{ true, false, false, true, false, true, false, false },
		{ false, true, false, false, true, true, false, false },
		{ true, true, true, true, true, true, true, true },
		{ false, false, true, false, false, true, true, false },
		{ true, true, false, false, false, true, false, true }
	};

	private DigitalStateUtility()
	{
	}

	public static bool Test(DigitalState state1, DigitalState state2)
	{
		if (!Enum.IsDefined(typeof(DigitalState), state1))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("state1", (int)state1, typeof(DigitalState));
		}
		if (!Enum.IsDefined(typeof(DigitalState), state2))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("state2", (int)state2, typeof(DigitalState));
		}
		return !StateTestTable[(uint)state1, (uint)state2];
	}

	public static char ToChar(DigitalState state)
	{
		if (!Enum.IsDefined(typeof(DigitalState), state))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("state", (int)state, typeof(DigitalState));
		}
		char result = '0';
		switch (state)
		{
		case DigitalState.ForceDown:
			result = '0';
			break;
		case DigitalState.ForceUp:
			result = '1';
			break;
		case DigitalState.CompareLow:
			result = 'L';
			break;
		case DigitalState.CompareHigh:
			result = 'H';
			break;
		case DigitalState.ForceOff:
			result = 'Z';
			break;
		case DigitalState.CompareUnknown:
			result = 'X';
			break;
		case DigitalState.CompareOff:
			result = 'T';
			break;
		case DigitalState.CompareValid:
			result = 'V';
			break;
		}
		return result;
	}
}
