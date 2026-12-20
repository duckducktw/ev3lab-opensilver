using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class TerminalNoteSelector : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string Identifier = "NoteSelector";

	public const double CustomLeftOffset = 15.0;

	public const double CustomTopOffset = -3.0;

	public const PopupPositionAroundOrigin CustomPopupPositionAroundOrigin = PopupPositionAroundOrigin.BottomCenter;

	public const string ControlValueName = "ControlValue";

	private string _controlValue;

	private TerminalTextBoxCore _textBox;

	private BlockTerminalViewModel _blockTerminalViewModel;




	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public List<Note> Notes => SoundTerminalAdornerHelper.Notes;

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalNoteSelector()
	{
		InitializeComponent();
		if (Adorner.HeaderContent is TerminalTextBoxCore)
		{
			_textBox = (TerminalTextBoxCore)(object)Adorner.HeaderContent;
		}
		else
		{
			_textBox = VisualTreeWalker.FindVisualChild<TerminalTextBoxCore>((DependencyObject)(object)Adorner.HeaderContent);
		}
		_textBox.IPopupParent = this;
		((FrameworkElement)Adorner).DataContext = this;
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			ControlValue = ((Note)e.AddedItems[0]).Value;
			PopupControlHelpers.ClosePopup((UserControl)(object)this);
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		_textBox.SetInfoForPopup(point, creator);
	}

}
