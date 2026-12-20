using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json;

public abstract class JsonWriter : IDisposable
{
	internal enum State
	{
		Start,
		Property,
		ObjectStart,
		Object,
		ArrayStart,
		Array,
		ConstructorStart,
		Constructor,
		Closed,
		Error
	}

	private static readonly State[][] StateArray;

	internal static readonly State[][] StateArrayTempate;

	private readonly List<JsonPosition> _stack;

	private JsonPosition _currentPosition;

	private State _currentState;

	private Formatting _formatting;

	private DateFormatHandling _dateFormatHandling;

	private DateTimeZoneHandling _dateTimeZoneHandling;

	private StringEscapeHandling _stringEscapeHandling;

	public bool CloseOutput { get; set; }

	protected internal int Top
	{
		get
		{
			int num = _stack.Count;
			if (Peek() != JsonContainerType.None)
			{
				num++;
			}
			return num;
		}
	}

	public WriteState WriteState
	{
		get
		{
			switch (_currentState)
			{
			case State.Error:
				return WriteState.Error;
			case State.Closed:
				return WriteState.Closed;
			case State.ObjectStart:
			case State.Object:
				return WriteState.Object;
			case State.ArrayStart:
			case State.Array:
				return WriteState.Array;
			case State.ConstructorStart:
			case State.Constructor:
				return WriteState.Constructor;
			case State.Property:
				return WriteState.Property;
			case State.Start:
				return WriteState.Start;
			default:
				throw JsonWriterException.Create(this, "Invalid state: " + _currentState, null);
			}
		}
	}

	internal string ContainerPath
	{
		get
		{
			if (_currentPosition.Type == JsonContainerType.None)
			{
				return string.Empty;
			}
			return JsonPosition.BuildPath(_stack);
		}
	}

	public string Path
	{
		get
		{
			if (_currentPosition.Type == JsonContainerType.None)
			{
				return string.Empty;
			}
			IEnumerable<JsonPosition> positions = ((_currentState == State.ArrayStart || _currentState == State.ConstructorStart || _currentState == State.ObjectStart) ? _stack : _stack.Concat(new JsonPosition[1] { _currentPosition }));
			return JsonPosition.BuildPath(positions);
		}
	}

	public Formatting Formatting
	{
		get
		{
			return _formatting;
		}
		set
		{
			_formatting = value;
		}
	}

	public DateFormatHandling DateFormatHandling
	{
		get
		{
			return _dateFormatHandling;
		}
		set
		{
			_dateFormatHandling = value;
		}
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		get
		{
			return _dateTimeZoneHandling;
		}
		set
		{
			_dateTimeZoneHandling = value;
		}
	}

	public StringEscapeHandling StringEscapeHandling
	{
		get
		{
			return _stringEscapeHandling;
		}
		set
		{
			_stringEscapeHandling = value;
		}
	}

	internal static State[][] BuildStateArray()
	{
		List<State[]> list = StateArrayTempate.ToList();
		State[] item = StateArrayTempate[0];
		State[] item2 = StateArrayTempate[7];
		foreach (JsonToken value in EnumUtils.GetValues(typeof(JsonToken)))
		{
			if (list.Count <= (int)value)
			{
				switch (value)
				{
				case JsonToken.Integer:
				case JsonToken.Float:
				case JsonToken.String:
				case JsonToken.Boolean:
				case JsonToken.Null:
				case JsonToken.Undefined:
				case JsonToken.Date:
				case JsonToken.Bytes:
					list.Add(item2);
					break;
				default:
					list.Add(item);
					break;
				}
			}
		}
		return list.ToArray();
	}

	static JsonWriter()
	{
		StateArrayTempate = new State[8][]
		{
			new State[10]
			{
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.ObjectStart,
				State.ObjectStart,
				State.Error,
				State.Error,
				State.ObjectStart,
				State.ObjectStart,
				State.ObjectStart,
				State.ObjectStart,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.ArrayStart,
				State.ArrayStart,
				State.Error,
				State.Error,
				State.ArrayStart,
				State.ArrayStart,
				State.ArrayStart,
				State.ArrayStart,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.ConstructorStart,
				State.ConstructorStart,
				State.Error,
				State.Error,
				State.ConstructorStart,
				State.ConstructorStart,
				State.ConstructorStart,
				State.ConstructorStart,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.Property,
				State.Error,
				State.Property,
				State.Property,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.Start,
				State.Property,
				State.ObjectStart,
				State.Object,
				State.ArrayStart,
				State.Array,
				State.Constructor,
				State.Constructor,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.Start,
				State.Property,
				State.ObjectStart,
				State.Object,
				State.ArrayStart,
				State.Array,
				State.Constructor,
				State.Constructor,
				State.Error,
				State.Error
			},
			new State[10]
			{
				State.Start,
				State.Object,
				State.Error,
				State.Error,
				State.Array,
				State.Array,
				State.Constructor,
				State.Constructor,
				State.Error,
				State.Error
			}
		};
		StateArray = BuildStateArray();
	}

