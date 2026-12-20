using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Markup;

namespace NationalInstruments.Controls.Converters;

[ContentProperty("Matches")]
public sealed class MatchedValueConverter : IValueConverter
{
	private readonly Collection<MatchPair> _matches = new Collection<MatchPair>();

	private readonly MatchPair _default = new MatchPair();

	private IValueMatcher _valueMatcher = EqualityMatcher.Default;

	public Collection<MatchPair> Matches => _matches;

	public object DefaultValue
	{
		get
		{
			return _default.Value;
		}
		set
		{
			_default.Value = value;
		}
	}

	public object DefaultResult
	{
		get
		{
			return _default.Result;
		}
		set
		{
			_default.Result = value;
		}
	}

	public IValueMatcher ValueMatcher
	{
		get
		{
			return _valueMatcher;
		}
		set
		{
			_valueMatcher = value ?? EqualityMatcher.Default;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IEnumerable<MatchPair> source = from match in Matches
			let target = match.GetConvertedValue(value)
			where ValueMatcher.IsMatch(value, target)
			select match;
		MatchPair matchPair = source.FirstOrDefault() ?? _default;
		return matchPair.GetConvertedResult(targetType);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IEnumerable<MatchPair> source = from match in Matches
			let target = match.GetConvertedResult(value)
			where ValueMatcher.IsMatch(value, target)
			select match;
		MatchPair matchPair = source.FirstOrDefault() ?? _default;
		return matchPair.GetConvertedValue(targetType);
	}
}
