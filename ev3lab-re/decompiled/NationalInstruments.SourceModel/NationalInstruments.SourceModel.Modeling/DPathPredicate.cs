using System.Globalization;
using System.Reflection;

namespace NationalInstruments.SourceModel.Modeling;

public class DPathPredicate
{
	public string PropertyName { get; set; }

	public object TestValue { get; set; }

	public virtual bool Match(Element el)
	{
		return el.GetType().GetProperty(PropertyName, BindingFlags.Instance | BindingFlags.Public)?.GetValue(el, null).Equals(TestValue) ?? true;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "@{0} = {1}", new object[2]
		{
			PropertyName ?? string.Empty,
			(TestValue is string) ? ("'" + TestValue.ToString() + "'") : TestValue.ToString()
		});
	}
}