	protected JsonWriter()
	{
		_stack = new List<JsonPosition>(4);
		_currentState = State.Start;
		_formatting = Formatting.None;
		_dateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;
		CloseOutput = true;
	}

	internal void UpdateScopeWithFinishedValue()
	{
		if (_currentPosition.HasIndex)
		{
			_currentPosition.Position++;
		}
	}

	private void Push(JsonContainerType value)
	{
		if (_currentPosition.Type != JsonContainerType.None)
		{
			_stack.Add(_currentPosition);
		}
		_currentPosition = new JsonPosition(value);
	}

	private JsonContainerType Pop()
	{
		JsonPosition currentPosition = _currentPosition;
		if (_stack.Count > 0)
		{
			_currentPosition = _stack[_stack.Count - 1];
			_stack.RemoveAt(_stack.Count - 1);
		}
		else
		{
			_currentPosition = default;
		}
		return currentPosition.Type;
	}

	private JsonContainerType Peek()
	{
		return _currentPosition.Type;
	}

	public abstract void Flush();

	public virtual void Close()
	{
		AutoCompleteAll();
	}

	public virtual void WriteStartObject()
	{
		InternalWriteStart(JsonToken.StartObject, JsonContainerType.Object);
	}

	internal void InternalWriteStart(JsonToken token, JsonContainerType container)
	{
		UpdateScopeWithFinishedValue();
		AutoComplete(token);
		Push(container);
	}

	public virtual void WriteEndObject()
	{
		InternalWriteEnd(JsonContainerType.Object);
	}

	public virtual void WriteStartArray()
	{
		InternalWriteStart(JsonToken.StartArray, JsonContainerType.Array);
	}

	public virtual void WriteEndArray()
	{
		InternalWriteEnd(JsonContainerType.Array);
	}

	public virtual void WriteStartConstructor(string name)
	{
		InternalWriteStart(JsonToken.StartConstructor, JsonContainerType.Constructor);
	}

	public virtual void WriteEndConstructor()
	{
		InternalWriteEnd(JsonContainerType.Constructor);
	}

	internal void InternalWriteEnd(JsonContainerType container)
	{
		AutoCompleteClose(container);
	}

	public virtual void WritePropertyName(string name)
	{
		InternalWritePropertyName(name);
	}

	internal void InternalWritePropertyName(string name)
	{
		_currentPosition.PropertyName = name;
		AutoComplete(JsonToken.PropertyName);
	}

	public virtual void WriteEnd()
	{
		WriteEnd(Peek());
	}

	public void WriteToken(JsonReader reader)
	{
		ValidationUtils.ArgumentNotNull(reader, "reader");
		int initialDepth;
		if (reader.TokenType != JsonToken.None)
		{
			initialDepth = (IsStartToken(reader.TokenType) ? reader.Depth : (reader.Depth + 1));
		}
		else
		{
			initialDepth = -1;
		}
		WriteToken(reader, initialDepth);
	}

