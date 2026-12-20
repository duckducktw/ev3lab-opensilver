using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Threading;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public class X3RichTextBox : RichTextBox
{
	[Import(AllowDefault = true)]
	public ICopyPasteHelper CopyPasteHelper { get; set; }

	[Import]
	public RichTextBoxParser RichTextBoxParser { get; set; }

	[Import]
	public RichTextBoxGenerate RichTextBoxGenerate { get; set; }

	internal bool AllowNewLines { get; set; }

	internal RoutedEventHandler ButtonClickEventHandler { get; set; }

	internal RoutedEventHandler HyperlinkClickEventHandler { get; set; }

	public event EventHandler<EventArgs> ControlSPressed;

	private void RaiseControlSPressed()
	{
		if (ControlSPressed != null)
		{
			ControlSPressed(this, new EventArgs());
		}
	}

	public X3RichTextBox()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		AllowNewLines = true;
		((FrameworkElement)this).Loaded += X3RichTextBox_FirstLoaded;
	}

	private void X3RichTextBox_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= X3RichTextBox_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Invalid comparison between Unknown and I4
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Invalid comparison between Unknown and I4
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Invalid comparison between Unknown and I4
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Invalid comparison between Unknown and I4
		if (CopyPasteHelper == null)
		{
			base.OnKeyDown(e);
		}
		else if (((RichTextBox)this).IsReadOnly)
		{
			base.OnKeyDown(e);
		}
		else if (e.Key == System.Windows.Input.Key.Tab)
		{
			TextSelection selection = ((RichTextBox)this).Selection;
			Run val = new Run();
			val.Text = "   ";
			selection.X3Insert((TextElement)(object)val);
			e.Handled = true;
		}
		else if ((((int)Keyboard.Modifiers) & 2) == 2)
		{
			if (e.Key == System.Windows.Input.Key.S)
			{
				RaiseControlSPressed();
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.Z || e.Key == System.Windows.Input.Key.Y)
			{
				base.OnKeyDown(e);
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.B)
			{
				if (((RichTextBox)this).Selection.GetPropertyValue(Inline.FontWeightProperty) is FontWeight && (FontWeight)((RichTextBox)this).Selection.GetPropertyValue(Inline.FontWeightProperty) == FontWeights.Normal)
				{
					((RichTextBox)this).Selection.ApplyPropertyValue(Inline.FontWeightProperty, (object)FontWeights.Bold);
				}
				else
				{
					((RichTextBox)this).Selection.ApplyPropertyValue(Inline.FontWeightProperty, (object)FontWeights.Normal);
				}
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.I)
			{
				if (((RichTextBox)this).Selection.GetPropertyValue(Inline.FontStyleProperty) is FontStyle && (FontStyle)((RichTextBox)this).Selection.GetPropertyValue(Inline.FontStyleProperty) == FontStyles.Normal)
				{
					((RichTextBox)this).Selection.ApplyPropertyValue(Inline.FontStyleProperty, (object)FontStyles.Italic);
				}
				else
				{
					((RichTextBox)this).Selection.ApplyPropertyValue(Inline.FontStyleProperty, (object)FontStyles.Normal);
				}
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.U)
			{
				if (((RichTextBox)this).Selection.GetPropertyValue(Inline.TextDecorationsProperty) == null)
				{
					((RichTextBox)this).Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, (object)null);
				}
				else
				{
					((RichTextBox)this).Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, (object)null);
				}
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.C || e.Key == System.Windows.Input.Key.X)
			{
				CopyCut(e.Key == System.Windows.Input.Key.X);
				e.Handled = true;
			}
			else if (e.Key == System.Windows.Input.Key.V)
			{
				Paste();
				e.Handled = true;
			}
			else
			{
				base.OnKeyDown(e);
			}
		}
		else if (e.Key == System.Windows.Input.Key.Up || e.Key == System.Windows.Input.Key.Down || e.Key == System.Windows.Input.Key.Left || e.Key == System.Windows.Input.Key.Right)
		{
			base.OnKeyDown(e);
			e.Handled = true;
		}
		else
		{
			base.OnKeyDown(e);
		}
	}

	public void CopyCut(bool cut)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected Obj, but got Unknown
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected Obj, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		if (((RichTextBox)this).Selection == null || RichTextBoxGenerate == null)
		{
			return;
		}
		List<Block> list = new List<Block>();
		foreach (Paragraph item in (PresentationFrameworkCollection<Block>)(object)((RichTextBox)this).Blocks)
		{
			Paragraph val = item;
			if ((((TextElement)val).ContentStart.CompareTo(((RichTextBox)this).Selection.Start) >= 0 && ((TextElement)val).ContentStart.CompareTo(((RichTextBox)this).Selection.End) >= 0) || (((TextElement)val).ContentEnd.CompareTo(((RichTextBox)this).Selection.Start) <= 0 && ((TextElement)val).ContentEnd.CompareTo(((RichTextBox)this).Selection.End) <= 0))
			{
				continue;
			}
			Paragraph val2 = new Paragraph();
			list.Add((Block)(object)val2);
			foreach (Inline item2 in (PresentationFrameworkCollection<Inline>)(object)val.Inlines)
			{
				if (item2 is Run)
				{
					Run run = (Run)item2;
					if (((TextElement)item2).ContentStart.CompareTo(((RichTextBox)this).Selection.Start) >= 0 && ((TextElement)item2).ContentEnd.CompareTo(((RichTextBox)this).Selection.End) <= 0)
					{
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)run.MakeCopy());
					}
					else if ((object)((RichTextBox)this).Selection.Start.Parent == item2 && (object)((RichTextBox)this).Selection.End.Parent == item2)
					{
						Run val3 = run.MakeCopy();
						val3.Text = ((RichTextBox)this).Selection.Text;
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val3);
					}
					else if ((object)((RichTextBox)this).Selection.Start.Parent == item2)
					{
						Run val4 = run.MakeCopy();
						TextPointer end = ((RichTextBox)this).Selection.End;
						((RichTextBox)this).Selection.Select(((RichTextBox)this).Selection.Start, ((TextElement)item2).ContentEnd);
						val4.Text = ((RichTextBox)this).Selection.Text;
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val4);
						((RichTextBox)this).Selection.Select(((RichTextBox)this).Selection.Start, end);
					}
					else if ((object)((RichTextBox)this).Selection.End.Parent == item2)
					{
						Run val5 = run.MakeCopy();
						TextPointer start = ((RichTextBox)this).Selection.Start;
						((RichTextBox)this).Selection.Select(((TextElement)item2).ContentStart, ((RichTextBox)this).Selection.End);
						val5.Text = ((RichTextBox)this).Selection.Text;
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val5);
						((RichTextBox)this).Selection.Select(start, ((RichTextBox)this).Selection.End);
					}
				}
				else if (item2 is Hyperlink)
				{
					Hyperlink val6 = (Hyperlink)item2;
					Run val7 = (Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val6).Inlines)[0];
					if (((TextElement)val7).ContentStart.CompareTo(((RichTextBox)this).Selection.Start) >= 0 && ((TextElement)val7).ContentEnd.CompareTo(((RichTextBox)this).Selection.End) <= 0)
					{
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val6.MakeCopy());
					}
					else if ((object)((RichTextBox)this).Selection.Start.Parent == val7 && (object)((RichTextBox)this).Selection.End.Parent == val7)
					{
						Hyperlink val8 = val6.MakeCopy();
						((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val8).Inlines)[0]).Text = ((RichTextBox)this).Selection.Text;
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val8);
					}
					else if ((object)((RichTextBox)this).Selection.Start.Parent == val7)
					{
						Hyperlink val9 = val6.MakeCopy();
						TextPointer end2 = ((RichTextBox)this).Selection.End;
						((RichTextBox)this).Selection.Select(((RichTextBox)this).Selection.Start, ((TextElement)item2).ContentEnd);
						((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val9).Inlines)[0]).Text = ((RichTextBox)this).Selection.Text;
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val9);
						((RichTextBox)this).Selection.Select(((RichTextBox)this).Selection.Start, end2);
					}
					else if ((object)((RichTextBox)this).Selection.End.Parent == val7)
					{
						Hyperlink val10 = val6.MakeCopy();
						TextPointer start2 = ((RichTextBox)this).Selection.Start;
						((RichTextBox)this).Selection.Select(((TextElement)item2).ContentStart, ((RichTextBox)this).Selection.End);
						((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val10).Inlines)[0]).Text = ((RichTextBox)this).Selection.Text;
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val10);
						((RichTextBox)this).Selection.Select(start2, ((RichTextBox)this).Selection.End);
					}
				}
				else if (((TextElement)item2).ContentStart.CompareTo(((RichTextBox)this).Selection.Start) >= 0 && ((TextElement)item2).ContentEnd.CompareTo(((RichTextBox)this).Selection.End) <= 0)
				{
					if (item2 is LineBreak)
					{
						X3Log.DebugLog.Assert(condition: false, " There should not be any LineBreaks in activities.");
					}
					else if (item2 is InlineUIContainer)
					{
						_ = (InlineUIContainer)item2;
						InlineUIContainer val11 = ((InlineUIContainer)item2).MakeCopy();
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val11);
					}
				}
			}
		}
		string text = RichTextBoxGenerate.CreateActivityCopyPasteXml(list);
		Clipboard.SetText(text);
		if (cut && !((RichTextBox)this).IsReadOnly)
		{
			((RichTextBox)this).Selection.X3Insert((TextElement)new Run());
		}
	}

	public void Paste()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (!((RichTextBox)this).IsReadOnly)
		{
			CopyPasteHelper.GetClipboardContents(ClipboardCallback);
			((RichTextBox)this).IsReadOnly = true;
			DispatcherTimer val = new DispatcherTimer();
			val.Interval = TimeSpan.FromSeconds(5.0);
			val.Tick += PreventPermanentReadOnly_Tick;
			val.Start();
		}
	}

	private void PreventPermanentReadOnly_Tick(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DispatcherTimer val = (DispatcherTimer)sender;
		val.Tick -= PreventPermanentReadOnly_Tick;
		val.Stop();
		if (((RichTextBox)this).IsReadOnly)
		{
			((RichTextBox)this).IsReadOnly = false;
			Console.Error.WriteLine("The webserver is not returning Clipboard contents");
		}
	}

	private void ClipboardCallback(string clipboardDataType, string clipboardText)
	{
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Expected Obj, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Expected Obj, but got Unknown
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Invalid comparison between Unknown and I4
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected Obj, but got Unknown
		X3Log.DebugLog.Assert(ButtonClickEventHandler != null && HyperlinkClickEventHandler != null, "Warning: ClipboardCallback missing ButtonClickEventHandler or HyperlinkClickEventHandler");
		((RichTextBox)this).Selection.Text = string.Empty;
		ClipboardDataType clipboardDataType2 = ClipboardHelper.StringToClipboardDataTypeEnum(clipboardDataType);
		if (((RichTextBox)this).IsReadOnly)
		{
			((RichTextBox)this).IsReadOnly = false;
			MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
			switch (clipboardDataType2)
			{
			case ClipboardDataType.UnicodeText:
			case ClipboardDataType.Text:
			{
				List<Block> list3 = RichTextBoxParser.ParseCopyPasteXml(clipboardText);
				if (list3 == null)
				{
					Run val4 = new Run();
					val4.Text = clipboardText;
					InsertInline((Inline)(object)val4);
					break;
				}
				for (int i = 0; i < list3.Count; i++)
				{
					Paragraph paragraph = (Paragraph)list3[i];
					List<Inline> list4 = null;
					bool flag = i == 0;
					if (flag)
					{
						list4 = new List<Inline>();
						foreach (Inline item in (PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines)
						{
							list4.Add(item);
						}
						((PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines).Clear();
					}
					else if (((RichTextBox)this).Selection.X3Insert((TextElement)(object)paragraph))
					{
						((RichTextBox)this).Selection.Select(((TextElement)paragraph).ContentEnd, ((TextElement)paragraph).ContentEnd);
					}
					List<Inline> list5 = ((IEnumerable<Inline>)paragraph.Inlines).ToList();
					list5.ForEach((Inline a) =>
					{
						((PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines).Remove(a);
					});
					object obj2;
					if (!flag)
					{
						IEnumerable<Inline> enumerable = list5;
						obj2 = enumerable;
					}
					else
					{
						obj2 = list4;
					}
					IEnumerable<Inline> enumerable2 = (IEnumerable<Inline>)obj2;
					foreach (Inline item2 in enumerable2)
					{
						RichTextBoxHelper.TrySetupButton(item2, mediaDictionary, ButtonClickEventHandler);
						RichTextBoxHelper.TrySetupHyperlink(item2, HyperlinkClickEventHandler);
						RichTextBoxHelper.TrySetupInlineImageSource(item2, mediaDictionary);
						if (item2 is LineBreak)
						{
							TextPointer start = ((RichTextBox)this).Selection.Start;
							TextPointer end = ((RichTextBox)this).Selection.End;
							((RichTextBox)this).Selection.Select(((TextElement)item2).ElementStart, ((TextElement)item2).ElementEnd);
							if (AllowNewLines)
							{
								((RichTextBox)this).Selection.X3Insert((TextElement)new Paragraph());
							}
							else
							{
								((RichTextBox)this).Selection.X3Insert((TextElement)new Run());
							}
							((RichTextBox)this).Selection.Select(start, end);
							continue;
						}
						if (flag)
						{
							if (((RichTextBox)this).Selection.X3Insert((TextElement)(object)item2))
							{
								((RichTextBox)this).Selection.Select(((TextElement)item2).ContentEnd, ((TextElement)item2).ContentEnd);
							}
							continue;
						}
						if (!(item2 is Run))
						{
							if (((RichTextBox)this).Selection.X3Insert((TextElement)(object)item2))
							{
								((RichTextBox)this).Selection.Select(((TextElement)item2).ContentEnd, ((TextElement)item2).ContentEnd);
							}
							continue;
						}
						Run val5 = (Run)item2;
						if (AllowNewLines)
						{
							string[] array = val5.Text.Replace("\r\n", "\n").Replace("\r", "\n").Split(new char[1] { '\n' });
							if (array.Length > 1)
							{
								((RichTextBox)this).Selection.Select(((TextElement)item2).ElementStart, ((TextElement)item2).ElementEnd);
								for (int num = 0; num < array.Length - 1; num++)
								{
									Run val6 = val5.MakeCopy();
									val6.Text = array[num];
									((RichTextBox)this).Selection.X3Insert((TextElement)(object)val6);
									((RichTextBox)this).Selection.X3Insert((TextElement)new Paragraph());
								}
								val5.Text = array[^1];
								((RichTextBox)this).Selection.X3Insert((TextElement)(object)val5);
								((RichTextBox)this).Selection.Select(((TextElement)val5).ContentEnd, ((TextElement)val5).ContentEnd);
							}
							else
							{
								((RichTextBox)this).Selection.X3Insert((TextElement)(object)val5);
								((RichTextBox)this).Selection.Select(((TextElement)val5).ContentEnd, ((TextElement)val5).ContentEnd);
							}
						}
						else
						{
							val5.Text = val5.Text.Replace("\r", string.Empty).Replace("\n", string.Empty);
							((RichTextBox)this).Selection.X3Insert((TextElement)(object)val5);
							((RichTextBox)this).Selection.Select(((TextElement)val5).ContentEnd, ((TextElement)val5).ContentEnd);
						}
					}
				}
				break;
			}
			case ClipboardDataType.Rtf:
			{
				string text = AddRTFImagesToDictionary(clipboardText, mediaDictionary);
				List<Block> list;
				try
				{
					list = RichTextBoxParser.Parse(text);
				}
				catch (ArgumentNullException ex)
				{
					throw ex;
				}
				catch (ArgumentException)
				{
					list = new List<Block>();
					Paragraph val = new Paragraph();
					InlineCollection inlines = val.Inlines;
					Run val2 = new Run();
					val2.Text = text;
					((PresentationFrameworkCollection<Inline>)(object)inlines).Add((Inline)(object)val2);
					list.Add((Block)(object)val);
				}
				{
					foreach (Paragraph item3 in list)
					{
						Paragraph val3 = item3;
						List<Inline> list2 = new List<Inline>();
						foreach (Inline item4 in (PresentationFrameworkCollection<Inline>)(object)val3.Inlines)
						{
							RichTextBoxHelper.TrySetupInlineImageSource(item4, mediaDictionary);
							list2.Add(item4);
						}
						((PresentationFrameworkCollection<Inline>)(object)val3.Inlines).Clear();
						foreach (Inline item5 in list2)
						{
							InsertInline(item5);
						}
						if (AllowNewLines)
						{
							((RichTextBox)this).Selection.X3Insert((TextElement)new Paragraph());
						}
					}
					break;
				}
			}
			case ClipboardDataType.Base64Image:
				try
				{
					byte[] data = Convert.FromBase64String(clipboardText);
					string fileName = "ImageFromClipboard.png";
					fileName = mediaDictionary.AddFile(fileName, data);
					InlineUIContainer element = RichTextBoxHelper.CreateImageUIContainer(fileName, mediaDictionary, (int)((RichTextBox)this).TextWrapping == 1, ((FrameworkElement)this).ActualWidth);
					((RichTextBox)this).Selection.X3Insert((TextElement)(object)element);
					break;
				}
				catch
				{
					Console.Error.WriteLine("Pasting image into rich text box hit an exception");
					break;
				}
			}
		}
		else
		{
			Console.Error.WriteLine("The webserver took longer than 5 seconds to return the clipboard and the RTB was unlocked so we're tossing this.");
		}
	}

	private void InsertInline(Inline inline)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		if (inline is Run)
		{
			Run val = (Run)inline;
			string[] array = val.Text.Replace("\r\n", "\n").Replace("\r", "\n").Split(new char[1] { '\n' });
			if (array.Length > 1)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					Run val2 = val.MakeCopy();
					val2.Text = array[i];
					((RichTextBox)this).Selection.X3Insert((TextElement)(object)val2);
					((RichTextBox)this).Selection.X3Insert((TextElement)new Paragraph());
				}
				val.Text = array[^1];
				((RichTextBox)this).Selection.X3Insert((TextElement)(object)val);
			}
			else
			{
				((RichTextBox)this).Selection.X3Insert((TextElement)(object)inline);
			}
		}
		else
		{
			((RichTextBox)this).Selection.X3Insert((TextElement)(object)inline);
		}
	}

	private string AddRTFImagesToDictionary(string text, MediaDictionary mediaDictionary)
	{
		string beginning = "<img data=\"";
		string newBeginning = "<img src=\"";
		string text2 = "[^\"]*";
		string text3 = "\" \\/>";
		string end = "\" />";
		return Regex.Replace(text, beginning + text2 + text3, (Match m) =>
		{
			string s = m.Value.Substring(beginning.Length, m.Value.Length - (beginning.Length + end.Length));
			byte[] data = Convert.FromBase64String(s);
			string fileName = "ImageFromClipboard.png";
			fileName = mediaDictionary.AddFile(fileName, data);
			return newBeginning + fileName + end;
		});
	}
}
