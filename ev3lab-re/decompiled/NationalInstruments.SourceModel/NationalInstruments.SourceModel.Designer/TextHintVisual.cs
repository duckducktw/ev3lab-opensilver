using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Designer;

public partial class TextHintVisual : Grid
{


	public string Hint
	{
		get
		{
			return _text.Text;
		}
		set
		{
			_text.Text = value;
		}
	}

	public TextHintVisual()
	{
		InitializeComponent();
	}

}