	internal void WriteToken(JsonReader reader, int initialDepth)
	{
		do
		{
			switch (reader.TokenType)
			{
			case JsonToken.StartObject:
				WriteStartObject();
				break;
			case JsonToken.StartArray:
				WriteStartArray();
				break;
			case JsonToken.StartConstructor:
			{
				string a = reader.Value.ToString();
				if (string.Equals(a, "Date", StringComparison.Ordinal))
				{
					WriteConstructorDate(reader);
				}
				else
				{
					WriteStartConstructor(reader.Value.ToString());
				}
				break;
			}
			case JsonToken.PropertyName:
				WritePropertyName(reader.Value.ToString());
				break;
			case JsonToken.Comment:
				WriteComment((reader.Value != null) ? reader.Value.ToString() : null);
				break;
			case JsonToken.Integer:
				WriteValue(Convert.ToInt64(reader.Value, CultureInfo.InvariantCulture));
				break;
			case JsonToken.Float:
			{
				object value = reader.Value;
				if (value is decimal)
				{
					WriteValue((decimal)value);
				}
				else if (value is double)
				{
					WriteValue((double)value);
				}
				else if (value is float)
				{
					WriteValue((float)value);
				}
				else
				{
					WriteValue(Convert.ToDouble(value, CultureInfo.InvariantCulture));
				}
				break;
			}
			case JsonToken.String:
				WriteValue(reader.Value.ToString());
				break;
			case JsonToken.Boolean:
				WriteValue(Convert.ToBoolean(reader.Value, CultureInfo.InvariantCulture));
				break;
			case JsonToken.Null:
				WriteNull();
				break;
			case JsonToken.Undefined:
				WriteUndefined();
				break;
			case JsonToken.EndObject:
				WriteEndObject();
				break;
			case JsonToken.EndArray:
				WriteEndArray();
				break;
			case JsonToken.EndConstructor:
				WriteEndConstructor();
				break;
			case JsonToken.Date:
				if (reader.Value is DateTimeOffset)
				{
					WriteValue((DateTimeOffset)reader.Value);
				}
				else
				{
					WriteValue(Convert.ToDateTime(reader.Value, CultureInfo.InvariantCulture));
				}
				break;
			case JsonToken.Raw:
				WriteRawValue((reader.Value != null) ? reader.Value.ToString() : null);
				break;
			case JsonToken.Bytes:
				WriteValue((byte[])reader.Value);
				break;
			default:
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException("TokenType", reader.TokenType, "Unexpected token type.");
			case JsonToken.None:
				break;
			}
		}
		while (initialDepth - 1 < reader.Depth - (IsEndToken(reader.TokenType) ? 1 : 0) && reader.Read());
	}

	private void WriteConstructorDate(JsonReader reader)
	{
		if (!reader.Read())
		{
			throw JsonWriterException.Create(this, "Unexpected end when reading date constructor.", null);
		}
		if (reader.TokenType != JsonToken.Integer)
		{
			throw JsonWriterException.Create(this, "Unexpected token when reading date constructor. Expected Integer, got " + reader.TokenType, null);
		}
		long javaScriptTicks = (long)reader.Value;
		DateTime value = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
		if (!reader.Read())
		{
			throw JsonWriterException.Create(this, "Unexpected end when reading date constructor.", null);
		}
		if (reader.TokenType != JsonToken.EndConstructor)
		{
			throw JsonWriterException.Create(this, "Unexpected token when reading date constructor. Expected EndConstructor, got " + reader.TokenType, null);
		}
		WriteValue(value);
	}

	private bool IsEndToken(JsonToken token)
	{
		switch (token)
		{
		case JsonToken.EndObject:
		case JsonToken.EndArray:
		case JsonToken.EndConstructor:
			return true;
		default:
			return false;
		}
	}

	private bool IsStartToken(JsonToken token)
	{
		switch (token)
		{
		case JsonToken.StartObject:
		case JsonToken.StartArray:
		case JsonToken.StartConstructor:
			return true;
		default:
			return false;
		}
	}

	private void WriteEnd(JsonContainerType type)
	{
		switch (type)
		{
		case JsonContainerType.Object:
			WriteEndObject();
			break;
		case JsonContainerType.Array:
			WriteEndArray();
			break;
		case JsonContainerType.Constructor:
			WriteEndConstructor();
			break;
		default:
			throw JsonWriterException.Create(this, "Unexpected type when writing end: " + type, null);
		}
	}

	private void AutoCompleteAll()
	{
		while (Top > 0)
		{
			WriteEnd();
		}
	}

	private JsonToken GetCloseTokenForType(JsonContainerType type)
	{
		return type switch
		{
			JsonContainerType.Object => JsonToken.EndObject, 
			JsonContainerType.Array => JsonToken.EndArray, 
			JsonContainerType.Constructor => JsonToken.EndConstructor, 
			_ => throw JsonWriterException.Create(this, "No close token for type: " + type, null), 
		};
	}

