using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class TagManager
{
	private class ExpressionEvaluator
	{
		private const string Union = "+";

		private const string Intersection = "*";

		private const string Complement = "!";

		private const string Difference = "-";

		private const string All = "all";

		private static char[] InvalidCharacters = new char[7]
		{
			"+"[0],
			"*"[0],
			"!"[0],
			"-"[0],
			'(',
			')',
			'/'
		};

		private TagManager _owner;

		private string _tagExpression;

		private int _position;

		public static IEnumerable<ITestMethod> Evaluate(TagManager owner, string tagExpression)
		{
			return new ExpressionEvaluator(owner, tagExpression).Evaluate();
		}

		private ExpressionEvaluator(TagManager owner, string tagExpression)
		{
			if (tagExpression == null)
			{
				throw new ArgumentNullException("tagExpression");
			}
			if (tagExpression.Length == 0)
			{
				throw new ArgumentException(UnitTestMessage.TagManager_ExpressionEvaluator_EmptyTagExpression, "tagExpression");
			}
			_owner = owner;
			_tagExpression = tagExpression;
		}

		private void Match(string expected)
		{
			if (!TryMatch(expected))
			{
				throw new FormatException(string.Format(CultureInfo.CurrentCulture, UnitTestMessage.TagManager_ExpressionEvaluator_InvalidTagExpression, new object[3] { _tagExpression, expected, _position }));
			}
		}

		private bool TryMatch(string expected)
		{
			if (_position + expected.Length > _tagExpression.Length)
			{
				return false;
			}
			for (int i = 0; i < expected.Length; i++)
			{
				if (_tagExpression[i + _position] != expected[i])
				{
					return false;
				}
			}
			_position += expected.Length;
			return true;
		}

		private IEnumerable<ITestMethod> Evaluate()
		{
			IEnumerable<ITestMethod> result = ReadExpression();
			if (_position >= 0 && _position < _tagExpression.Length)
			{
				throw new FormatException(string.Format(CultureInfo.CurrentCulture, UnitTestMessage.TagManager_ExpressionEvaluator_ExpectedEndOfTagExpression, new object[2] { _tagExpression, _position }));
			}
			return result;
		}

		private IEnumerable<ITestMethod> ReadExpression()
		{
			return ReadExpression(ReadTerm());
		}

		private IEnumerable<ITestMethod> ReadExpression(IEnumerable<ITestMethod> term)
		{
			if (TryMatch("+"))
			{
				return ReadExpression(term.Union(ReadTerm()));
			}
			if (TryMatch("-"))
			{
				return ReadExpression(term.Except(ReadTerm()));
			}
			return term;
		}

		private IEnumerable<ITestMethod> ReadTerm()
		{
			return ReadTerm(ReadFactor());
		}

		private IEnumerable<ITestMethod> ReadTerm(IEnumerable<ITestMethod> factor)
		{
			if (TryMatch("*"))
			{
				return ReadTerm(factor.Intersect(ReadFactor()));
			}
			return factor;
		}

		private IEnumerable<ITestMethod> ReadFactor()
		{
			if (TryMatch("!"))
			{
				IEnumerable<ITestMethod> universe = _owner.Universe;
				return universe.Except(ReadFactor());
			}
			if (TryMatch("("))
			{
				IEnumerable<ITestMethod> result = ReadExpression();
				Match(")");
				return result;
			}
			return ReadTag();
		}

		private static List<ITestMethod> CreateEmptyList()
		{
			return new List<ITestMethod>();
		}

		private IEnumerable<ITestMethod> ReadTag()
		{
			int num = _tagExpression.IndexOfAny(InvalidCharacters, _position);
			if (num < 0)
			{
				num = _tagExpression.Length;
			}
			string text = _tagExpression.Substring(_position, num - _position);
			if (string.IsNullOrEmpty(text))
			{
				throw new FormatException(string.Format(CultureInfo.CurrentCulture, UnitTestMessage.TagManager_ExpressionEvaluator_ExpectedTag, new object[2] { _tagExpression, _position }));
			}
			_position = num;
			if (string.Compare(text, "all", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return new List<ITestMethod>(_owner.Universe);
			}
			if (!_owner._tagsToMethods.TryGetValue(text, out var value))
			{
				return CreateEmptyList();
			}
			return value;
		}
	}

	private class Tags : List<string>
	{
		public Tags()
		{
		}

		public Tags(IEnumerable<string> collection)
			: base(collection)
		{
		}

		public void Add(Attribute tag)
		{
			if (tag is TagAttribute tagAttribute && !Contains(tagAttribute.Tag))
			{
				Add(tagAttribute.Tag);
			}
		}
	}

	private const string PriorityTagPrefix = "Priority";

	private static readonly Type TagType = typeof(TagAttribute);

	private Tags _classTags;

	private Dictionary<ITestMethod, Tags> _methodTags;

	private Dictionary<string, List<ITestMethod>> _tagsToMethods;

	private Type _testClass;

	private List<ITestMethod> Universe { get; set; }

	public TagManager(Type test, IEnumerable<ITestMethod> methods)
	{
		_testClass = test;
		_classTags = new Tags();
		_methodTags = new Dictionary<ITestMethod, Tags>();
		_tagsToMethods = new Dictionary<string, List<ITestMethod>>();
		Universe = new List<ITestMethod>(methods);
		CreateClassTags(_testClass);
		foreach (ITestMethod method in methods)
		{
			CreateMethodTags(method);
		}
	}

	private void CreateClassTags(Type test)
	{
		_classTags.Add(test.FullName);
		_classTags.Add(test.Name);
		foreach (Attribute attribute in ReflectionUtility.GetAttributes(test, TagType))
		{
			_classTags.Add(attribute);
		}
	}

	private void CreateMethodTags(ITestMethod method)
	{
		MethodInfo method2 = method.Method;
		Tags tags = new Tags(_classTags);
		tags.Add(method2.Name);
		tags.Add(method2.ReflectedType.FullName + "." + method2.Name);
		tags.Add(method2.ReflectedType.Name + "." + method2.Name);
		if ((object)method2.ReflectedType != method2.DeclaringType)
		{
			tags.Add("Inherited");
		}
		foreach (Attribute attribute in ReflectionUtility.GetAttributes(method, TagType, inherit: false))
		{
			tags.Add(attribute);
		}
		if (method.Priority != null)
		{
			tags.Add("Priority" + method.Priority.ToString());
		}
		_methodTags.Add(method, tags);
		foreach (string item in tags)
		{
			if (!_tagsToMethods.TryGetValue(item, out var value))
			{
				value = new List<ITestMethod>();
				_tagsToMethods[item] = value;
			}
			value.Add(method);
		}
	}

	public IEnumerable<ITestMethod> EvaluateExpression(string tagExpression)
	{
		if (tagExpression == null)
		{
			throw new ArgumentNullException("tagExpression");
		}
		if (tagExpression.Length == 0)
		{
			throw new ArgumentException(UnitTestMessage.TagManager_ExpressionEvaluator_EmptyTagExpression, "tagExpression");
		}
		return ExpressionEvaluator.Evaluate(this, tagExpression);
	}
}
