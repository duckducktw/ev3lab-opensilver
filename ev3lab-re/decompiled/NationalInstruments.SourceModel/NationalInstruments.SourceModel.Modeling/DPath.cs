using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace NationalInstruments.SourceModel.Modeling;

public class DPath
{
	private DPathStep _first;

	private DPath _rest;

	private bool _isAbsolutePath;

	public bool IsAbsolutePath => _isAbsolutePath;

	public DPath(bool isAbsolutePath, DPathStep firstStep, DPath restOfPath)
	{
		_isAbsolutePath = isAbsolutePath;
		_first = firstStep;
		_rest = restOfPath;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public DPath(bool isAbsolutePath, List<DPathStep> steps)
	{
		_first = steps.First();
		if (steps.Count > 1)
		{
			_rest = new DPath(isAbsolutePath: false, steps.Skip(1).ToList());
		}
		else
		{
			_rest = null;
		}
		_isAbsolutePath = isAbsolutePath;
	}

	public IEnumerable<Element> Matches(Element contextElement)
	{
		if (IsAbsolutePath)
		{
			contextElement = contextElement.GetSelfAndAncestors().Last();
		}
		foreach (Element match in _first.Matches(contextElement))
		{
			if (_rest != null)
			{
				foreach (Element item in _rest.Matches(match))
				{
					yield return item;
				}
			}
			else
			{
				yield return match;
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (IsAbsolutePath)
		{
			stringBuilder.Append("/");
		}
		stringBuilder.Append(_first.ToString());
		if (_rest != null)
		{
			stringBuilder.Append("/");
			stringBuilder.Append(_rest.ToString());
		}
		return stringBuilder.ToString();
	}

	public static DPath Parse(string path)
	{
		return LocationPathParser.ParseLocationPath(path);
	}

	public static DPath CreatePathBetweenElements(Element from, Element to)
	{
		Element commonAncestor = from.GetCommonAncestor(to);
		if (commonAncestor == null)
		{
			throw new ArgumentException("Given elements must have a common ancestor.");
		}
		List<DPathStep> list = new List<DPathStep>();
		DPathStep dPathStep = new DPathStep();
		dPathStep.Axis = DPathStepAxis.Ancestor;
		dPathStep.IsStrongType = true;
		dPathStep.TypeName = commonAncestor.GetType().Name;
		DPathStep item = dPathStep;
		list.Add(item);
		IEnumerable<Element> source = to.GetSelfAndAncestors().TakeWhile((Element e) => e != commonAncestor).Reverse();
		list.AddRange(source.Select((Element el) => new DPathStep
		{
			Axis = DPathStepAxis.Child,
			IsStrongType = true,
			TypeName = el.GetType().Name
		}));
		return new DPath(isAbsolutePath: false, list);
	}
}
