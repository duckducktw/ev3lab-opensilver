using System.Globalization;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ValuePresenterArgs
{
	private readonly CultureInfo _culture;

	private readonly Brush _foreground;

	public CultureInfo Culture => _culture;

	public Brush Foreground => _foreground;

	public ValuePresenterArgs(CultureInfo culture)
		: this(culture, null)
	{
	}

	public ValuePresenterArgs(CultureInfo culture, Brush foreground)
	{
		culture.GuardParam("culture").NotNull();
		_culture = culture;
		_foreground = foreground;
	}
}
