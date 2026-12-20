using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq;

public abstract class JToken : IJEnumerable<JToken>, IEnumerable<JToken>, IEnumerable, IJsonLineInfo, IDynamicMetaObjectProvider
{
	private JContainer _parent;

	private JToken _previous;

	private JToken _next;

	private static JTokenEqualityComparer _equalityComparer;

	private int? _lineNumber;

	private int? _linePosition;

	private static readonly JTokenType[] BooleanTypes = new JTokenType[6]
	{
		JTokenType.Integer,
		JTokenType.Float,
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw,
		JTokenType.Boolean
	};

	private static readonly JTokenType[] NumberTypes = new JTokenType[6]
	{
		JTokenType.Integer,
		JTokenType.Float,
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw,
		JTokenType.Boolean
	};

	private static readonly JTokenType[] StringTypes = new JTokenType[11]
	{
		JTokenType.Date,
		JTokenType.Integer,
		JTokenType.Float,
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw,
		JTokenType.Boolean,
		JTokenType.Bytes,
		JTokenType.Guid,
		JTokenType.TimeSpan,
		JTokenType.Uri
	};

	private static readonly JTokenType[] GuidTypes = new JTokenType[4]
	{
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw,
		JTokenType.Guid
	};

	private static readonly JTokenType[] TimeSpanTypes = new JTokenType[4]
	{
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw,
		JTokenType.TimeSpan
	};

	private static readonly JTokenType[] UriTypes = new JTokenType[4]
	{
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw,
		JTokenType.Uri
	};

	private static readonly JTokenType[] CharTypes = new JTokenType[5]
	{
		JTokenType.Integer,
		JTokenType.Float,
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw
	};

	private static readonly JTokenType[] DateTimeTypes = new JTokenType[4]
	{
		JTokenType.Date,
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw
	};

	private static readonly JTokenType[] BytesTypes = new JTokenType[4]
	{
		JTokenType.Bytes,
		JTokenType.String,
		JTokenType.Comment,
		JTokenType.Raw
	};

	public static JTokenEqualityComparer EqualityComparer
	{
		get
		{
			if (_equalityComparer == null)
			{
				_equalityComparer = new JTokenEqualityComparer();
			}
			return _equalityComparer;
		}
	}

	public JContainer Parent
	{
		[DebuggerStepThrough]
		get
		{
			return _parent;
		}
		internal set
		{
			_parent = value;
		}
	}

	public JToken Root
	{
		get
		{
			JContainer parent = Parent;
			if (parent == null)
			{
				return this;
			}
			while (parent.Parent != null)
			{
				parent = parent.Parent;
			}
			return parent;
		}
	}

	public abstract JTokenType Type { get; }

	public abstract bool HasValues { get; }

	public JToken Next
	{
		get
		{
			return _next;
		}
		internal set
		{
			_next = value;
		}
	}

	public JToken Previous
	{
		get
		{
			return _previous;
		}
		internal set
		{
			_previous = value;
		}
	}

