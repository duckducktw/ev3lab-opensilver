using System;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json;

public class JsonTextWriter : JsonWriter
{
	private readonly TextWriter _writer;

	private Base64Encoder _base64Encoder;

	private char _indentChar;

	private int _indentation;

	private char _quoteChar;

	private bool _quoteName;

	private Base64Encoder Base64Encoder
	{
		get
		{
			if (_base64Encoder == null)
			{
				_base64Encoder = new Base64Encoder(_writer);
			}
			return _base64Encoder;
		}
	}

	public int Indentation
	{
		get
		{
			return _indentation;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("Indentation value must be greater than 0.");
			}
			_indentation = value;
		}
	}

	public char QuoteChar
	{
		get
		{
			return _quoteChar;
		}
		set
		{
			if (value != '"' && value != '\'')
			{
				throw new ArgumentException("Invalid JavaScript string quote character. Valid quote characters are ' and \".");
			}
			_quoteChar = value;
		}
	}

	public char IndentChar
	{
		get
		{
			return _indentChar;
		}
		set
		{
			_indentChar = value;
		}
	}

	public bool QuoteName
	{
		get
		{
			return _quoteName;
		}
		set
		{
			_quoteName = value;
		}
	}

	public JsonTextWriter(TextWriter textWriter)
	{
		if (textWriter == null)
		{
			throw new ArgumentNullException("textWriter");
		}
		_writer = textWriter;
		_quoteChar = '"';
		_quoteName = true;
		_indentChar = ' ';
		_indentation = 2;
	}

	public override void Flush()
	{
		_writer.Flush();
	}

	public override void Close()
	{
		base.Close();
		if (CloseOutput && _writer != null)
		{
			_writer.Close();
		}
	}

	public override void WriteStartObject()
	{
		InternalWriteStart(JsonToken.StartObject, JsonContainerType.Object);
		_writer.Write("{");
	}

	public override void WriteStartArray()
	{
		InternalWriteStart(JsonToken.StartArray, JsonContainerType.Array);
		_writer.Write("[");
	}

	public override void WriteStartConstructor(string name)
	{
		InternalWriteStart(JsonToken.StartConstructor, JsonContainerType.Constructor);
		_writer.Write("new ");
		_writer.Write(name);
		_writer.Write("(");
	}

	protected override void WriteEnd(JsonToken token)
	{
		switch (token)
		{
		case JsonToken.EndObject:
			_writer.Write("}");
			break;
		case JsonToken.EndArray:
			_writer.Write("]");
			break;
		case JsonToken.EndConstructor:
			_writer.Write(")");
			break;
		default:
			throw JsonWriterException.Create(this, "Invalid JsonToken: " + token, null);
		}
	}

	public override void WritePropertyName(string name)
	{
		InternalWritePropertyName(name);
		JavaScriptUtils.WriteEscapedJavaScriptString(_writer, name, _quoteChar, _quoteName, GetCharEscapeFlags(), StringEscapeHandling);
		_writer.Write(':');
	}

	private bool[] GetCharEscapeFlags()
	{
		if (StringEscapeHandling == StringEscapeHandling.EscapeHtml)
		{
			return JavaScriptUtils.HtmlCharEscapeFlags;
		}
		if (_quoteChar == '"')
		{
			return JavaScriptUtils.DoubleQuoteCharEscapeFlags;
		}
		return JavaScriptUtils.SingleQuoteCharEscapeFlags;
	}

	protected override void WriteIndent()
	{
		_writer.Write(Environment.NewLine);
		int num = Top * _indentation;
		while (num > 0)
		{
			int num2 = Math.Min(num, 10);
			_writer.Write(new string(_indentChar, num2));
			num -= num2;
		}
	}

	protected override void WriteValueDelimiter()
	{
		_writer.Write(',');
	}

	protected override void WriteIndentSpace()
	{
		_writer.Write(' ');
	}

	private void WriteValueInternal(string value, JsonToken token)
	{
		_writer.Write(value);
	}

	public override void WriteNull()
	{
		InternalWriteNull();
		WriteValueInternal(JsonConvert.Null, JsonToken.Null);
	}

	public override void WriteUndefined()
	{
		InternalWriteUndefined();
		WriteValueInternal(JsonConvert.Undefined, JsonToken.Undefined);
	}

	public override void WriteRaw(string json)
	{
		InternalWriteRaw();
		_writer.Write(json);
	}

	public override void WriteValue(string value)
	{
		InternalWriteValue(JsonToken.String);
		if (value == null)
		{
			WriteValueInternal(JsonConvert.Null, JsonToken.Null);
		}
		else
		{
			JavaScriptUtils.WriteEscapedJavaScriptString(_writer, value, _quoteChar, appendDelimiters: true, GetCharEscapeFlags(), StringEscapeHandling);
		}
	}

	public override void WriteValue(int value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void WriteValue(uint value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	public override void WriteValue(long value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void WriteValue(ulong value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	public override void WriteValue(float value)
	{
		InternalWriteValue(JsonToken.Float);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
	}

	public override void WriteValue(double value)
	{
		InternalWriteValue(JsonToken.Float);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
	}

	public override void WriteValue(bool value)
	{
		InternalWriteValue(JsonToken.Boolean);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Boolean);
	}

	public override void WriteValue(short value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void WriteValue(ushort value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	public override void WriteValue(char value)
	{
		InternalWriteValue(JsonToken.String);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.String);
	}

	public override void WriteValue(byte value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void WriteValue(sbyte value)
	{
		InternalWriteValue(JsonToken.Integer);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
	}

	public override void WriteValue(decimal value)
	{
		InternalWriteValue(JsonToken.Float);
		WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
	}

	public override void WriteValue(DateTime value)
	{
		InternalWriteValue(JsonToken.Date);
		value = JsonConvert.EnsureDateTime(value, DateTimeZoneHandling);
		JsonConvert.WriteDateTimeString(_writer, value, DateFormatHandling, _quoteChar);
	}

	public override void WriteValue(byte[] value)
	{
		if (value == null)
		{
			WriteNull();
			return;
		}
		InternalWriteValue(JsonToken.Bytes);
		_writer.Write(_quoteChar);
		Base64Encoder.Encode(value, 0, value.Length);
		Base64Encoder.Flush();
		_writer.Write(_quoteChar);
	}

	public override void WriteValue(DateTimeOffset value)
	{
		InternalWriteValue(JsonToken.Date);
		WriteValueInternal(JsonConvert.ToString(value, DateFormatHandling, _quoteChar), JsonToken.Date);
	}

	public override void WriteValue(Guid value)
	{
		InternalWriteValue(JsonToken.String);
		WriteValueInternal(JsonConvert.ToString(value, _quoteChar), JsonToken.String);
	}

	public override void WriteValue(TimeSpan value)
	{
		InternalWriteValue(JsonToken.String);
		WriteValueInternal(JsonConvert.ToString(value, _quoteChar), JsonToken.String);
	}

	public override void WriteValue(Uri value)
	{
		if (value == null)
		{
			WriteNull();
			return;
		}
		InternalWriteValue(JsonToken.String);
		WriteValueInternal(JsonConvert.ToString(value, _quoteChar), JsonToken.String);
	}

	public override void WriteComment(string text)
	{
		InternalWriteComment();
		_writer.Write("/*");
		_writer.Write(text);
		_writer.Write("*/");
	}

	public override void WriteWhitespace(string ws)
	{
		InternalWriteWhitespace(ws);
		_writer.Write(ws);
	}
}
