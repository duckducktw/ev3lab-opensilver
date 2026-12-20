using System.Windows.Media;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public struct ArrayElementDisplayableItem
{
	private readonly string _textToDisplay;

	private readonly Brush _background;

	public string TextToDisplay => _textToDisplay;

	public Brush Background => _background;

	public ArrayElementDisplayableItem(string text, Brush bg)
	{
		_textToDisplay = text;
		_background = bg;
	}

	public override bool Equals(object obj)
	{
		ArrayElementDisplayableItem? arrayElementDisplayableItem = obj as ArrayElementDisplayableItem?;
		if (!arrayElementDisplayableItem.HasValue)
		{
			return false;
		}
		if (_textToDisplay == arrayElementDisplayableItem.Value._textToDisplay)
		{
			return _background == arrayElementDisplayableItem.Value._background;
		}
		return false;
	}

	public bool Equals(ArrayElementDisplayableItem a)
	{
		if (_textToDisplay == a._textToDisplay)
		{
			return _background == a._background;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((object)_background).GetHashCode() ^ _textToDisplay.GetHashCode();
	}

	public static bool operator ==(ArrayElementDisplayableItem a, ArrayElementDisplayableItem b)
	{
		if (a._textToDisplay == b._textToDisplay)
		{
			return a._background == b._background;
		}
		return false;
	}

	public static bool operator !=(ArrayElementDisplayableItem a, ArrayElementDisplayableItem b)
	{
		return !(a == b);
	}
}
