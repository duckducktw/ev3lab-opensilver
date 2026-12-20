using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;

namespace NationalInstruments.SourceModel.Modeling;

public class DPathStep
{
	public DPathStepAxis Axis { get; set; }

	public string TypeName { get; set; }

	public bool IsStrongType { get; set; }

	public Collection<DPathPredicate> Predicates { get; private set; }

	public DPathStep()
	{
		Axis = DPathStepAxis.Child;
		Predicates = new Collection<DPathPredicate>();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "f", Justification = "TODO")]
	public DPath SelectMany(Func<DPathStep, DPathStep> f, Func<DPathStep, DPathStep, DPathStep> transform)
	{
		return new DPath(isAbsolutePath: false, this, new DPath(isAbsolutePath: false, transform(this, f(this)), null));
	}

	[SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "This method does not seem to exist in Silverlight.")]
	public override string ToString()
	{
		string text;
		if (Predicates.Any())
		{
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (DPathPredicate predicate in Predicates)
			{
				if (!flag)
				{
					stringBuilder.Append(" or ");
				}
				flag = false;
				stringBuilder.Append(predicate.ToString());
			}
			stringBuilder.Append("]");
			text = stringBuilder.ToString();
		}
		else
		{
			text = string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			(Axis == DPathStepAxis.Child) ? string.Empty : (StepAxisName(Axis) + "::"),
			IsStrongType ? TypeName : ("=" + TypeName),
			text
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "Lowercaseisexpectedinthiscase.")]
	private string StepAxisName(DPathStepAxis axis)
	{
		return axis switch
		{
			DPathStepAxis.AncestorOrSelf => "ancestor-or-self", 
			DPathStepAxis.DescendantOrSelf => "descendant-or-self", 
			_ => axis.ToString().ToLower(CultureInfo.InvariantCulture), 
		};
	}

	public IEnumerable<Element> Matches(Element contextElement)
	{
		Func<Element, bool> predicate = (Element e) => Match(e);
		List<Element> list = new List<Element>();
		if (Match(contextElement))
		{
			list.Add(contextElement);
		}
		List<Element> list2 = new List<Element>();
		if (Match(contextElement.Parent))
		{
			list2.Add(contextElement.Parent);
		}
		return Axis switch
		{
			DPathStepAxis.Child => contextElement.Children.Where(predicate), 
			DPathStepAxis.Descendant => contextElement.GetDescendantsDepthFirst(null).Where(predicate), 
			DPathStepAxis.DescendantOrSelf => list.Concat(contextElement.GetDescendantsDepthFirst(null).Where(predicate)), 
			DPathStepAxis.Parent => list2, 
			DPathStepAxis.Ancestor => contextElement.GetAncestors().Where(predicate), 
			DPathStepAxis.AncestorOrSelf => list.Concat(contextElement.GetAncestors().Where(predicate)), 
			DPathStepAxis.Self => list, 
			_ => Enumerable.Empty<Element>(), 
		};
	}

	private bool Match(Element e)
	{
		if (e == null)
		{
			return false;
		}
		bool flag;
		if (IsStrongType)
		{
			flag = e.GetType().Name == TypeName;
		}
		else
		{
			flag = false;
			Type type = e.GetType();
			while ((object)type != null)
			{
				if (type.Name == TypeName)
				{
					flag = true;
					break;
				}
				type = type.BaseType;
			}
		}
		bool flag2 = true;
		if (Predicates.Count > 0)
		{
			flag2 = false;
			foreach (DPathPredicate predicate in Predicates)
			{
				flag2 = flag2 || predicate.Match(e);
			}
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}
}
