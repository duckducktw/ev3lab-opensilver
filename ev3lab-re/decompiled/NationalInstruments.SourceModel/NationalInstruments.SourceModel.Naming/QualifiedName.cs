using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace NationalInstruments.SourceModel.Naming;

[SuppressMessage("Microsoft.Usage", "CA2218:OverrideGetHashCodeOnOverridingEquals", Justification = "It doesn't help")]
public sealed class QualifiedName : IEquatable<QualifiedName>, IEquatable<string>
{
	private readonly string[] _identifiers;

	public static readonly QualifiedName Empty = new QualifiedName();

	public static readonly QualifiedName Root = new QualifiedName(string.Empty);

	public bool IsAbsolute
	{
		get
		{
			if (_identifiers == null)
			{
				return false;
			}
			if (_identifiers.Length == 1 && string.IsNullOrEmpty(_identifiers[0]))
			{
				return true;
			}
			return string.IsNullOrEmpty(_identifiers[0]);
		}
	}

	public bool IsBranch
	{
		get
		{
			if (_identifiers == null)
			{
				return false;
			}
			return _identifiers.Length > 1;
		}
	}

	public bool IsLeaf
	{
		get
		{
			if (_identifiers == null)
			{
				return false;
			}
			return _identifiers.Length == 1;
		}
	}

	public bool HasTail
	{
		get
		{
			if (_identifiers == null)
			{
				return false;
			}
			return _identifiers.Length > 1;
		}
	}

	public string Head
	{
		get
		{
			if (_identifiers == null)
			{
				return string.Empty;
			}
			return _identifiers[0];
		}
	}

	public QualifiedName Tail
	{
		get
		{
			if (_identifiers == null || _identifiers.Length < 2)
			{
				return Empty;
			}
			string[] array = new string[_identifiers.Length - 1];
			Array.Copy(_identifiers, 1, array, 0, _identifiers.Length - 1);
			return new QualifiedName(array);
		}
	}

	public QualifiedName Branch
	{
		get
		{
			if (_identifiers == null || _identifiers.Length < 2)
			{
				return Empty;
			}
			string[] array = new string[_identifiers.Length - 1];
			Array.Copy(_identifiers, 0, array, 0, _identifiers.Length - 1);
			return new QualifiedName(array);
		}
	}

	public string Leaf
	{
		get
		{
			if (_identifiers == null)
			{
				return string.Empty;
			}
			return _identifiers[_identifiers.Length - 1];
		}
	}

	public IEnumerable<string> Identifiers
	{
		get
		{
			if (_identifiers == null)
			{
				yield break;
			}
			try
			{
				string[] identifiers = _identifiers;
				for (int i = 0; i < identifiers.Length; i++)
				{
					yield return identifiers[i];
				}
			}
			finally
			{
			}
		}
	}

	private QualifiedName()
	{
		_identifiers = null;
	}

	public QualifiedName(string[] identifiers)
		: this(identifiers, copyIdentifiers: true)
	{
	}

	public QualifiedName(string[] identifiers, bool copyIdentifiers)
	{
		if (identifiers == null)
		{
			throw new ArgumentNullException("identifiers");
		}
		if (identifiers.Length == 0)
		{
			throw new ArgumentException("cannot be zero length", "identifiers");
		}
		if (identifiers.Length == 1 && string.IsNullOrEmpty(identifiers[0]))
		{
			throw new ArgumentException("There can be only one Root QualifiedName", "identifiers");
		}
		if (copyIdentifiers)
		{
			_identifiers = new string[identifiers.Length];
			identifiers.CopyTo(_identifiers, 0);
		}
		else
		{
			_identifiers = identifiers;
		}
	}

	public QualifiedName(IEnumerable<string> identifiers)
	{
		if (identifiers == null)
		{
			throw new ArgumentNullException("identifiers");
		}
		if (!identifiers.Any())
		{
			throw new ArgumentException("cannot be zero length", "identifiers");
		}
		if (identifiers.Count() == 1 && string.IsNullOrEmpty(identifiers.ElementAt(0)))
		{
			throw new ArgumentException("There can be only one Root QualifiedName", "identifiers");
		}
		_identifiers = new string[identifiers.Count()];
		int num = 0;
		foreach (string identifier in identifiers)
		{
			_identifiers[num] = identifier;
			num++;
		}
	}

