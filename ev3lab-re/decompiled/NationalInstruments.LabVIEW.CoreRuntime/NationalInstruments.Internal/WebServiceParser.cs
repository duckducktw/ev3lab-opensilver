using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace NationalInstruments.Internal;

internal static class WebServiceParser
{
	[SuppressMessage("Microsoft.Design", "CA1064:ExceptionsShouldBePublic", Justification = "This isn't an exception")]
	private interface IParseTerminal
	{
		Type Type { get; }

		object ParseTerminal(ParseArgs args);

		ParseArgs GetChildParseArgs(ParseArgs args);
	}

	private class ClusterParser : IParseTerminal
	{
		private class FakeCluster
		{
		}

		public Type Type => typeof(FakeCluster);

		public object ParseTerminal(ParseArgs args)
		{
			return null;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return new ParseArgs(args.TerminalValue, args.DescriptionElement.Element(args.DescriptionElement.GetDefaultNamespace().GetName("Cluster")));
		}
	}

	private class DigitalWaveformParser : IParseTerminal
	{
		private class FakeDigitalWaveform
		{
		}

		public Type Type => typeof(FakeDigitalWaveform);

		public object ParseTerminal(ParseArgs args)
		{
			return null;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class WaveformParser : IParseTerminal
	{
		private class FakeWaveform
		{
		}

		public Type Type => typeof(FakeWaveform);

		public object ParseTerminal(ParseArgs args)
		{
			return null;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class TimeStampParser : IParseTerminal
	{
		private class FakeTimeStamp
		{
		}

		public Type Type => typeof(FakeTimeStamp);

		public object ParseTerminal(ParseArgs args)
		{
			return null;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class ArrayParser : IParseTerminal
	{
		private Dictionary<int, Action<Array, XElement[], ParseArgs>> _arrayMap;

		public Type Type
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ArrayParser()
		{
			_arrayMap = new Dictionary<int, Action<Array, XElement[], ParseArgs>>();
			_arrayMap[1] = (Array array, XElement[] values, ParseArgs args) =>
			{
				for (int i = 0; i < array.Length; i++)
				{
					object value = Parse(new ParseArgs(values[i], args.DescriptionElement));
					array.SetValue(value, i);
				}
			};
			_arrayMap[2] = (Array array, XElement[] values, ParseArgs args) =>
			{
				int num = 0;
				for (int i = 0; i < array.GetLength(0); i++)
				{
					for (int j = 0; j < array.GetLength(1); j++)
					{
						object value = Parse(new ParseArgs(values[num], args.DescriptionElement));
						array.SetValue(value, new int[2] { i, j });
						num++;
					}
				}
			};
		}

		public object ParseTerminal(ParseArgs args)
		{
			int.Parse(args.DescriptionElement.Attribute(XName.Get("Dimension")).Value, CultureInfo.InvariantCulture);
			int[] lengths = (from x in args.TerminalValue.Descendants(XName.Get("DimSize"))
				select int.Parse(x.Value, CultureInfo.InvariantCulture)).ToArray();
			IParseTerminal parser = GetParser(args);
			Array array = Array.CreateInstance(parser.Type, lengths);
			XElement[] arg = (from node in args.TerminalValue.Elements()
				where node.Name.LocalName == "Value"
				select node).ToArray();
			_arrayMap[array.Rank](array, arg, args);
			return array;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return new ParseArgs(args.TerminalValue, args.DescriptionElement.Element(args.DescriptionElement.GetDefaultNamespace().GetName("Array")));
		}
	}

	private class BooleanParser : IParseTerminal
	{
		public Type Type => typeof(bool);

		public object ParseTerminal(ParseArgs args)
		{
			string value = args.TerminalValue.Value;
			if (int.TryParse(value, out var result))
			{
				return result > 0;
			}
			return bool.Parse(value);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class ByteParser : IParseTerminal
	{
		public Type Type => typeof(sbyte);

		public object ParseTerminal(ParseArgs args)
		{
			return sbyte.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class UnsignedByteParser : IParseTerminal
	{
		public Type Type => typeof(byte);

		public object ParseTerminal(ParseArgs args)
		{
			return byte.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class ShortParser : IParseTerminal
	{
		public Type Type => typeof(short);

		public object ParseTerminal(ParseArgs args)
		{
			return short.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class UnsignedShortParser : IParseTerminal
	{
		public Type Type => typeof(ushort);

		public object ParseTerminal(ParseArgs args)
		{
			return ushort.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class IntParser : IParseTerminal
	{
		public Type Type => typeof(int);

		public object ParseTerminal(ParseArgs args)
		{
			return int.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class UnsignedIntParser : IParseTerminal
	{
		public Type Type => typeof(uint);

		public object ParseTerminal(ParseArgs args)
		{
			return uint.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class LongParser : IParseTerminal
	{
		public Type Type => typeof(long);

		public object ParseTerminal(ParseArgs args)
		{
			return long.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class UnsignedLongParser : IParseTerminal
	{
		public Type Type => typeof(ulong);

		public object ParseTerminal(ParseArgs args)
		{
			return ulong.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class PathParser : IParseTerminal
	{
		public Type Type
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public object ParseTerminal(ParseArgs args)
		{
			return null;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class StringParser : IParseTerminal
	{
		public Type Type => typeof(string);

		public object ParseTerminal(ParseArgs args)
		{
			return args.TerminalValue.Value;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class FloatParser : IParseTerminal
	{
		public Type Type => typeof(float);

		public object ParseTerminal(ParseArgs args)
		{
			return float.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class DoubleParser : IParseTerminal
	{
		public Type Type => typeof(double);

		public object ParseTerminal(ParseArgs args)
		{
			return double.Parse(args.TerminalValue.Value, CultureInfo.InvariantCulture);
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class ExtendedParser : IParseTerminal
	{
		public Type Type
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public object ParseTerminal(ParseArgs args)
		{
			return null;
		}

		public ParseArgs GetChildParseArgs(ParseArgs args)
		{
			return args;
		}
	}

	private class ParseArgs
	{
		public XElement TerminalValue { get; private set; }

		public XElement DescriptionElement { get; private set; }

		public ParseArgs(XElement terminalValue, XElement descriptionElement)
		{
			TerminalValue = terminalValue;
			DescriptionElement = descriptionElement;
		}
	}

	private static Dictionary<string, IParseTerminal> _parseMap;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static WebServiceParser()
	{
		_parseMap = new Dictionary<string, IParseTerminal>();
		_parseMap.Add("Cluster", new ClusterParser());
		_parseMap.Add("Array", new ArrayParser());
		_parseMap.Add("DigitalWaveform", new DigitalWaveformParser());
		_parseMap.Add("Waveform", new WaveformParser());
		_parseMap.Add("Time Stamp", new TimeStampParser());
		_parseMap.Add("Boolean", new BooleanParser());
		_parseMap.Add("Byte", new ByteParser());
		_parseMap.Add("Unsigned Byte", new UnsignedByteParser());
		_parseMap.Add("Word", new ShortParser());
		_parseMap.Add("Unsigned Word", new UnsignedShortParser());
		_parseMap.Add("Long", new IntParser());
		_parseMap.Add("Unsigned Long", new UnsignedIntParser());
		_parseMap.Add("Quad", new LongParser());
		_parseMap.Add("Unsigned Quad", new UnsignedLongParser());
		_parseMap.Add("Extended", new ExtendedParser());
		_parseMap.Add("Path", new PathParser());
		_parseMap.Add("String", new StringParser());
		_parseMap.Add("Single", new FloatParser());
		_parseMap.Add("Double", new DoubleParser());
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void Parse(string response, string description, out object[] values)
	{
		using StringReader textReader = new StringReader(response);
		using StringReader textReader2 = new StringReader(description);
		XElement xElement = XElement.Load(textReader);
		xElement.GetDefaultNamespace();
		XElement[] array = (from x in xElement.Elements()
			select (from node in x.Elements()
				where node.Name.LocalName == "Value"
				select node).Single()).ToArray();
		XDocument xDocument = XDocument.Load(textReader2);
		XNamespace defaultNamespace = xDocument.Root.GetDefaultNamespace();
		XElement[] array2 = xDocument.Descendants(defaultNamespace.GetName("Output")).ToArray();
		if (array2.Length != array.Length)
		{
			throw new InvalidOperationException("element counts are not equal");
		}
		values = new object[array.Length];
		for (int num = 0; num < array.Length; num++)
		{
			values[num] = Parse(new ParseArgs(array[num], array2[num]));
		}
	}

	private static IParseTerminal GetParser(ParseArgs args)
	{
		string text = null;
		text = ((args.DescriptionElement.Attribute(XName.Get("Type")) == null) ? args.DescriptionElement.Elements().First().Name.LocalName : args.DescriptionElement.Attribute(XName.Get("Type")).Value);
		if (!_parseMap.ContainsKey(text))
		{
			throw new InvalidOperationException("Parser cannot parse type");
		}
		return _parseMap[text];
	}

	private static object Parse(ParseArgs args)
	{
		IParseTerminal parser = GetParser(args);
		args = parser.GetChildParseArgs(args);
		return parser.ParseTerminal(args);
	}
}
