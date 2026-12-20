using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;

namespace NationalInstruments.Shell;

public partial class OutputWindowControl : UserControl
{




	internal BlockCollection Blocks => _textBox.Blocks;

	private TextPointer ContentEnd => _textBox.ContentEnd;

	private TextPointer ContentStart => _textBox.ContentStart;

	public OutputWindowControl()
	{
		InitializeComponent();
		Clear();
	}

	internal void AddMessage(string message)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Paragraph val = new Paragraph();
		val.Inlines.Add(message);
		((PresentationFrameworkCollection<Block>)(object)Blocks).Add((Block)(object)val);
		_textBox.Selection.Select(_textBox.ContentEnd, _textBox.ContentEnd);
	}

	private void OnClear(object sender, RoutedEventArgs e)
	{
		Clear();
	}

	private void OnFindNext(object sender, RoutedEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!FindNext(_searchText.Text))
		{
			ResetSelectionToEnd();
			NIMessageBox.Show("Reached the end of the text");
		}
	}

	public void ResetSelectionToEnd()
	{
		_textBox.Selection.Select(ContentEnd, ContentEnd);
	}

	internal void Clear()
	{
		((PresentationFrameworkCollection<Block>)(object)Blocks).Clear();
	}

	internal bool FindNext(string searchText)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		if (searchText.Length == 0)
		{
			return true;
		}
		TextPointer val = _textBox.Selection.End;
		TextPointer nextInsertionPosition = ContentEnd.GetNextInsertionPosition((LogicalDirection)0);
		if (nextInsertionPosition == null || val.CompareTo(nextInsertionPosition) >= 0)
		{
			val = ContentStart;
		}
		foreach (Block item in (PresentationFrameworkCollection<Block>)(object)Blocks)
		{
			if (((TextElement)item).ContentEnd.CompareTo(val) >= 0)
			{
				Paragraph val2 = (Paragraph)item;
				Run val3 = (Run)((IEnumerable<Inline>)val2.Inlines).First();
				int num = 0;
				TextPointer val4 = ((TextElement)val3).ContentStart;
				while (val4.CompareTo(val) < 0)
				{
					val4 = val4.GetNextInsertionPosition((LogicalDirection)1);
					num++;
				}
				if (SelectTextInRun(searchText, val3, num, val4))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool SelectTextInRun(string searchText, Run run, int index, TextPointer currentPosition)
	{
		string text = run.Text;
		int num = text.IndexOf(searchText, index, StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			currentPosition = currentPosition.GetPositionAtOffset(num - index, (LogicalDirection)1);
			_textBox.Selection.Select(currentPosition, currentPosition.GetPositionAtOffset(searchText.Length, (LogicalDirection)1));
			((Control)_textBox).Focus();
			return true;
		}
		return false;
	}

}