	public QualifiedName(string identifier)
	{
		if (string.IsNullOrEmpty(identifier) && Root != null)
		{
			throw new ArgumentException("Cannot create two root qualified identifiers", "identifier");
		}
		_identifiers = new string[1];
		_identifiers[0] = identifier;
	}

	public static string MakeTypeName(QualifiedName name)
	{
		if (name != null && !string.IsNullOrEmpty(name.ToString()))
		{
			string text = null;
			foreach (QualifiedName item in name.Split())
			{
				if (!string.IsNullOrEmpty(item.ToString()))
				{
					text = text + item.ToString() + ".";
				}
			}
			return text.Remove(text.Length - 1);
		}
		return null;
	}

	public static QualifiedName Join(QualifiedName[] names)
	{
		if (names == null)
		{
			throw new ArgumentNullException("names");
		}
		if (names.Length == 0)
		{
			return Empty;
		}
		if (names.Length == 1 && names[0] == Root)
		{
			return Root;
		}
		int num = 0;
		for (int i = 0; i < names.Length; i++)
		{
			if (names[i] == null)
			{
				throw new ArgumentException("One of the qualified names is null", "names");
			}
			if (names[i]._identifiers == null)
			{
				throw new ArgumentException("Cannot join roots", "names");
			}
			num += names[i]._identifiers.Length;
		}
		int num2 = 0;
		string[] array = new string[num];
		for (int j = 0; j < names.Length; j++)
		{
			for (int k = 0; k < names[j]._identifiers.Length; k++)
			{
				if (num2 > 0 && string.IsNullOrEmpty(names[j]._identifiers[k]))
				{
					throw new ArgumentException("Cannot join multiple roots", "names");
				}
			}
			names[j]._identifiers.CopyTo(array, num2);
			num2 += names[j]._identifiers.Length;
		}
		return new QualifiedName(array, copyIdentifiers: false);
	}

	public IEnumerable<QualifiedName> Split()
	{
		if (_identifiers == null || _identifiers.Length == 1)
		{
			return Enumerable.Repeat(this, 1);
		}
		return _identifiers.Select((string i) => (!string.IsNullOrEmpty(i)) ? new QualifiedName(i) : Root);
	}

	public QualifiedName Combine(string leaf)
	{
		if (string.IsNullOrEmpty(leaf))
		{
			throw new ArgumentNullException("leaf");
		}
		if (_identifiers == null)
		{
			return new QualifiedName(leaf);
		}
		string[] array = new string[_identifiers.Length + 1];
		_identifiers.CopyTo(array, 0);
		array[_identifiers.Length] = leaf;
		return new QualifiedName(array, copyIdentifiers: false);
	}

