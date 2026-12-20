using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ParameterGeometry : Content
{
	private double _width;

	private double _height;

	private Collection<TerminalGeometry> _terminalGeometries = new Collection<TerminalGeometry>();

	private static readonly ParameterGeometry _one = new ParameterGeometry("One", 32.0, 32.0, new TerminalGeometry[1]
	{
		new TerminalGeometry(0.0, 0.0, 32.0, 32.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _oneLeftOneRight = new ParameterGeometry("OneLeftOneRight", 28.0, 14.0, new TerminalGeometry[2]
	{
		new TerminalGeometry(14.0, 0.0, 14.0, 14.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _twoLeftOnRight = new ParameterGeometry("TwoLeftOnRight", 28.0, 28.0, new TerminalGeometry[3]
	{
		new TerminalGeometry(14.0, 0.0, 14.0, 28.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 14.0, 14.0, 14.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _three = new ParameterGeometry("Three", 32.0, 32.0, new TerminalGeometry[3]
	{
		new TerminalGeometry(0.0, 21.0, 32.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 32.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 32.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _threeLeftOneRight = new ParameterGeometry("ThreeLeftOneRight", 32.0, 32.0, new TerminalGeometry[4]
	{
		new TerminalGeometry(16.0, 0.0, 16.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _twoLeftTwoRight = new ParameterGeometry("TwoLeftTwoRight", 32.0, 32.0, new TerminalGeometry[4]
	{
		new TerminalGeometry(16.0, 16.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 16.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _four = new ParameterGeometry("Four", 32.0, 32.0, new TerminalGeometry[4]
	{
		new TerminalGeometry(0.0, 24.0, 32.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 32.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 32.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 32.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _threeLeftTwoRight = new ParameterGeometry("ThreeLeftTwoRight", 32.0, 32.0, new TerminalGeometry[5]
	{
		new TerminalGeometry(16.0, 16.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftOneRight = new ParameterGeometry("FourLeftOneRight", 32.0, 32.0, new TerminalGeometry[5]
	{
		new TerminalGeometry(16.0, 0.0, 16.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftTwoRight = new ParameterGeometry("FourLeftTwoRight", 32.0, 32.0, new TerminalGeometry[6]
	{
		new TerminalGeometry(16.0, 16.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _threeLeftThreeRight = new ParameterGeometry("ThreeLeftThreeRight", 32.0, 32.0, new TerminalGeometry[6]
	{
		new TerminalGeometry(16.0, 21.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftThreeRight = new ParameterGeometry("FourLeftThreeRight", 32.0, 32.0, new TerminalGeometry[7]
	{
		new TerminalGeometry(16.0, 21.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftFourRight = new ParameterGeometry("FourLeftFourRight", 32.0, 32.0, new TerminalGeometry[8]
	{
		new TerminalGeometry(16.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftOneMiddleFourRight = new ParameterGeometry("FourLeftOneMiddleFourRight", 32.0, 32.0, new TerminalGeometry[9]
	{
		new TerminalGeometry(16.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftTwoMiddleFourRight = new ParameterGeometry("FourLeftTwoMiddleFourRight", 32.0, 32.0, new TerminalGeometry[10]
	{
		new TerminalGeometry(16.0, 24.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftFourMiddleFourRight = new ParameterGeometry("FourLeftFourMiddleFourRight", 32.0, 32.0, new TerminalGeometry[12]
	{
		new TerminalGeometry(24.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fiveLeftOneRight = new ParameterGeometry("FiveLeftOneRight", 32.0, 32.0, new TerminalGeometry[6]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 32.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fiveLeftTwoRight = new ParameterGeometry("FiveLeftTwoRight", 32.0, 32.0, new TerminalGeometry[7]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 16.0, 16.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fiveLeftThreeRight = new ParameterGeometry("FiveLeftThreeRight", 32.0, 32.0, new TerminalGeometry[8]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 21.0, 16.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fiveLeftFourRight = new ParameterGeometry("FiveLeftFourRight", 32.0, 32.0, new TerminalGeometry[9]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 8.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 16.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 24.0, 16.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fiveLeftFiveRight = new ParameterGeometry("FiveLeftFiveRight", 32.0, 32.0, new TerminalGeometry[10]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 21.0, 8.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fiveLeftTwoMiddleFourRight = new ParameterGeometry("FiveLeftTwoMiddleFourRight", 32.0, 32.0, new TerminalGeometry[11]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 21.0, 8.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 24.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftTwoMiddleThreeRight = new ParameterGeometry("FourLeftTwoMiddleThreeRight", 32.0, 32.0, new TerminalGeometry[9]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 21.0, 16.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftOneMiddleOneRight = new ParameterGeometry("FourLeftOneMiddleOneRight", 32.0, 32.0, new TerminalGeometry[6]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 32.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftOneMiddleTwoRight = new ParameterGeometry("FourLeftOneMiddleTwoRight", 32.0, 32.0, new TerminalGeometry[7]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 16.0, 16.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftOneMiddleThreeRight = new ParameterGeometry("FourLeftOneMiddleThreeRight", 32.0, 32.0, new TerminalGeometry[8]
	{
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 11.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 21.0, 16.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftTwoLeftMiddleFourRight = new ParameterGeometry("FourLeftTwoLeftMiddleFourRight", 32.0, 32.0, new TerminalGeometry[10]
	{
		new TerminalGeometry(24.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _sixLeftOneRight = new ParameterGeometry("SixLeftOneRight", 32.0, 32.0, new TerminalGeometry[7]
	{
		new TerminalGeometry(16.0, 0.0, 16.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _sixLeftTwoRight = new ParameterGeometry("SixLeftTwoRight", 32.0, 32.0, new TerminalGeometry[8]
	{
		new TerminalGeometry(16.0, 16.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 16.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _sixLeftFiveRight = new ParameterGeometry("SixLeftFiveRight", 32.0, 32.0, new TerminalGeometry[11]
	{
		new TerminalGeometry(24.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 0.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 8.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 8.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 8.0, 8.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 8.0, 8.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _twoLeftOneMiddleOneRight = new ParameterGeometry("TwoLeftOneMiddleOneRight", 32.0, 32.0, new TerminalGeometry[4]
	{
		new TerminalGeometry(21.0, 0.0, 11.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(11.0, 0.0, 10.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 11.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 11.0, 16.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _threeLeftOneMiddleOneRight = new ParameterGeometry("ThreeLeftOneMiddleOneRight", 32.0, 32.0, new TerminalGeometry[5]
	{
		new TerminalGeometry(21.0, 0.0, 11.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(11.0, 0.0, 10.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 11.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 11.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 11.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _threeLeftOneMiddleTwoRight = new ParameterGeometry("ThreeLeftOneMiddleTwoRight", 32.0, 32.0, new TerminalGeometry[6]
	{
		new TerminalGeometry(21.0, 16.0, 11.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(21.0, 0.0, 11.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(11.0, 0.0, 10.0, 32.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 11.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 11.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 11.0, 11.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _fourLeftSixMiddleFourRight = new ParameterGeometry("FourLeftSixMiddleFourRight", 32.0, 32.0, new TerminalGeometry[16]
	{
		new TerminalGeometry(0.0, 0.0, 7.0, 7.0, 0.0, 0.0),
		new TerminalGeometry(7.0, 0.0, 6.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(13.0, 0.0, 6.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(19.0, 0.0, 6.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(25.0, 0.0, 7.0, 7.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 7.0, 7.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(25.0, 7.0, 7.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 13.0, 7.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(25.0, 13.0, 7.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 19.0, 7.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(25.0, 19.0, 7.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 25.0, 7.0, 7.0, 0.0, 0.0),
		new TerminalGeometry(7.0, 16.0, 6.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(13.0, 16.0, 6.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(19.0, 16.0, 6.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(25.0, 25.0, 7.0, 7.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _sixLeftEightMiddleSixRight = new ParameterGeometry("SixLeftEightMiddleSixRight", 32.0, 32.0, new TerminalGeometry[20]
	{
		new TerminalGeometry(0.0, 0.0, 6.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 6.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 11.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 21.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 26.0, 6.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(6.0, 0.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(6.0, 16.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(11.0, 0.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(11.0, 16.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(21.0, 0.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(21.0, 16.0, 5.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(26.0, 0.0, 6.0, 6.0, 0.0, 0.0),
		new TerminalGeometry(26.0, 6.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(26.0, 11.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(26.0, 16.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(26.0, 21.0, 6.0, 5.0, 0.0, 0.0),
		new TerminalGeometry(26.0, 26.0, 6.0, 6.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _eightLeftTenMiddleEightRight = new ParameterGeometry("EightLeftTenMiddleEightRight", 32.0, 32.0, new TerminalGeometry[28]
	{
		new TerminalGeometry(0.0, 0.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 4.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 8.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 12.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 16.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 20.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 24.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 28.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(4.0, 0.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(4.0, 16.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 0.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(8.0, 16.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(12.0, 0.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(12.0, 16.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 0.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 16.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(20.0, 0.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(20.0, 16.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 0.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(24.0, 16.0, 4.0, 16.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 0.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 4.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 8.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 12.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 16.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 20.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 24.0, 4.0, 4.0, 0.0, 0.0),
		new TerminalGeometry(28.0, 28.0, 4.0, 4.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _weirdFourLeftTwoRight = new ParameterGeometry("WeirdFourLeftTwoRight", 32.0, 32.0, new TerminalGeometry[6]
	{
		new TerminalGeometry(16.0, 0.0, 16.0, 23.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 12.0, 16.0, 11.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 2.0, 16.0, 10.0, 0.0, 0.0),
		new TerminalGeometry(16.0, 23.0, 16.0, 9.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 23.0, 16.0, 9.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 16.0, 2.0, 0.0, 0.0)
	});

	private static readonly ParameterGeometry _conversion = new ParameterGeometry("Conversion", 28.0, 14.0, new TerminalGeometry[2]
	{
		new TerminalGeometry(14.0, 0.0, 14.0, 14.0, 0.0, 0.0),
		new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.0)
	});

	public double Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	public double Height
	{
		get
		{
			return _height;
		}
		set
		{
			_height = value;
		}
	}

	public Collection<TerminalGeometry> TerminalGeometries => _terminalGeometries;

	public ParameterGeometry()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	public ParameterGeometry(string name, double width, double height, IEnumerable<TerminalGeometry> terminalGeometries)
	{
		Width = width;
		Height = height;
		foreach (TerminalGeometry terminalGeometry in terminalGeometries)
		{
			_terminalGeometries.Add(terminalGeometry);
		}
	}

	public ParameterGeometry Flip(Orientation orientation)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		TerminalGeometry[] array = new TerminalGeometry[TerminalGeometries.Count];
		for (int i = 0; i < TerminalGeometries.Count; i++)
		{
			TerminalGeometry terminalGeometry = TerminalGeometries[i];
			Rect bounds = terminalGeometry.Bounds;
			bounds.X -= Width / 2.0;
			bounds.Y -= Height / 2.0;
			Point p = new Point(bounds.X, bounds.Y);
			Point p2 = new Point(bounds.Right, bounds.Bottom);
			if ((int)orientation == 1)
			{
				p.X = 0.0 - p.X;
				p2.X = 0.0 - p2.X;
			}
			else
			{
				p.Y = 0.0 - p.Y;
				p2.Y = 0.0 - p2.Y;
			}
			p.X += Width / 2.0;
			p.Y += Height / 2.0;
			p2.X += Width / 2.0;
			p2.Y += Height / 2.0;
			ref TerminalGeometry reference = ref array[i];
			reference = new TerminalGeometry(NormalizeRect(p, p2), new Point(terminalGeometry.RelativeHotspotX, terminalGeometry.RelativeHotspotY));
		}
		return new ParameterGeometry(null, Width, Height, array);
	}

	public ParameterGeometry Rotate(float degrees)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		TerminalGeometry[] array = new TerminalGeometry[TerminalGeometries.Count];
		for (int i = 0; i < TerminalGeometries.Count; i++)
		{
			TerminalGeometry terminalGeometry = TerminalGeometries[i];
			Rect bounds = terminalGeometry.Bounds;
			bounds.X -= Width / 2.0;
			bounds.Y -= Height / 2.0;
			Point p = RotatePoint(new Point(bounds.X, bounds.Y), degrees);
			Point p2 = RotatePoint(new Point(bounds.Right, bounds.Bottom), degrees);
			p.X += Width / 2.0;
			p.Y += Height / 2.0;
			p2.X += Width / 2.0;
			p2.Y += Height / 2.0;
			ref TerminalGeometry reference = ref array[i];
			reference = new TerminalGeometry(NormalizeRect(p, p2), new Point(terminalGeometry.RelativeHotspotX, terminalGeometry.RelativeHotspotY));
		}
		return new ParameterGeometry(null, Width, Height, array);
	}

	public ParameterGeometry Direct(Direction[] directions)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		if (directions.Length != TerminalGeometries.Count)
		{
			throw new InvalidOperationException();
		}
		TerminalGeometry[] array = new TerminalGeometry[TerminalGeometries.Count];
		for (int i = 0; i < TerminalGeometries.Count; i++)
		{
			Point relativeHotspot = default;
			if (directions[i] == Direction.Input)
			{
				if (TerminalGeometries[i].Left == 0.0)
				{
					relativeHotspot.X = 0.0;
					relativeHotspot.Y = 0.5;
				}
				else if (TerminalGeometries[i].Top == 0.0)
				{
					relativeHotspot.X = 0.5;
					relativeHotspot.Y = 0.0;
				}
				else
				{
					relativeHotspot.X = 0.5;
					relativeHotspot.Y = 0.5;
				}
			}
			else if (directions[i] == Direction.Output)
			{
				if (TerminalGeometries[i].Left + TerminalGeometries[i].Width == Width)
				{
					relativeHotspot.X = 1.0;
					relativeHotspot.Y = 0.5;
				}
				else if (TerminalGeometries[i].Top + TerminalGeometries[i].Height == Height)
				{
					relativeHotspot.X = 0.5;
					relativeHotspot.Y = 1.0;
				}
				else
				{
					relativeHotspot.X = 0.5;
					relativeHotspot.Y = 0.5;
				}
			}
			ref TerminalGeometry reference = ref array[i];
			reference = new TerminalGeometry(TerminalGeometries[i].Bounds, relativeHotspot);
		}
		return new ParameterGeometry(null, Width, Height, array);
	}

	private static Point RotatePoint(Point p, double degrees)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		return new Point(Math.Round(p.X * Math.Cos(Math.PI * degrees / 180.0) - p.Y * Math.Sin(Math.PI * degrees / 180.0)), Math.Round(p.X * Math.Sin(Math.PI * degrees / 180.0) + p.Y * Math.Cos(Math.PI * degrees / 180.0)));
	}

	private static Rect NormalizeRect(Point p1, Point p2)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(p1.X, p2.X);
		double num2 = Math.Min(p1.Y, p2.Y);
		double num3 = Math.Max(p1.X, p2.X);
		double num4 = Math.Max(p1.Y, p2.Y);
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Builtin", Justification = "TODO")]
	public static ParameterGeometry GetBuiltin(string name)
	{
		return name switch
		{
			"One" => _one, 
			"OneLeftOneRight" => _oneLeftOneRight, 
			"TwoLeftOnRight" => _twoLeftOnRight, 
			"Three" => _three, 
			"ThreeLeftOneRight" => _threeLeftOneRight, 
			"TwoLeftTwoRight" => _twoLeftTwoRight, 
			"Four" => _four, 
			"ThreeLeftTwoRight" => _threeLeftTwoRight, 
			"FourLeftOneRight" => _fourLeftOneRight, 
			"FourLeftTwoRight" => _fourLeftTwoRight, 
			"ThreeLeftThreeRight" => _threeLeftThreeRight, 
			"FourLeftThreeRight" => _fourLeftThreeRight, 
			"FourLeftFourRight" => _fourLeftFourRight, 
			"FourLeftOneMiddleFourRight" => _fourLeftOneMiddleFourRight, 
			"FourLeftTwoMiddleFourRight" => _fourLeftTwoMiddleFourRight, 
			"FourLeftFourMiddleFourRight" => _fourLeftFourMiddleFourRight, 
			"FiveLeftOneRight" => _fiveLeftOneRight, 
			"FiveLeftTwoRight" => _fiveLeftTwoRight, 
			"FiveLeftThreeRight" => _fiveLeftThreeRight, 
			"FiveLeftFourRight" => _fiveLeftFourRight, 
			"FiveLeftFiveRight" => _fiveLeftFiveRight, 
			"FiveLeftTwoMiddleFourRight" => _fiveLeftTwoMiddleFourRight, 
			"FourLeftTwoMiddleThreeRight" => _fourLeftTwoMiddleThreeRight, 
			"FourLeftOneMiddleOneRight" => _fourLeftOneMiddleOneRight, 
			"FourLeftOneMiddleTwoRight" => _fourLeftOneMiddleTwoRight, 
			"FourLeftOneMiddleThreeRight" => _fourLeftOneMiddleThreeRight, 
			"FourLeftTwoLeftMiddleFourRight" => _fourLeftTwoLeftMiddleFourRight, 
			"SixLeftOneRight" => _sixLeftOneRight, 
			"SixLeftTwoRight" => _sixLeftTwoRight, 
			"SixLeftFiveRight" => _sixLeftFiveRight, 
			"TwoLeftOneMiddleOneRight" => _twoLeftOneMiddleOneRight, 
			"ThreeLeftOneMiddleOneRight" => _threeLeftOneMiddleOneRight, 
			"ThreeLeftOneMiddleTwoRight" => _threeLeftOneMiddleTwoRight, 
			"FourLeftSixMiddleFourRight" => _fourLeftSixMiddleFourRight, 
			"SixLeftEightMiddleSixRight" => _sixLeftEightMiddleSixRight, 
			"EightLeftTenMiddleEightRight" => _eightLeftTenMiddleEightRight, 
			"WeirdFourLeftTwoRight" => _weirdFourLeftTwoRight, 
			"Conversion" => _conversion, 
			_ => null, 
		};
	}
}