	private void AutoCompleteClose(JsonContainerType type)
	{
		int num = 0;
		if (_currentPosition.Type == type)
		{
			num = 1;
		}
		else
		{
			int num2 = Top - 2;
			for (int num3 = num2; num3 >= 0; num3--)
			{
				int index = num2 - num3;
				if (_stack[index].Type == type)
				{
					num = num3 + 2;
					break;
				}
			}
		}
		if (num == 0)
		{
			throw JsonWriterException.Create(this, "No token to close.", null);
		}
		for (int i = 0; i < num; i++)
		{
			JsonToken closeTokenForType = GetCloseTokenForType(Pop());
			if (_currentState == State.Property)
			{
				WriteNull();
			}
			if (_formatting == Formatting.Indented && _currentState != State.ObjectStart && _currentState != State.ArrayStart)
			{
				WriteIndent();
			}
			WriteEnd(closeTokenForType);
			JsonContainerType jsonContainerType = Peek();
			switch (jsonContainerType)
			{
			case JsonContainerType.Object:
				_currentState = State.Object;
				break;
			case JsonContainerType.Array:
				_currentState = State.Array;
				break;
			case JsonContainerType.Constructor:
				_currentState = State.Array;
				break;
			case JsonContainerType.None:
				_currentState = State.Start;
				break;
			default:
				throw JsonWriterException.Create(this, "Unknown JsonType: " + jsonContainerType, null);
			}
		}
	}

	protected virtual void WriteEnd(JsonToken token)
	{
	}

	protected virtual void WriteIndent()
	{
	}

	protected virtual void WriteValueDelimiter()
	{
	}

	protected virtual void WriteIndentSpace()
	{
	}

	internal void AutoComplete(JsonToken tokenBeingWritten)
	{
		State state = StateArray[(int)tokenBeingWritten][(int)_currentState];
		if (state == State.Error)
		{
			throw JsonWriterException.Create(this, "Token {0} in state {1} would result in an invalid JSON object.".FormatWith(CultureInfo.InvariantCulture, tokenBeingWritten.ToString(), _currentState.ToString()), null);
		}
		if ((_currentState == State.Object || _currentState == State.Array || _currentState == State.Constructor) && tokenBeingWritten != JsonToken.Comment)
		{
			WriteValueDelimiter();
		}
		if (_formatting == Formatting.Indented)
		{
			if (_currentState == State.Property)
			{
				WriteIndentSpace();
			}
			if (_currentState == State.Array || _currentState == State.ArrayStart || _currentState == State.Constructor || _currentState == State.ConstructorStart || (tokenBeingWritten == JsonToken.PropertyName && _currentState != State.Start))
			{
				WriteIndent();
			}
		}
		_currentState = state;
	}

	public virtual void WriteNull()
	{
		InternalWriteNull();
	}

	internal void InternalWriteNull()
	{
		UpdateScopeWithFinishedValue();
		AutoComplete(JsonToken.Null);
	}

	public virtual void WriteUndefined()
	{
		InternalWriteUndefined();
	}

	internal void InternalWriteUndefined()
	{
		UpdateScopeWithFinishedValue();
		AutoComplete(JsonToken.Undefined);
	}

	public virtual void WriteRaw(string json)
	{
		InternalWriteRaw();
	}

	internal void InternalWriteRaw()
	{
	}

	public virtual void WriteRawValue(string json)
	{
		UpdateScopeWithFinishedValue();
		AutoComplete(JsonToken.Undefined);
		WriteRaw(json);
	}

	public virtual void WriteValue(string value)
	{
		InternalWriteValue(JsonToken.String);
	}

	internal void InternalWriteValue(JsonToken token)
	{
		UpdateScopeWithFinishedValue();
		AutoComplete(token);
	}

