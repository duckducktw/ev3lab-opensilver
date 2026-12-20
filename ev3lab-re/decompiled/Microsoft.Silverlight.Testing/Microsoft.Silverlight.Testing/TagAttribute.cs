using System;
using System.Globalization;
using System.Linq;
using Microsoft.Silverlight.Testing.Properties;

namespace Microsoft.Silverlight.Testing;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class TagAttribute : Attribute
{
	private static string[] ReservedWords = new string[1] { "All" };

	private static char[] ReservedCharacters = new char[6] { '+', '-', '*', '!', '(', ')' };

	public string Tag { get; private set; }

	public TagAttribute(string tag)
	{
		if (tag == null)
		{
			throw new ArgumentNullException("tag");
		}
		if (tag.Length == 0)
		{
			throw new ArgumentException(UnitTestMessage.TagAttribute_ctor_EmptyTag, "tag");
		}
		if (Enumerable.Contains(ReservedWords, tag, StringComparer.OrdinalIgnoreCase))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, UnitTestMessage.TagAttribute_ctor_ReservedTag, new object[1] { tag }), "tag");
		}
		int num = tag.IndexOfAny(ReservedCharacters);
		if (num >= 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, UnitTestMessage.TagAttribute_ctor_ReservedCharacter, new object[2]
			{
				tag,
				tag[num]
			}), "tag");
		}
		Tag = tag;
	}
}
