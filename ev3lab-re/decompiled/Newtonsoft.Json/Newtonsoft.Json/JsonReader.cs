using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json;

public abstract class JsonReader : IDisposable
{
	protected internal enum State
	{
		Start,
		Complete,
		Property,
		ObjectStart,
		Object,
		ArrayStart,
		Array,
		Closed,
		PostValue,
		ConstructorStart,
		Constructor,
		Error,
		Finished
	}

	private JsonToken _tokenType;

	private object _value;

	private char _quoteChar;

	internal State _currentState;

	internal ReadType _readType;

	private JsonPosition _currentPosition;

	private CultureInfo _culture;

	private DateTimeZoneHandling _dateTimeZoneHandling;

	private int? _maxDepth;

	private bool _hasExceededMaxDepth;

	internal DateParseHandling _dateParseHandling;

	private readonly List<JsonPosition> _stack;

	protected State CurrentState => _currentState;

	public bool CloseInput { get; set; }

	public virtual char QuoteChar
	{
		get
		{
			return _quoteChar;
		}
		protected internal set
		{
			_quoteChar = value;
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

	public DateParseHandling DateParseHandling
	{
		get
		{
			return _dateParseHandling;
		}
		set
		{
			_dateParseHandling = value;
		}
	}

	public int? MaxDepth
	{
		get
		{
			return _maxDepth;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentException("Value must be positive.", "value");
			}
			_maxDepth = value;
		}
	}

	public virtual JsonToken TokenType => _tokenType;

	public virtual object Value => _value;

	public virtual Type ValueType
	{
		get
		{
			if (_value == null)
			{
				return null;
			}
			return _value.GetType();
		}
	}

	public virtual int Depth
	{
		get
		{
			int count = _stack.Count;
			if (IsStartToken(TokenType) || _currentPosition.Type == JsonContainerType.None)
			{
				return count;
			}
			return count + 1;
		}
	}

	public virtual string Path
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

	public CultureInfo Culture
	{
		get
		{
			return _culture ?? CultureInfo.InvariantCulture;
		}
		set
		{
			_culture = value;
		}
	}

	internal JsonPosition GetPosition(int depth)
	{
		if (depth < _stack.Count)
		{
			return _stack[depth];
		}
		return _currentPosition;
	}

	protected JsonReader()
	{
		_currentState = State.Start;
		_stack = new List<JsonPosition>(4);
		_dateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;
		_dateParseHandling = DateParseHandling.DateTime;
		CloseInput = true;
	}

	private void Push(JsonContainerType value)
	{
		UpdateScopeWithFinishedValue();
		if (_currentPosition.Type == JsonContainerType.None)
		{
			_currentPosition = new JsonPosition(value);
			return;
		}
		_stack.Add(_currentPosition);
		_currentPosition = new JsonPosition(value);
		if (_maxDepth.HasValue)
		{
			int num = Depth + 1;
			int? maxDepth = _maxDepth;
			if (num > maxDepth.GetValueOrDefault() && maxDepth.HasValue && !_hasExceededMaxDepth)
			{
				_hasExceededMaxDepth = true;
				throw JsonReaderException.Create(this, "The reader's MaxDepth of {0} has been exceeded.".FormatWith(CultureInfo.InvariantCulture, _maxDepth));
			}
		}
	}

	private JsonContainerType Pop()
	{
		JsonPosition currentPosition;
		if (_stack.Count > 0)
		{
			currentPosition = _currentPosition;
			_currentPosition = _stack[_stack.Count - 1];
			_stack.RemoveAt(_stack.Count - 1);
		}
		else
		{
			currentPosition = _currentPosition;
			_currentPosition = default;
		}
		if (_maxDepth.HasValue && Depth <= _maxDepth)
		{
			_hasExceededMaxDepth = false;
		}
		return currentPosition.Type;
	}

	private JsonContainerType Peek()
	{
		return _currentPosition.Type;
	}

	public abstract bool Read();

	public abstract int? ReadAsInt32();

	public abstract string ReadAsString();

	public abstract byte[] ReadAsBytes();

	public abstract decimal? ReadAsDecimal();

	public abstract DateTime? ReadAsDateTime();

	public abstract DateTimeOffset? ReadAsDateTimeOffset();

	internal virtual bool ReadInternal()
	{
		throw new NotImplementedException();
	}

	internal DateTimeOffset? ReadAsDateTimeOffsetInternal()
	{
		_readType = ReadType.ReadAsDateTimeOffset;
		do
		{
			if (!ReadInternal())
			{
				SetToken(JsonToken.None);
				return null;
			}
		}
		while (TokenType == JsonToken.Comment);
		if (TokenType == JsonToken.Date)
		{
			if (Value is DateTime)
			{
				SetToken(JsonToken.Date, new DateTimeOffset((DateTime)Value));
			}
			return (DateTimeOffset)Value;
		}
		if (TokenType == JsonToken.Null)
		{
			return null;
		}
		if (TokenType == JsonToken.String)
		{
			string text = (string)Value;
			if (string.IsNullOrEmpty(text))
			{
				SetToken(JsonToken.Null);
				return null;
			}
			if (DateTimeOffset.TryParse(text, Culture, DateTimeStyles.RoundtripKind, out var result))
			{
				SetToken(JsonToken.Date, result);
				return result;
			}
			throw JsonReaderException.Create(this, "Could not convert string to DateTimeOffset: {0}.".FormatWith(CultureInfo.InvariantCulture, Value));
		}
		if (TokenType == JsonToken.EndArray)
		{
			return null;
		}
		throw JsonReaderException.Create(this, "Error reading date. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
	}

	internal byte[] ReadAsBytesInternal()
	{
		_readType = ReadType.ReadAsBytes;
		do
		{
			if (!ReadInternal())
			{
				SetToken(JsonToken.None);
				return null;
			}
		}
		while (TokenType == JsonToken.Comment);
		if (IsWrappedInTypeObject())
		{
			byte[] array = ReadAsBytes();
			ReadInternal();
			SetToken(JsonToken.Bytes, array);
			return array;
		}
		if (TokenType == JsonToken.String)
		{
			string text = (string)Value;
			byte[] value = ((text.Length == 0) ? new byte[0] : Convert.FromBase64String(text));
			SetToken(JsonToken.Bytes, value);
		}
		if (TokenType == JsonToken.Null)
		{
			return null;
		}
		if (TokenType == JsonToken.Bytes)
		{
			return (byte[])Value;
		}
		if (TokenType == JsonToken.StartArray)
		{
			List<byte> list = new List<byte>();
			while (ReadInternal())
			{
				switch (TokenType)
				{
				case JsonToken.Integer:
					list.Add(Convert.ToByte(Value, CultureInfo.InvariantCulture));
					break;
				case JsonToken.EndArray:
				{
					byte[] array2 = list.ToArray();
					SetToken(JsonToken.Bytes, array2);
					return array2;
				}
				default:
					throw JsonReaderException.Create(this, "Unexpected token when reading bytes: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
				case JsonToken.Comment:
					break;
				}
			}
			throw JsonReaderException.Create(this, "Unexpected end when reading bytes.");
		}
		if (TokenType == JsonToken.EndArray)
		{
			return null;
		}
		throw JsonReaderException.Create(this, "Error reading bytes. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
	}

	internal decimal? ReadAsDecimalInternal()
	{
		_readType = ReadType.ReadAsDecimal;
		do
		{
			if (!ReadInternal())
			{
				SetToken(JsonToken.None);
				return null;
			}
		}
		while (TokenType == JsonToken.Comment);
		if (TokenType == JsonToken.Integer || TokenType == JsonToken.Float)
		{
			if (!(Value is decimal))
			{
				SetToken(JsonToken.Float, Convert.ToDecimal(Value, CultureInfo.InvariantCulture));
			}
			return (decimal)Value;
		}
		if (TokenType == JsonToken.Null)
		{
			return null;
		}
		if (TokenType == JsonToken.String)
		{
			string text = (string)Value;
			if (string.IsNullOrEmpty(text))
			{
				SetToken(JsonToken.Null);
				return null;
			}
			if (decimal.TryParse(text, NumberStyles.Number, Culture, out var result))
			{
				SetToken(JsonToken.Float, result);
				return result;
			}
			throw JsonReaderException.Create(this, "Could not convert string to decimal: {0}.".FormatWith(CultureInfo.InvariantCulture, Value));
		}
		if (TokenType == JsonToken.EndArray)
		{
			return null;
		}
		throw JsonReaderException.Create(this, "Error reading decimal. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
	}

	internal int? ReadAsInt32Internal()
	{
		_readType = ReadType.ReadAsInt32;
		do
		{
			if (!ReadInternal())
			{
				SetToken(JsonToken.None);
				return null;
			}
		}
		while (TokenType == JsonToken.Comment);
		if (TokenType == JsonToken.Integer || TokenType == JsonToken.Float)
		{
			if (!(Value is int))
			{
				SetToken(JsonToken.Integer, Convert.ToInt32(Value, CultureInfo.InvariantCulture));
			}
			return (int)Value;
		}
		if (TokenType == JsonToken.Null)
		{
			return null;
		}
		if (TokenType == JsonToken.String)
		{
			string text = (string)Value;
			if (string.IsNullOrEmpty(text))
			{
				SetToken(JsonToken.Null);
				return null;
			}
			if (int.TryParse(text, NumberStyles.Integer, Culture, out var result))
			{
				SetToken(JsonToken.Integer, result);
				return result;
			}
			throw JsonReaderException.Create(this, "Could not convert string to integer: {0}.".FormatWith(CultureInfo.InvariantCulture, Value));
		}
		if (TokenType == JsonToken.EndArray)
		{
			return null;
		}
		throw JsonReaderException.Create(this, "Error reading integer. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
	}

	internal string ReadAsStringInternal()
	{
		_readType = ReadType.ReadAsString;
		do
		{
			if (!ReadInternal())
			{
				SetToken(JsonToken.None);
				return null;
			}
		}
		while (TokenType == JsonToken.Comment);
		if (TokenType == JsonToken.String)
		{
			return (string)Value;
		}
		if (TokenType == JsonToken.Null)
		{
			return null;
		}
		if (IsPrimitiveToken(TokenType) && Value != null)
		{
			string text;
			if (ConvertUtils.IsConvertible(Value))
			{
				text = ConvertUtils.ToConvertible(Value).ToString(Culture);
			}
			else
			{
				text = ((!(Value is IFormattable)) ? Value.ToString() : ((IFormattable)Value).ToString(null, Culture));
			}
			SetToken(JsonToken.String, text);
			return text;
		}
		if (TokenType == JsonToken.EndArray)
		{
			return null;
		}
		throw JsonReaderException.Create(this, "Error reading string. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
	}

	internal DateTime? ReadAsDateTimeInternal()
	{
		_readType = ReadType.ReadAsDateTime;
		do
		{
			if (!ReadInternal())
			{
				SetToken(JsonToken.None);
				return null;
			}
		}
		while (TokenType == JsonToken.Comment);
		if (TokenType == JsonToken.Date)
		{
			return (DateTime)Value;
		}
		if (TokenType == JsonToken.Null)
		{
			return null;
		}
		if (TokenType == JsonToken.String)
		{
			string text = (string)Value;
			if (string.IsNullOrEmpty(text))
			{
				SetToken(JsonToken.Null);
				return null;
			}
			if (DateTime.TryParse(text, Culture, DateTimeStyles.RoundtripKind, out var result))
			{
				result = JsonConvert.EnsureDateTime(result, DateTimeZoneHandling);
				SetToken(JsonToken.Date, result);
				return result;
			}
			throw JsonReaderException.Create(this, "Could not convert string to DateTime: {0}.".FormatWith(CultureInfo.InvariantCulture, Value));
		}
		if (TokenType == JsonToken.EndArray)
		{
			return null;
		}
		throw JsonReaderException.Create(this, "Error reading date. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, TokenType));
	}

	private bool IsWrappedInTypeObject()
	{
		_readType = ReadType.Read;
		if (TokenType == JsonToken.StartObject)
		{
			if (!ReadInternal())
			{
				throw JsonReaderException.Create(this, "Unexpected end when reading bytes.");
			}
			if (Value.ToString() == "$type")
			{
				ReadInternal();
				if (Value != null && Value.ToString().StartsWith("System.Byte[]"))
				{
					ReadInternal();
					if (Value.ToString() == "$value")
					{
						return true;
					}
				}
			}
			throw JsonReaderException.Create(this, "Error reading bytes. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, JsonToken.StartObject));
		}
		return false;
	}

	public void Skip()
	{
		if (TokenType == JsonToken.PropertyName)
		{
			Read();
		}
		if (IsStartToken(TokenType))
		{
			int depth = Depth;
			while (Read() && depth < Depth)
			{
			}
		}
	}

	protected void SetToken(JsonToken newToken)
	{
		SetToken(newToken, null);
	}

	protected void SetToken(JsonToken newToken, object value)
	{
		_tokenType = newToken;
		_value = value;
		switch (newToken)
		{
		case JsonToken.StartObject:
			_currentState = State.ObjectStart;
			Push(JsonContainerType.Object);
			break;
		case JsonToken.StartArray:
			_currentState = State.ArrayStart;
			Push(JsonContainerType.Array);
			break;
		case JsonToken.StartConstructor:
			_currentState = State.ConstructorStart;
			Push(JsonContainerType.Constructor);
			break;
		case JsonToken.EndObject:
			ValidateEnd(JsonToken.EndObject);
			break;
		case JsonToken.EndArray:
			ValidateEnd(JsonToken.EndArray);
			break;
		case JsonToken.EndConstructor:
			ValidateEnd(JsonToken.EndConstructor);
			break;
		case JsonToken.PropertyName:
			_currentState = State.Property;
			_currentPosition.PropertyName = (string)value;
			break;
		case JsonToken.Raw:
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Null:
		case JsonToken.Undefined:
		case JsonToken.Date:
		case JsonToken.Bytes:
			_currentState = ((Peek() != JsonContainerType.None) ? State.PostValue : State.Finished);
			UpdateScopeWithFinishedValue();
			break;
		case JsonToken.Comment:
			break;
		}
	}

	private void UpdateScopeWithFinishedValue()
	{
		if (_currentPosition.HasIndex)
		{
			_currentPosition.Position++;
		}
	}

	private void ValidateEnd(JsonToken endToken)
	{
		JsonContainerType jsonContainerType = Pop();
		if (GetTypeForCloseToken(endToken) != jsonContainerType)
		{
			throw JsonReaderException.Create(this, "JsonToken {0} is not valid for closing JsonType {1}.".FormatWith(CultureInfo.InvariantCulture, endToken, jsonContainerType));
		}
		_currentState = ((Peek() != JsonContainerType.None) ? State.PostValue : State.Finished);
	}

	protected void SetStateBasedOnCurrent()
	{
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
			_currentState = State.Constructor;
			break;
		case JsonContainerType.None:
			_currentState = State.Finished;
			break;
		default:
			throw JsonReaderException.Create(this, "While setting the reader state back to current object an unexpected JsonType was encountered: {0}".FormatWith(CultureInfo.InvariantCulture, jsonContainerType));
		}
	}

	internal static bool IsPrimitiveToken(JsonToken token)
	{
		switch (token)
		{
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Null:
		case JsonToken.Undefined:
		case JsonToken.Date:
		case JsonToken.Bytes:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsStartToken(JsonToken token)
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

	private JsonContainerType GetTypeForCloseToken(JsonToken token)
	{
		return token switch
		{
			JsonToken.EndObject => JsonContainerType.Object, 
			JsonToken.EndArray => JsonContainerType.Array, 
			JsonToken.EndConstructor => JsonContainerType.Constructor, 
			_ => throw JsonReaderException.Create(this, "Not a valid close JsonToken: {0}".FormatWith(CultureInfo.InvariantCulture, token)), 
		};
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_currentState != State.Closed && disposing)
		{
			Close();
		}
	}

	public virtual void Close()
	{
		_currentState = State.Closed;
		_tokenType = JsonToken.None;
		_value = null;
	}
}