	public virtual void WriteValue(int value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(uint value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	public virtual void WriteValue(long value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(ulong value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	public virtual void WriteValue(float value)
	{
		InternalWriteValue(JsonToken.Float);
	}

	public virtual void WriteValue(double value)
	{
		InternalWriteValue(JsonToken.Float);
	}

	public virtual void WriteValue(bool value)
	{
		InternalWriteValue(JsonToken.Boolean);
	}

	public virtual void WriteValue(short value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(ushort value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	public virtual void WriteValue(char value)
	{
		InternalWriteValue(JsonToken.String);
	}

	public virtual void WriteValue(byte value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(sbyte value)
	{
		InternalWriteValue(JsonToken.Integer);
	}

	public virtual void WriteValue(decimal value)
	{
		InternalWriteValue(JsonToken.Float);
	}

	public virtual void WriteValue(DateTime value)
	{
		InternalWriteValue(JsonToken.Date);
	}

	public virtual void WriteValue(DateTimeOffset value)
	{
		InternalWriteValue(JsonToken.Date);
	}

	public virtual void WriteValue(Guid value)
	{
		InternalWriteValue(JsonToken.String);
	}

	public virtual void WriteValue(TimeSpan value)
	{
		InternalWriteValue(JsonToken.String);
	}

	public virtual void WriteValue(int? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(uint? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(long? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(ulong? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(float? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(double? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(bool? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(short? value)
	{
		if (!((int?)value).HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(ushort? value)
	{
		if (!((int?)value).HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(char? value)
	{
		if (!((int?)value).HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(byte? value)
	{
		if (!((int?)value).HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	[CLSCompliant(false)]
	public virtual void WriteValue(sbyte? value)
	{
		if (!((int?)value).HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(decimal? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(DateTime? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(DateTimeOffset? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(Guid? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(TimeSpan? value)
	{
		if (!value.HasValue)
		{
			WriteNull();
		}
		else
		{
			WriteValue(value.Value);
		}
	}

	public virtual void WriteValue(byte[] value)
	{
		if (value == null)
		{
			WriteNull();
		}
		else
		{
			InternalWriteValue(JsonToken.Bytes);
		}
	}

	public virtual void WriteValue(Uri value)
	{
		if (value == null)
		{
			WriteNull();
		}
		else
		{
			InternalWriteValue(JsonToken.String);
		}
	}

	public virtual void WriteValue(object value)
	{
		if (value == null)
		{
			WriteNull();
			return;
		}
		if (ConvertUtils.IsConvertible(value))
		{
			IConvertible convertible = ConvertUtils.ToConvertible(value);
			switch (convertible.GetTypeCode())
			{
			case TypeCode.String:
				WriteValue(convertible.ToString(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Char:
				WriteValue(convertible.ToChar(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Boolean:
				WriteValue(convertible.ToBoolean(CultureInfo.InvariantCulture));
				return;
			case TypeCode.SByte:
				WriteValue(convertible.ToSByte(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Int16:
				WriteValue(convertible.ToInt16(CultureInfo.InvariantCulture));
				return;
			case TypeCode.UInt16:
				WriteValue(convertible.ToUInt16(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Int32:
				WriteValue(convertible.ToInt32(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Byte:
				WriteValue(convertible.ToByte(CultureInfo.InvariantCulture));
				return;
			case TypeCode.UInt32:
				WriteValue(convertible.ToUInt32(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Int64:
				WriteValue(convertible.ToInt64(CultureInfo.InvariantCulture));
				return;
			case TypeCode.UInt64:
				WriteValue(convertible.ToUInt64(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Single:
				WriteValue(convertible.ToSingle(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Double:
				WriteValue(convertible.ToDouble(CultureInfo.InvariantCulture));
				return;
			case TypeCode.DateTime:
				WriteValue(convertible.ToDateTime(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Decimal:
				WriteValue(convertible.ToDecimal(CultureInfo.InvariantCulture));
				return;
			case TypeCode.DBNull:
				WriteNull();
				return;
			}
		}
		else
		{
			if (value is DateTimeOffset)
			{
				WriteValue((DateTimeOffset)value);
				return;
			}
			if (value is byte[])
			{
				WriteValue((byte[])value);
				return;
			}
			if (value is Guid)
			{
				WriteValue((Guid)value);
				return;
			}
			if (value is Uri)
			{
				WriteValue((Uri)value);
				return;
			}
			if (value is TimeSpan)
			{
				WriteValue((TimeSpan)value);
				return;
			}
		}
		throw JsonWriterException.Create(this, "Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatWith(CultureInfo.InvariantCulture, value.GetType()), null);
	}

	public virtual void WriteComment(string text)
	{
		InternalWriteComment();
	}

	internal void InternalWriteComment()
	{
		AutoComplete(JsonToken.Comment);
	}

	public virtual void WriteWhitespace(string ws)
	{
		InternalWriteWhitespace(ws);
	}

	internal void InternalWriteWhitespace(string ws)
	{
		if (ws != null && !StringUtils.IsWhiteSpace(ws))
		{
			throw JsonWriterException.Create(this, "Only white space characters should be used.", null);
		}
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (_currentState != State.Closed)
		{
			Close();
		}
	}
}