	public static QualifiedName Parse(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Root;
		}
		List<string> list = new List<string>();
		string text2 = text.Trim();
		if (text[text.Length - 1] == ' ' && text2[text2.Length - 1] == '\\')
		{
			text2 += ' ';
		}
		using StringReader stringReader = new StringReader(text2);
		StringBuilder stringBuilder = new StringBuilder();
		bool first = true;
		int num;
		while (true)
		{
			num = stringReader.Read();
			if (num == -1)
			{
				if (stringBuilder.Length > 0)
				{
					list.Add(stringBuilder.ToString());
				}
				if (list.Count > 0)
				{
					return new QualifiedName(list.ToArray());
				}
			}
			else
			{
				if ((ushort)num == 58)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder = new StringBuilder();
					first = true;
					continue;
				}
				if ((ushort)num == 92)
				{
					num = stringReader.Peek();
					if (num == -1)
					{
						throw new InvalidQualifiedNameException(string.Format(CultureInfo.CurrentCulture, "The identifier '{0}' should not end in '\\'", new object[1] { text }));
					}
					if (!IsEscapableChar(first, num))
					{
						throw new InvalidQualifiedNameException(string.Format(CultureInfo.CurrentCulture, "The character '{0}' should not be escaped with '\\' in '{1}'.", new object[2]
						{
							(char)num,
							text
						}));
					}
					num = stringReader.Read();
					stringBuilder.Append((char)num);
				}
				else
				{
					if (!IsIdentifierChar(first, num))
					{
						break;
					}
					stringBuilder.Append((char)num);
				}
			}
			first = false;
		}
		throw new InvalidQualifiedNameException(string.Format(CultureInfo.CurrentCulture, "The character '{0}' should be escaped with '\\'. in '{1}'", new object[2]
		{
			(char)num,
			text
		}));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	public static bool IsIdentifierChar(bool first, int c)
	{
		if (!first || (!char.IsLetter((char)c) && c != 95))
		{
			if (!first)
			{
				if (!char.IsLetterOrDigit((char)c))
				{
					return c == 95;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	public static bool IsEscapableChar(bool first, int c)
	{
		if (c != 58 && c != 92 && (first || char.IsLetterOrDigit((char)c) || c == 95))
		{
			if (first)
			{
				if (!char.IsLetter((char)c))
				{
					return c != 95;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		if (_identifiers == null)
		{
			return string.Empty;
		}
		if (_identifiers.Length == 1)
		{
			return _identifiers[0];
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_identifiers[0]);
		for (int i = 1; i < _identifiers.Length; i++)
		{
			stringBuilder.Append(':');
			stringBuilder.Append(_identifiers[i]);
		}
		return stringBuilder.ToString();
	}

	public string ToEncodedString()
	{
		if (_identifiers == null)
		{
			return string.Empty;
		}
		if (_identifiers.Length == 1)
		{
			return EncodeIdentifier(_identifiers[0]);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(EncodeIdentifier(_identifiers[0]));
		for (int i = 1; i < _identifiers.Length; i++)
		{
			stringBuilder.Append(':');
			stringBuilder.Append(EncodeIdentifier(_identifiers[i]));
		}
		return stringBuilder.ToString();
	}

	public static string EncodeIdentifier(string identifier)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (char c in identifier)
		{
			if (flag && (char.IsLetter(c) || c == '_'))
			{
				stringBuilder.Append(c);
			}
			else if (!flag && (char.IsLetterOrDigit(c) || c == '_'))
			{
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.Append("\\");
				stringBuilder.Append(c);
			}
			flag = false;
		}
		return stringBuilder.ToString();
	}

	public bool TryTrim(QualifiedName name, out QualifiedName remainingTail)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (IsLeaf)
		{
			remainingTail = Empty;
			return false;
		}
		if (name._identifiers == null)
		{
			remainingTail = Empty;
			return false;
		}
		if (name._identifiers.Length >= _identifiers.Length)
		{
			remainingTail = Empty;
			return false;
		}
		int num = 0;
		for (int i = 0; _identifiers[num].Equals(name._identifiers[i]); i++)
		{
			if (num + 1 == _identifiers.Length)
			{
				remainingTail = Empty;
				return false;
			}
			if (i + 1 == name._identifiers.Length)
			{
				int num2 = _identifiers.Length - (num + 1);
				string[] array = new string[num2];
				Array.Copy(_identifiers, num + 1, array, 0, num2);
				remainingTail = new QualifiedName(array, copyIdentifiers: false);
				return true;
			}
			num++;
		}
		remainingTail = Empty;
		return false;
	}

	public bool TryTrimLeaf(QualifiedName name, out QualifiedName remainingBranch)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (IsLeaf)
		{
			remainingBranch = Empty;
			return false;
		}
		if (name._identifiers.Length >= _identifiers.Length)
		{
			remainingBranch = Empty;
			return false;
		}
		int num = _identifiers.Length - 1;
		int num2 = name._identifiers.Length - 1;
		while (_identifiers[num].Equals(name._identifiers[num2]))
		{
			if (num == 0)
			{
				remainingBranch = Empty;
				return false;
			}
			if (num2 == 0)
			{
				int num3 = num;
				string[] array = new string[num3];
				Array.Copy(_identifiers, 0, array, 0, num3);
				if (array.Length == 1 && string.IsNullOrEmpty(array[0]))
				{
					remainingBranch = Root;
				}
				else
				{
					remainingBranch = new QualifiedName(array, copyIdentifiers: false);
				}
				return true;
			}
			num--;
			num2--;
		}
		remainingBranch = Empty;
		return false;
	}

	public QualifiedName Trim(QualifiedName name)
	{
		QualifiedName remainingTail = null;
		if (!TryTrim(name, out remainingTail))
		{
			throw new ArgumentException("Name cannot be trimmed from qualified name", "name");
		}
		return remainingTail;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override bool Equals(object obj)
	{
		if (obj is QualifiedName)
		{
			return Equals((QualifiedName)obj);
		}
		if (obj is string)
		{
			return Equals((string)obj);
		}
		return base.Equals(obj);
	}

	public bool Equals(QualifiedName other)
	{
		return TestEquality(other, StringComparison.Ordinal);
	}

	public bool TestEquality(QualifiedName other, StringComparison comparison)
	{
		if (other == null)
		{
			return false;
		}
		if (_identifiers == null && other._identifiers == null)
		{
			return true;
		}
		if (_identifiers == null || other._identifiers == null)
		{
			return false;
		}
		if (other._identifiers.Length == _identifiers.Length)
		{
			for (int i = 0; i < _identifiers.Length; i++)
			{
				if (!string.Equals(other._identifiers[i], _identifiers[i], comparison))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1820:TestForEmptyStringsUsingStringLength", Justification = "Empty is a valid string")]
	public bool Equals(string other)
	{
		if (_identifiers == null && string.IsNullOrEmpty(other))
		{
			return true;
		}
		if (_identifiers == null && !string.IsNullOrEmpty(other))
		{
			return false;
		}
		if (_identifiers.Length == 1)
		{
			return _identifiers[0].Equals(other);
		}
		return false;
	}

	public static string ToStringOrDefault(QualifiedName name)
	{
		if (name == null)
		{
			return string.Empty;
		}
		if (name == Empty)
		{
			return string.Empty;
		}
		return name.ToString();
	}

	public override int GetHashCode()
	{
		if (_identifiers == null)
		{
			return base.GetHashCode();
		}
		if (_identifiers.Length == 1)
		{
			return _identifiers[0].GetHashCode();
		}
		int num = 0;
		int num2 = 32 / _identifiers.Length;
		int bitMask = GetBitMask(num2);
		int num3;
		if (_identifiers.Length % 2 == 0)
		{
			num3 = bitMask & _identifiers[0].GetHashCode();
			num = 0;
		}
		else
		{
			int num4 = 32 - num2 * _identifiers.Length;
			num3 = GetBitMask(num4) & _identifiers[0].GetHashCode();
			num = num4 - num2;
		}
		for (int i = 1; i < _identifiers.Length; i++)
		{
			num3 |= (bitMask & _identifiers[i].GetHashCode()) << i * num2 + num;
		}
		return num3;
	}

	private static int GetBitMask(int bitSize)
	{
		uint num = (uint)(Math.Pow(2.0, bitSize) - 1.0);
		return (int)((num == uint.MaxValue) ? int.MaxValue : num);
	}

	public static bool operator ==(QualifiedName left, QualifiedName right)
	{
		if (object.ReferenceEquals(left, null) && object.ReferenceEquals(right, null))
		{
			return true;
		}
		if (object.ReferenceEquals(left, null) || object.ReferenceEquals(right, null))
		{
			return false;
		}
		if (object.ReferenceEquals(left, right))
		{
			return true;
		}
		return left.Equals(right);
	}

	public static bool operator !=(QualifiedName left, QualifiedName right)
	{
		return !(left == right);
	}
}
