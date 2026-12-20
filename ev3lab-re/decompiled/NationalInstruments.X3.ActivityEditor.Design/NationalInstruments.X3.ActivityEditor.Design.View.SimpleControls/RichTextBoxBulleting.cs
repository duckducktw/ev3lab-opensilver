using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public static class RichTextBoxBulleting
{
	private static Dictionary<BulletType, Tuple<string, char>> _bulletTypeToFontAndChar = new Dictionary<BulletType, Tuple<string, char>>
	{
		{
			BulletType.SmallFilledCircle,
			new Tuple<string, char>("Verdana", '•')
		},
		{
			BulletType.LargeFilledCircle,
			new Tuple<string, char>("Verdana", '●')
		},
		{
			BulletType.SmallEmptyCircle,
			new Tuple<string, char>("Verdana", '◦')
		},
		{
			BulletType.LargeEmptyCircle,
			new Tuple<string, char>("Verdana", '○')
		},
		{
			BulletType.SmallBlackSquare,
			new Tuple<string, char>("Verdana", '▪')
		},
		{
			BulletType.RightBlackArrow,
			new Tuple<string, char>("Verdana", '►')
		},
		{
			BulletType.SingleRightArrow,
			new Tuple<string, char>("Verdana", '›')
		},
		{
			BulletType.DoubleRightArrow,
			new Tuple<string, char>("Verdana", '»')
		},
		{
			BulletType.Lozenge,
			new Tuple<string, char>("Verdana", '◊')
		}
	};

	private static string _numberSeperator = ".";

	private static bool IsBullet(string s)
	{
		return Regex.IsMatch(s, "^•  ");
	}

	public static bool IsNumber(string s)
	{
		return Regex.IsMatch(s, "^[0-9]*" + Regex.Escape(_numberSeperator) + "  ");
	}

	public static void AddOrRemoveBullets(RichTextBox richTextBox, BulletType bulletType, X3LanguageProvider x3LanguageProvider)
	{
		List<Paragraph> paragraphsInSelection = RichTextBoxHelper.GetParagraphsInSelection(richTextBox);
		if (paragraphsInSelection.Count == 0)
		{
			return;
		}
		bool allParagraphsHadBullets = false;
		bool allParagraphsHadNumbers = false;
		RemoveBulletingOrNumbering(richTextBox, paragraphsInSelection, ref allParagraphsHadBullets, ref allParagraphsHadNumbers);
		if (bulletType == BulletType.Numbers)
		{
			if (!allParagraphsHadNumbers)
			{
				AddNumbering(richTextBox, paragraphsInSelection);
			}
		}
		else if (!allParagraphsHadBullets)
		{
			AddBulleting(richTextBox, paragraphsInSelection, bulletType, x3LanguageProvider);
		}
		richTextBox.Selection.Select(((TextElement)paragraphsInSelection[0]).ContentStart, ((TextElement)paragraphsInSelection[paragraphsInSelection.Count - 1]).ContentEnd);
	}

	private static void AddNumbering(RichTextBox richTextBox, List<Paragraph> paragraphsSelected)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		int num = 1;
		foreach (Paragraph item in paragraphsSelected)
		{
			richTextBox.Selection.Select(((TextElement)item).ContentStart, ((TextElement)item).ContentStart);
			TextSelection selection = richTextBox.Selection;
			Run val = new Run();
			val.Text = string.Empty + num + _numberSeperator + "  ";
			selection.X3Insert((TextElement)(object)val);
			num++;
		}
	}

	private static void AddBulleting(RichTextBox richTextBox, List<Paragraph> paragraphsSelected, BulletType bulletType, X3LanguageProvider x3LanguageProvider)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		foreach (Paragraph item in paragraphsSelected)
		{
			richTextBox.Selection.Select(((TextElement)item).ContentStart, ((TextElement)item).ContentStart);
			TextSelection selection = richTextBox.Selection;
			Run val = new Run();
			val.Text = "  ";
			selection.X3Insert((TextElement)(object)val);
			richTextBox.Selection.Select(((TextElement)item).ContentStart, ((TextElement)item).ContentStart);
			TextSelection selection2 = richTextBox.Selection;
			Run val2 = new Run();
			((TextElement)val2).FontFamily = new FontFamily(x3LanguageProvider.GetFontFamilyStringWithFallbacks(_bulletTypeToFontAndChar[bulletType].Item1));
			val2.Text = string.Empty + _bulletTypeToFontAndChar[bulletType].Item2;
			selection2.X3Insert((TextElement)(object)val2);
		}
	}

	private static void RemoveBulletingOrNumbering(RichTextBox richTextBox, List<Paragraph> paragraphsSelected, ref bool allParagraphsHadBullets, ref bool allParagraphsHadNumbers)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		int num = 0;
		int num2 = 0;
		foreach (Paragraph item in paragraphsSelected)
		{
			TextPointer val = WalkNInsertionPoints(((TextElement)item).ContentStart, 3);
			TextPointer val2 = WalkNInsertionPoints(((TextElement)item).ContentStart, 4);
			if (val == null || val.CompareTo(((TextElement)item).ElementEnd) >= 0)
			{
				continue;
			}
			richTextBox.Selection.Select(((TextElement)item).ContentStart, val);
			if (IsBullet(richTextBox.Selection.Text))
			{
				richTextBox.Selection.X3Insert((TextElement)new Run());
				num2++;
			}
			else if (val2 != null && val2.CompareTo(((TextElement)item).ElementEnd) < 0)
			{
				richTextBox.Selection.Select(((TextElement)item).ContentStart, val2);
				if (IsNumber(richTextBox.Selection.Text))
				{
					richTextBox.Selection.X3Insert((TextElement)new Run());
					num++;
				}
			}
		}
		allParagraphsHadBullets = num2 == paragraphsSelected.Count;
		allParagraphsHadNumbers = num == paragraphsSelected.Count;
	}

	private static TextPointer WalkNInsertionPoints(TextPointer textPointer, int n)
	{
		X3Log.DebugLog.Assert(n > 0, "Warning: WalkNInsertionPoints, n < 1");
		TextPointer val = textPointer;
		if (!val.IsAtInsertionPosition)
		{
			val = val.GetNextInsertionPosition((LogicalDirection)1);
		}
		for (int i = 0; i < n; i++)
		{
			if (val != null)
			{
				val = val.GetNextInsertionPosition((LogicalDirection)1);
				continue;
			}
			return null;
		}
		return val;
	}
}
