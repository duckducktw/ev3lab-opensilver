using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogAnnotation : DatalogGraphChild
{
	public const string TextPropertyName = "Text";

	private string _text;

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			if (value != _text)
			{
				string text = _text;
				_text = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Text", text, _text, (string d, TransactionItemCallbackReason _) =>
				{
					_text = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DatalogAnnotation()
		: base(0.5, 0.5)
	{
		GraphChildType = DatalogGraphChildType.Annotation;
		Title = Datalogging.CommentTitleText;
		Text = string.Empty;
	}
}
