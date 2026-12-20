using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class SearchStringFilterPredicate : IPropertyFilterPredicate
{
	private bool _caseSensitive;

	private string _searchString = string.Empty;

	private string _searchStringXForm;

	public bool CaseSensitive
	{
		get
		{
			return _caseSensitive;
		}
		set
		{
			if (_caseSensitive != value)
			{
				_caseSensitive = value;
				UpdateXFormString();
			}
		}
	}

	public string SearchString
	{
		get
		{
			return _searchString;
		}
		set
		{
			if (_searchString != value)
			{
				_searchString = value;
				UpdateXFormString();
			}
		}
	}

	private void UpdateXFormString()
	{
		if (!CaseSensitive)
		{
			_searchStringXForm = _searchString.ToLower(CultureInfo.CurrentCulture);
		}
		else
		{
			_searchStringXForm = _searchString;
		}
	}

	[SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "Silverlight doesn't support ToUpperInvariant yet")]
	public bool MatchesPredicate(PropertyEntry entry)
	{
		if (SearchString == null || SearchString.Length == 0)
		{
			return true;
		}
		string text = entry.PropertyName;
		if (!CaseSensitive)
		{
			text = text.ToLower(CultureInfo.InvariantCulture);
		}
		return text.Contains(_searchStringXForm);
	}
}
