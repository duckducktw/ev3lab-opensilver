using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Behavior;
using NationalInstruments.X3.Model.Wiring;

namespace NationalInstruments.X3.Model.Block;

[Export]
public class ImportOnBrickProgramHelper
{
	private enum BlockID
	{
		None,
		None2,
		Start,
		Loop,
		Empty,
		Move,
		LargeMotor,
		MediumMotor,
		Sound,
		Display,
		BrickLights,
		Touch,
		Light,
		Color,
		Remote,
		Proximity,
		Temperature,
		Ultrasonic,
		Gyro,
		Rotations,
		BrickButton,
		Time
	}

	private const int HeaderLength = 268;

	private const int AllBlocksLength = 162;

	private const int BlockLength = 9;

	private const int BlockIDPos = 1;

	private const int ParameterPos = 4;

	private int _regularBlocksStartPosition = 5;

	private int _waitForBlocksStartPosition = 11;

	private static Dictionary<int, string[][]> _brickToX3Mapping;

	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	[Import]
	public X3ScriptingSupport X3ScriptingSupport { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	private void SetUpMapping()
	{
		if (_brickToX3Mapping == null)
		{
			_brickToX3Mapping = new Dictionary<int, string[][]>();
			string[][] value = new string[1][] { new string[1] { "StartBlock" } };
			_brickToX3Mapping.Add(2, value);
			string[][] value2 = new string[8][]
			{
				new string[2] { "LoopCondition", "Count" },
				new string[3] { "terminal", "Iterations To Run", "1" },
				new string[3] { "terminal", "Iterations To Run", "2" },
				new string[3] { "terminal", "Iterations To Run", "3" },
				new string[3] { "terminal", "Iterations To Run", "4" },
				new string[3] { "terminal", "Iterations To Run", "5" },
				new string[3] { "terminal", "Iterations To Run", "10" },
				new string[2] { "mode", "Unlimited" }
			};
			_brickToX3Mapping.Add(3, value2);
			string[][] value3 = new string[10][]
			{
				new string[2] { "Move", "Unlimited" },
				new string[2] { "mode", "Stop" },
				new string[8] { "terminal", "Speed", "50", "single", "terminal", "Steering", "-100", "single" },
				new string[8] { "terminal", "Speed", "-50", "single", "terminal", "Steering", "45", "single" },
				new string[8] { "terminal", "Speed", "50", "single", "terminal", "Steering", "-45", "single" },
				new string[8] { "terminal", "Speed", "70", "single", "terminal", "Steering", "0", "single" },
				new string[8] { "terminal", "Speed", "50", "single", "terminal", "Steering", "45", "single" },
				new string[8] { "terminal", "Speed", "-50", "single", "terminal", "Steering", "-45", "single" },
				new string[8] { "terminal", "Speed", "50", "single", "terminal", "Steering", "100", "single" },
				new string[8] { "terminal", "Speed", "-70", "single", "terminal", "Steering", "0", "single" }
			};
			_brickToX3Mapping.Add(5, value3);
			string[][] value4 = new string[10][]
			{
				new string[2] { "Motor", "Unlimited" },
				new string[7] { "terminal", "Speed", "-100", "single", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "-75", "single", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "-50", "single", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "-25", "single", "port", "MotorPort", "D" },
				new string[5] { "mode", "Stop", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "25", "single", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "50", "single", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "75", "single", "port", "MotorPort", "D" },
				new string[7] { "terminal", "Speed", "100", "single", "port", "MotorPort", "D" }
			};
			_brickToX3Mapping.Add(6, value4);
			string[][] value5 = new string[10][]
			{
				new string[2] { "MediumMotor", "Unlimited" },
				new string[4] { "terminal", "Speed", "-100", "single" },
				new string[4] { "terminal", "Speed", "-75", "single" },
				new string[4] { "terminal", "Speed", "-50", "single" },
				new string[4] { "terminal", "Speed", "-25", "single" },
				new string[2] { "mode", "Stop" },
				new string[4] { "terminal", "Speed", "25", "single" },
				new string[4] { "terminal", "Speed", "50", "single" },
				new string[4] { "terminal", "Speed", "75", "single" },
				new string[4] { "terminal", "Speed", "100", "single" }
			};
			_brickToX3Mapping.Add(7, value5);
			string[][] value6 = new string[14][]
			{
				new string[2] { "Sound", "File" },
				new string[2] { "mode", "Stop" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Communication/Go.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Communication/Goodbye.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Expressions/Fanfare.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Information/Error alarm.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Information/Start.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Information/Stop.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Information/Object.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Expressions/Ouch.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Mechanical/Blip 3.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Movements/Servo 4.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Mechanical/Airbrake.rsf", "string" },
				new string[8] { "terminal", "Play Type", "1", "uint16", "terminal", "Name", "Mechanical/Laser.rsf", "string" }
			};
			_brickToX3Mapping.Add(8, value6);
			string[][] value7 = new string[14][]
			{
				new string[2] { "Display", "File" },
				new string[1] { string.Empty },
				new string[4] { "terminal", "Filename", "Eyes/Neutral.rgf", "string" },
				new string[4] { "terminal", "Filename", "Eyes/Pinch right.rgf", "string" },
				new string[4] { "terminal", "Filename", "Eyes/Awake.rgf", "string" },
				new string[4] { "terminal", "Filename", "Eyes/Hurt.rgf", "string" },
				new string[4] { "terminal", "Filename", "Information/Accept.rgf", "string" },
				new string[4] { "terminal", "Filename", "Information/Decline.rgf", "string" },
				new string[4] { "terminal", "Filename", "Information/Question mark.rgf", "string" },
				new string[4] { "terminal", "Filename", "Information/Warning.rgf", "string" },
				new string[4] { "terminal", "Filename", "Information/Stop 1.rgf", "string" },
				new string[4] { "terminal", "Filename", "Objects/Pirate.rgf", "string" },
				new string[4] { "terminal", "Filename", "Objects/Boom.rgf", "string" },
				new string[4] { "terminal", "Filename", "LEGO/EV3 icon.rgf", "string" }
			};
			_brickToX3Mapping.Add(9, value7);
			string[][] value8 = new string[8][]
			{
				new string[2] { "LED", "On" },
				new string[2] { "mode", "Off" },
				new string[8] { "terminal", "Color", "0", "int32", "terminal", "Pulse", "False", "boolean" },
				new string[8] { "terminal", "Color", "1", "int32", "terminal", "Pulse", "False", "boolean" },
				new string[8] { "terminal", "Color", "2", "int32", "terminal", "Pulse", "False", "boolean" },
				new string[4] { "terminal", "Color", "0", "int32" },
				new string[4] { "terminal", "Color", "1", "int32" },
				new string[4] { "terminal", "Color", "2", "int32" }
			};
			_brickToX3Mapping.Add(10, value8);
			string[][] value9 = new string[4][]
			{
				new string[2] { "TouchSensor", "Compare" },
				new string[4] { "terminal", "Pressed, Released or Bumped", "1", "single" },
				new string[4] { "terminal", "Pressed, Released or Bumped", "0", "single" },
				new string[4] { "terminal", "Pressed, Released or Bumped", "2", "single" }
			};
			_brickToX3Mapping.Add(11, value9);
			string[][] value10 = new string[17][]
			{
				new string[2] { "ColorSensor", "CompareReflectedLight" },
				new string[4] { "terminal", "Threshold", "5", "single" },
				new string[4] { "terminal", "Threshold", "10", "single" },
				new string[4] { "terminal", "Threshold", "25", "single" },
				new string[4] { "terminal", "Threshold", "35", "single" },
				new string[4] { "terminal", "Threshold", "50", "single" },
				new string[4] { "terminal", "Threshold", "65", "single" },
				new string[4] { "terminal", "Threshold", "75", "single" },
				new string[4] { "terminal", "Threshold", "90", "single" },
				new string[4] { "terminal", "Threshold", "100", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "10", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "25", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "35", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "50", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "65", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "75", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "90", "single" }
			};
			_brickToX3Mapping.Add(12, value10);
			string[][] value11 = new string[9][]
			{
				new string[2] { "ColorSensor", "CompareColor" },
				new string[4] { "terminal", "Set of colors", "0", "singleArray" },
				new string[4] { "terminal", "Set of colors", "1", "singleArray" },
				new string[4] { "terminal", "Set of colors", "2", "singleArray" },
				new string[4] { "terminal", "Set of colors", "3", "singleArray" },
				new string[4] { "terminal", "Set of colors", "4", "singleArray" },
				new string[4] { "terminal", "Set of colors", "5", "singleArray" },
				new string[4] { "terminal", "Set of colors", "6", "singleArray" },
				new string[4] { "terminal", "Set of colors", "7", "singleArray" }
			};
			_brickToX3Mapping.Add(13, value11);
			string[][] value12 = new string[7][]
			{
				new string[2] { "InfraredSensor", "CompareRemote" },
				new string[4] { "terminal", "Set of remote button IDs", "0", "singleArray" },
				new string[4] { "terminal", "Set of remote button IDs", "1", "singleArray" },
				new string[4] { "terminal", "Set of remote button IDs", "2", "singleArray" },
				new string[4] { "terminal", "Set of remote button IDs", "3", "singleArray" },
				new string[4] { "terminal", "Set of remote button IDs", "4", "singleArray" },
				new string[4] { "terminal", "Set of remote button IDs", "9", "singleArray" }
			};
			_brickToX3Mapping.Add(14, value12);
			string[][] value13 = new string[9][]
			{
				new string[2] { "InfraredSensor", "CompareProximity" },
				new string[4] { "terminal", "Threshold", "5", "single" },
				new string[4] { "terminal", "Threshold", "25", "single" },
				new string[4] { "terminal", "Threshold", "50", "single" },
				new string[4] { "terminal", "Threshold", "75", "single" },
				new string[4] { "terminal", "Threshold", "100", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "25", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "50", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "75", "single" }
			};
			_brickToX3Mapping.Add(15, value13);
			string[][] value14 = new string[17][]
			{
				new string[2] { "TemperatureSensor", "CompareCelsius" },
				new string[4] { "terminal", "ThresholdC", "-10", "single" },
				new string[4] { "terminal", "ThresholdC", "0", "single" },
				new string[4] { "terminal", "ThresholdC", "20", "single" },
				new string[4] { "terminal", "ThresholdC", "40", "single" },
				new string[4] { "terminal", "ThresholdC", "60", "single" },
				new string[4] { "terminal", "ThresholdC", "80", "single" },
				new string[4] { "terminal", "ThresholdC", "90", "single" },
				new string[4] { "terminal", "ThresholdC", "100", "single" },
				new string[4] { "terminal", "ThresholdC", "110", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "0", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "20", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "40", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "60", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "80", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "90", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdC", "100", "single" }
			};
			_brickToX3Mapping.Add(16, value14);
			string[][] value15 = new string[17][]
			{
				new string[2] { "UltrasonicSensor", "CompareCentimeters" },
				new string[4] { "terminal", "Threshold", "5", "single" },
				new string[4] { "terminal", "Threshold", "30", "single" },
				new string[4] { "terminal", "Threshold", "60", "single" },
				new string[4] { "terminal", "Threshold", "90", "single" },
				new string[4] { "terminal", "Threshold", "120", "single" },
				new string[4] { "terminal", "Threshold", "150", "single" },
				new string[4] { "terminal", "Threshold", "180", "single" },
				new string[4] { "terminal", "Threshold", "210", "single" },
				new string[4] { "terminal", "Threshold", "240", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "30", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "60", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "90", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "120", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "150", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "180", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "210", "single" }
			};
			_brickToX3Mapping.Add(17, value15);
			string[][] value16 = new string[13][]
			{
				new string[2] { "Gyro", "CompareAngle" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "Threshold", "-360", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "Threshold", "-270", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "Threshold", "-180", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "Threshold", "-90", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "Threshold", "-45", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "Threshold", "-10", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "10", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "45", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "90", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "180", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "270", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "Threshold", "360", "single" }
			};
			_brickToX3Mapping.Add(18, value16);
			string[][] value17 = new string[13][]
			{
				new string[2] { "RotationSensor", "CompareDegrees" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "ThresholdDegrees", "-360", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "ThresholdDegrees", "-270", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "ThresholdDegrees", "-180", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "ThresholdDegrees", "-90", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "ThresholdDegrees", "-45", "single" },
				new string[8] { "terminal", "Comparison", "5", "int32", "terminal", "ThresholdDegrees", "-10", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdDegrees", "10", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdDegrees", "45", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdDegrees", "90", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdDegrees", "180", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdDegrees", "270", "single" },
				new string[8] { "terminal", "Comparison", "3", "int32", "terminal", "ThresholdDegrees", "360", "single" }
			};
			_brickToX3Mapping.Add(19, value17);
			string[][] value18 = new string[6][]
			{
				new string[2] { "BrickButton", "Compare" },
				new string[4] { "terminal", "Buttons", "2", "singleArray" },
				new string[4] { "terminal", "Buttons", "4", "singleArray" },
				new string[4] { "terminal", "Buttons", "5", "singleArray" },
				new string[4] { "terminal", "Buttons", "1", "singleArray" },
				new string[4] { "terminal", "Buttons", "3", "singleArray" }
			};
			_brickToX3Mapping.Add(20, value18);
			string[][] value19 = new string[9][]
			{
				new string[2] { "Wait", "Timer" },
				new string[4] { "terminal", "How Long", "0.25", "single" },
				new string[4] { "terminal", "How Long", "0.5", "single" },
				new string[4] { "terminal", "How Long", "1", "single" },
				new string[4] { "terminal", "How Long", "2", "single" },
				new string[4] { "terminal", "How Long", "5", "single" },
				new string[4] { "terminal", "How Long", "10", "single" },
				new string[4] { "terminal", "How Long", "20", "single" },
				new string[4] { "terminal", "How Long", "60", "single" }
			};
			_brickToX3Mapping.Add(21, value19);
		}
	}

	public void ImportOnBrickProgram(Stream s, BlockDiagram diagram)
	{
		SetUpMapping();
		using IActiveTransaction activeTransaction = diagram.TransactionManager.BeginTransaction("Import On Brick Program", TransactionPurpose.NonUser);
		diagram.Children.Clear();
		s.Seek(268L, SeekOrigin.Begin);
		byte[] array = new byte[162];
		int num = s.Read(array, 0, 162);
		if (num != 162 || !IsValidFile(array))
		{
			MessageDialog.ShowError(MessagesWarningsErrors.OnBrickInvalidFile);
			activeTransaction.Cancel();
			return;
		}
		BlockDefinition blockDefinition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.ReferenceSubType == ReferenceSubType.StartBlock).First();
		ConfigurableMethodCall configurableMethodCall = X3ScriptingSupport.ScriptBlock(blockDefinition, diagram);
		int num2 = -1;
		for (int num3 = 0; num3 < 162; num3 += 9)
		{
			if (array[num3 + 1] == 3)
			{
				num2 = num3 + 4;
				break;
			}
		}
		ConfigurableWhileLoop configurableWhileLoop = SetUpLoopBlock(array[num2], diagram);
		diagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableWhileLoop.SequenceInTerminal);
		NestedDiagram nestedDiagram = configurableWhileLoop.NestedDiagram;
		NodeTerminal sequenceOutTerminal = configurableWhileLoop.BuiltInMethodLoopIndex.SequenceOutTerminal;
		string text = Client.AbsolutizePath(Pseudopaths.BrickResourcesDirectory);
		for (int num4 = 0; num4 < 162; num4 += 9)
		{
			int num5 = array[num4 + 1];
			if (num5 < _regularBlocksStartPosition)
			{
				continue;
			}
			string[] array2 = _brickToX3Mapping[num5][0];
			string polyGroupName = array2[0];
			string mode = array2[1];
			string[] array3 = _brickToX3Mapping[num5][array[num4 + 4]];
			if (array3[0].Equals("mode"))
			{
				mode = array3[1];
			}
			BlockDefinition blockDefinition2 = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroupName == polyGroupName && t.Mode == mode).Single();
			ConfigurableMethodCall configurableMethodCall2 = null;
			configurableMethodCall2 = ((num5 >= _waitForBlocksStartPosition) ? X3ScriptingSupport.ScriptWaitFor(blockDefinition2, nestedDiagram) : X3ScriptingSupport.ScriptBlock(blockDefinition2, nestedDiagram));
			nestedDiagram.WireWithin(sequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
			sequenceOutTerminal = configurableMethodCall2.SequenceOutTerminal;
			for (int num6 = 0; num6 < array3.Length; num6++)
			{
				if (array3[num6].Equals("terminal"))
				{
					switch (array3[num6 + 3])
					{
					case "int32":
						X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, array3[num6 + 1], X3Serialization.ParseInt32(array3[num6 + 2]));
						break;
					case "uint16":
						X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, array3[num6 + 1], X3Serialization.ParseUInt16(array3[num6 + 2]));
						break;
					case "string":
					{
						string text2 = array3[num6 + 2];
						if (num5 == 9 && array3[num6 + 1] == "Filename")
						{
							string path = Path.Combine(new string[4] { text, "Images", "files", text2 });
							ArbitraryFileHelper.ImportFileIntoProject(path);
							text2 = Path.GetFileNameWithoutExtension(text2);
						}
						else if (num5 == 8 && array3[num6 + 1] == "Name")
						{
							string path2 = Path.Combine(new string[4] { text, "Sounds", "files", text2 });
							ArbitraryFileHelper.ImportFileIntoProject(path2);
							text2 = Path.GetFileNameWithoutExtension(text2);
						}
						X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, array3[num6 + 1], text2);
						break;
					}
					case "boolean":
						X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, array3[num6 + 1], X3Serialization.ParseBoolean(array3[num6 + 2]));
						break;
					case "single":
						X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, array3[num6 + 1], X3Serialization.ParseSingle(array3[num6 + 2]));
						break;
					case "singleArray":
					{
						float[] inMemoryConfiguredValue = new float[1] { X3Serialization.ParseSingle(array3[num6 + 2]) };
						X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, array3[num6 + 1], inMemoryConfiguredValue);
						break;
					}
					}
					num6 += 3;
				}
				else if (array3[num6].Equals("port"))
				{
					X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall2, array3[num6 + 1], array3[num6 + 2]);
					num6 += 2;
				}
			}
		}
		activeTransaction.Commit();
	}

	public static void RetractAllWires(BlockDiagram diagram)
	{
		StartBlock wireable = (from a in diagram.Children
			where a is StartBlock
			select (StartBlock)a).Single();
		RetractAllWiresInternal(diagram, wireable);
	}

	private static void RetractAllWiresInternal(BlockDiagram diagram, Wireable wireable)
	{
		SnapperWrapper thisNode = new SnapperWrapper(wireable);
		if (X3WireHelper.GetNodeSequenceTerminal(thisNode, Direction.Output) == null)
		{
			return;
		}
		using (IActiveTransaction activeTransaction = diagram.TransactionManager.BeginTransaction("Retracting wire space on brick program import", TransactionPurpose.NonUser))
		{
			X3BehaviorHelper.RetractWireSpace(thisNode);
			activeTransaction.Commit();
		}
		if (wireable is PairedConfigurableMethodCall)
		{
			foreach (ConfigurableCaseDiagram nestedDiagram in ((PairedConfigurableMethodCall)wireable).PairedStructure.NestedDiagrams)
			{
				RetractAllWiresInternal(diagram, nestedDiagram.LeftSequenceNode);
			}
		}
		else if (wireable is ConfigurableWhileLoop)
		{
			RetractAllWiresInternal(diagram, ((ConfigurableWhileLoop)wireable).BuiltInMethodLoopIndex);
		}
		Wire wireIfConnected = X3WireHelper.GetNodeSequenceTerminal(new SnapperWrapper(wireable), Direction.Output).GetWireIfConnected();
		if (wireIfConnected == null)
		{
			return;
		}
		IEnumerable<WireTerminal> wireSequenceTerminals = X3WireHelper.GetWireSequenceTerminals(wireIfConnected, Direction.Output);
		foreach (WireTerminal item in wireSequenceTerminals)
		{
			if (item.ConnectedTerminal != null)
			{
				RetractAllWiresInternal(diagram, (Wireable)item.ConnectedTerminal.Parent);
			}
		}
	}

	private ConfigurableWhileLoop SetUpLoopBlock(int parameter, BlockDiagram diagram)
	{
		string[] array = _brickToX3Mapping[3][0];
		string polyGroupName = array[0];
		string mode = array[1];
		string[] paramInfo = _brickToX3Mapping[3][parameter];
		if (paramInfo[0].Equals("mode"))
		{
			mode = paramInfo[1];
		}
		BlockDefinition stopCondition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroupName == polyGroupName && t.Mode == mode).Single();
		ConfigurableWhileLoop configurableWhileLoop = X3ScriptingSupport.ScriptWhileLoop(stopCondition, diagram);
		if (paramInfo[0].Equals("terminal"))
		{
			configurableWhileLoop.BuiltInMethodStopCondition.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Identifier == paramInfo[1]).Single().InMemoryConfiguredValue = X3Serialization.ParseInt32(paramInfo[2]);
		}
		return configurableWhileLoop;
	}

	private bool IsValidFile(byte[] toCheck)
	{
		if (toCheck.Length != 162)
		{
			return false;
		}
		bool result = true;
		for (int i = 0; i < 162; i += 9)
		{
			if (toCheck[i] != 9 || toCheck[i + 2] != 2 || toCheck[i + 3] != 130 || toCheck[i + 6] != 130)
			{
				result = false;
				break;
			}
		}
		return result;
	}
}