	public virtual JToken this[object key]
	{
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, GetType()));
		}
		set
		{
			throw new InvalidOperationException("Cannot set child value on {0}.".FormatWith(CultureInfo.InvariantCulture, GetType()));
		}
	}

	public virtual JToken First
	{
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, GetType()));
		}
	}

	public virtual JToken Last
	{
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, GetType()));
		}
	}

	IJEnumerable<JToken> IJEnumerable<JToken>.this[object key] => this[key];

	int IJsonLineInfo.LineNumber => _lineNumber ?? 0;

	int IJsonLineInfo.LinePosition => _linePosition ?? 0;

	internal abstract JToken CloneToken();

	internal abstract bool DeepEquals(JToken node);

	public static bool DeepEquals(JToken t1, JToken t2)
	{
		if (t1 != t2)
		{
			if (t1 != null && t2 != null)
			{
				return t1.DeepEquals(t2);
			}
			return false;
		}
		return true;
	}

	internal JToken()
	{
	}

	public void AddAfterSelf(object content)
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		int num = _parent.IndexOfItem(this);
		_parent.AddInternal(num + 1, content, skipParentCheck: false);
	}

	public void AddBeforeSelf(object content)
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		int index = _parent.IndexOfItem(this);
		_parent.AddInternal(index, content, skipParentCheck: false);
	}

	public IEnumerable<JToken> Ancestors()
	{
		for (JToken parent = Parent; parent != null; parent = parent.Parent)
		{
			yield return parent;
		}
	}

	public IEnumerable<JToken> AfterSelf()
	{
		if (Parent != null)
		{
			for (JToken o = Next; o != null; o = o.Next)
			{
				yield return o;
			}
		}
	}

	public IEnumerable<JToken> BeforeSelf()
	{
		for (JToken o = Parent.First; o != this; o = o.Next)
		{
			yield return o;
		}
	}

	public virtual T Value<T>(object key)
	{
		JToken token = this[key];
		return token.Convert<JToken, T>();
	}

	public virtual JEnumerable<JToken> Children()
	{
		return JEnumerable<JToken>.Empty;
	}

	public JEnumerable<T> Children<T>() where T : JToken
	{
		return new JEnumerable<T>(Children().OfType<T>());
	}

	public virtual IEnumerable<T> Values<T>()
	{
		throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, GetType()));
	}

	public void Remove()
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		_parent.RemoveItem(this);
	}

	public void Replace(JToken value)
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		_parent.ReplaceItem(this, value);
	}

	public abstract void WriteTo(JsonWriter writer, params JsonConverter[] converters);

	public override string ToString()
	{
		return ToString(Formatting.Indented, new JsonConverter[0]);
	}

	public string ToString(Formatting formatting, params JsonConverter[] converters)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter);
		jsonTextWriter.Formatting = formatting;
		WriteTo(jsonTextWriter, converters);
		return stringWriter.ToString();
	}

	private static JValue EnsureValue(JToken value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value is JProperty)
		{
			value = ((JProperty)value).Value;
		}
		return value as JValue;
	}

	private static string GetType(JToken token)
	{
		ValidationUtils.ArgumentNotNull(token, "token");
		if (token is JProperty)
		{
			token = ((JProperty)token).Value;
		}
		return token.Type.ToString();
	}

	private static bool ValidateToken(JToken o, JTokenType[] validTypes, bool nullable)
	{
		if (Array.IndexOf(validTypes, o.Type) == -1)
		{
			if (nullable)
			{
				if (o.Type != JTokenType.Null)
				{
					return o.Type == JTokenType.Undefined;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public static explicit operator bool(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, BooleanTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Boolean.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToBoolean(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator DateTimeOffset(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, DateTimeTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to DateTimeOffset.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value is DateTimeOffset)
		{
			return (DateTimeOffset)jValue.Value;
		}
		if (jValue.Value is string)
		{
			return DateTimeOffset.Parse((string)jValue.Value);
		}
		return new DateTimeOffset(Convert.ToDateTime(jValue.Value, CultureInfo.InvariantCulture));
	}

	public static explicit operator bool?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, BooleanTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Boolean.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToBoolean(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator long(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Int64.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToInt64(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator DateTime?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, DateTimeTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to DateTime.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToDateTime(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator DateTimeOffset?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, DateTimeTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to DateTimeOffset.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		if (jValue.Value is DateTimeOffset)
		{
			return (DateTimeOffset?)jValue.Value;
		}
		if (jValue.Value is string)
		{
			return DateTimeOffset.Parse((string)jValue.Value);
		}
		return new DateTimeOffset(Convert.ToDateTime(jValue.Value, CultureInfo.InvariantCulture));
	}

	public static explicit operator decimal?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Decimal.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToDecimal(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator double?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Double.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToDouble(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator char?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, CharTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Char.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToChar(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator int(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Int32.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToInt32(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator short(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Int16.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToInt16(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator ushort(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to UInt16.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToUInt16(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator char(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, CharTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Char.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToChar(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator byte(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Byte.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToByte(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator int?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Int32.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToInt32(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator short?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Int16.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToInt16(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator ushort?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to UInt16.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToUInt16(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator byte?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Byte.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToByte(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator DateTime(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, DateTimeTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to DateTime.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToDateTime(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator long?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Int64.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToInt64(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator float?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Single.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToSingle(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator decimal(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Decimal.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToDecimal(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator uint?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to UInt32.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToUInt32(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator ulong?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to UInt64.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return Convert.ToUInt64(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator double(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Double.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToDouble(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator float(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Single.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToSingle(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator string(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, StringTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to String.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		if (jValue.Value is byte[])
		{
			return Convert.ToBase64String((byte[])jValue.Value);
		}
		return Convert.ToString(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator uint(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to UInt32.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToUInt32(jValue.Value, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static explicit operator ulong(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, NumberTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to UInt64.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		return Convert.ToUInt64(jValue.Value, CultureInfo.InvariantCulture);
	}

	public static explicit operator byte[](JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, BytesTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to byte array.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value is string)
		{
			return Convert.FromBase64String(Convert.ToString(jValue.Value, CultureInfo.InvariantCulture));
		}
		return (byte[])jValue.Value;
	}

	public static explicit operator Guid(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, GuidTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to Guid.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (!(jValue.Value is Guid))
		{
			return new Guid(Convert.ToString(jValue.Value, CultureInfo.InvariantCulture));
		}
		return (Guid)jValue.Value;
	}

	public static explicit operator Guid?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, GuidTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Guid.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return (jValue.Value is Guid) ? ((Guid)jValue.Value) : new Guid(Convert.ToString(jValue.Value, CultureInfo.InvariantCulture));
	}

	public static explicit operator TimeSpan(JToken value)
	{
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, TimeSpanTypes, nullable: false))
		{
			throw new ArgumentException("Can not convert {0} to TimeSpan.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (!(jValue.Value is TimeSpan))
		{
			return ConvertUtils.ParseTimeSpan(Convert.ToString(jValue.Value, CultureInfo.InvariantCulture));
		}
		return (TimeSpan)jValue.Value;
	}

	public static explicit operator TimeSpan?(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, TimeSpanTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to TimeSpan.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		return (jValue.Value is TimeSpan) ? ((TimeSpan)jValue.Value) : ConvertUtils.ParseTimeSpan(Convert.ToString(jValue.Value, CultureInfo.InvariantCulture));
	}

	public static explicit operator Uri(JToken value)
	{
		if (value == null)
		{
			return null;
		}
		JValue jValue = EnsureValue(value);
		if (jValue == null || !ValidateToken(jValue, UriTypes, nullable: true))
		{
			throw new ArgumentException("Can not convert {0} to Uri.".FormatWith(CultureInfo.InvariantCulture, GetType(value)));
		}
		if (jValue.Value == null)
		{
			return null;
		}
		if (!(jValue.Value is Uri))
		{
			return new Uri(Convert.ToString(jValue.Value, CultureInfo.InvariantCulture));
		}
		return (Uri)jValue.Value;
	}

	public static implicit operator JToken(bool value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(DateTimeOffset value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(bool? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(long value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(DateTime? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(DateTimeOffset? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(decimal? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(double? value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(short value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(ushort value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(int value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(int? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(DateTime value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(long? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(float? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(decimal value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(short? value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(ushort? value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(uint? value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(ulong? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(double value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(float value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(string value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(uint value)
	{
		return new JValue(value);
	}

	[CLSCompliant(false)]
	public static implicit operator JToken(ulong value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(byte[] value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(Uri value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(TimeSpan value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(TimeSpan? value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(Guid value)
	{
		return new JValue(value);
	}

	public static implicit operator JToken(Guid? value)
	{
		return new JValue(value);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<JToken>)this).GetEnumerator();
	}

	IEnumerator<JToken> IEnumerable<JToken>.GetEnumerator()
	{
		return Children().GetEnumerator();
	}

	internal abstract int GetDeepHashCode();

	public JsonReader CreateReader()
	{
		return new JTokenReader(this);
	}

	internal static JToken FromObjectInternal(object o, JsonSerializer jsonSerializer)
	{
		ValidationUtils.ArgumentNotNull(o, "o");
		ValidationUtils.ArgumentNotNull(jsonSerializer, "jsonSerializer");
		using JTokenWriter jTokenWriter = new JTokenWriter();
		jsonSerializer.Serialize(jTokenWriter, o);
		return jTokenWriter.Token;
	}

	public static JToken FromObject(object o)
	{
		return FromObjectInternal(o, new JsonSerializer());
	}

	public static JToken FromObject(object o, JsonSerializer jsonSerializer)
	{
		return FromObjectInternal(o, jsonSerializer);
	}

	public T ToObject<T>()
	{
		return (T)ToObject(typeof(T));
	}

	public object ToObject(Type objectType)
	{
		return ToObject(objectType, isNullable: false);
	}

	private object ToObject(Type objectType, bool isNullable)
	{
		switch (ConvertUtils.GetTypeCode(objectType))
		{
		case TypeCode.Object:
			if (!isNullable && ReflectionUtils.IsNullableType(objectType))
			{
				return ToObject(Nullable.GetUnderlyingType(objectType), isNullable: true);
			}
			break;
		case TypeCode.Boolean:
			if (isNullable)
			{
				return (bool?)this;
			}
			return (bool)this;
		case TypeCode.Char:
			if (isNullable)
			{
				return (char?)this;
			}
			return (char)this;
		case TypeCode.SByte:
			if (isNullable)
			{
				return (sbyte?)(short?)this;
			}
			return (sbyte)(short)this;
		case TypeCode.Byte:
			if (isNullable)
			{
				return (byte?)this;
			}
			return (byte)this;
		case TypeCode.Int16:
			if (isNullable)
			{
				return (short?)this;
			}
			return (short)this;
		case TypeCode.UInt16:
			if (isNullable)
			{
				return (ushort?)this;
			}
			return (ushort)this;
		case TypeCode.Int32:
			if (isNullable)
			{
				return (int?)this;
			}
			return (int)this;
		case TypeCode.UInt32:
			if (isNullable)
			{
				return (uint?)this;
			}
			return (uint)this;
		case TypeCode.Int64:
			if (isNullable)
			{
				return (long?)this;
			}
			return (long)this;
		case TypeCode.UInt64:
			if (isNullable)
			{
				return (ulong?)this;
			}
			return (ulong)this;
		case TypeCode.Single:
			if (isNullable)
			{
				return (float?)this;
			}
			return (float)this;
		case TypeCode.Double:
			if (isNullable)
			{
				return (double?)this;
			}
			return (double)this;
		case TypeCode.Decimal:
			if (isNullable)
			{
				return (decimal?)this;
			}
			return (decimal)this;
		case TypeCode.DateTime:
			if (isNullable)
			{
				return (DateTime?)this;
			}
			return (DateTime)this;
		case TypeCode.String:
			return (string)this;
		}
		if ((object)objectType == typeof(DateTimeOffset))
		{
			if (isNullable)
			{
				return (DateTimeOffset?)this;
			}
			return (DateTimeOffset)this;
		}
		if ((object)objectType == typeof(Guid))
		{
			if (isNullable)
			{
				return (Guid?)this;
			}
			return (Guid)this;
		}
		if ((object)objectType == typeof(Uri))
		{
			return (Uri)this;
		}
		if ((object)objectType == typeof(TimeSpan))
		{
			if (isNullable)
			{
				return (TimeSpan?)this;
			}
			return (TimeSpan)this;
		}
		return ToObject(objectType, new JsonSerializer());
	}

	public T ToObject<T>(JsonSerializer jsonSerializer)
	{
		return (T)ToObject(typeof(T), jsonSerializer);
	}

	public object ToObject(Type objectType, JsonSerializer jsonSerializer)
	{
		ValidationUtils.ArgumentNotNull(jsonSerializer, "jsonSerializer");
		using JTokenReader reader = new JTokenReader(this);
		return jsonSerializer.Deserialize(reader, objectType);
	}

	public static JToken ReadFrom(JsonReader reader)
	{
		ValidationUtils.ArgumentNotNull(reader, "reader");
		if (reader.TokenType == JsonToken.None && !reader.Read())
		{
			throw JsonReaderException.Create(reader, "Error reading JToken from JsonReader.");
		}
		if (reader.TokenType == JsonToken.StartObject)
		{
			return JObject.Load(reader);
		}
		if (reader.TokenType == JsonToken.StartArray)
		{
			return JArray.Load(reader);
		}
		if (reader.TokenType == JsonToken.PropertyName)
		{
			return JProperty.Load(reader);
		}
		if (reader.TokenType == JsonToken.StartConstructor)
		{
			return JConstructor.Load(reader);
		}
		if (!JsonReader.IsStartToken(reader.TokenType))
		{
			return new JValue(reader.Value);
		}
		throw JsonReaderException.Create(reader, "Error reading JToken from JsonReader. Unexpected token: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
	}

	public static JToken Parse(string json)
	{
		JsonReader jsonReader = new JsonTextReader(new StringReader(json));
		JToken result = Load(jsonReader);
		if (jsonReader.Read() && jsonReader.TokenType != JsonToken.Comment)
		{
			throw JsonReaderException.Create(jsonReader, "Additional text found in JSON string after parsing content.");
		}
		return result;
	}

	public static JToken Load(JsonReader reader)
	{
		return ReadFrom(reader);
	}

	internal void SetLineInfo(IJsonLineInfo lineInfo)
	{
		if (lineInfo != null && lineInfo.HasLineInfo())
		{
			SetLineInfo(lineInfo.LineNumber, lineInfo.LinePosition);
		}
	}

	internal void SetLineInfo(int lineNumber, int linePosition)
	{
		_lineNumber = lineNumber;
		_linePosition = linePosition;
	}

	bool IJsonLineInfo.HasLineInfo()
	{
		if (_lineNumber.HasValue)
		{
			return _linePosition.HasValue;
		}
		return false;
	}

	public JToken SelectToken(string path)
	{
		return SelectToken(path, errorWhenNoMatch: false);
	}

	public JToken SelectToken(string path, bool errorWhenNoMatch)
	{
		JPath jPath = new JPath(path);
		return jPath.Evaluate(this, errorWhenNoMatch);
	}

	protected virtual DynamicMetaObject GetMetaObject(Expression parameter)
	{
		return new DynamicProxyMetaObject<JToken>(parameter, this, new DynamicProxy<JToken>(), dontFallbackFirst: true);
	}

	DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression parameter)
	{
		return GetMetaObject(parameter);
	}

	public JToken DeepClone()
	{
		return CloneToken();
	}
}
