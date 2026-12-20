using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public sealed class DocumentEditorItem : INotifyPropertyChanged, ICommandProvider, IProvideRibbonLayout, IDisposable
{
	private DocumentEditControl _editControl;

	private bool _isActive;

	private RibbonCommand _editCommand;

	private DocumentEditor _owningEditor;

	private IDocumentEditControlInfo _controlInfo;

	private ICollection<Control> _commandBars;

	private CommandBinding _editCommandBinding;

	public ICollection<Control> CommandBars
	{
		get
		{
			if (_commandBars == null)
			{
				_commandBars = EditControl.CreateRibbonBars();
			}
			return _commandBars;
		}
	}

	public IDocumentEditControlInfo EditorInfo => _controlInfo;

	public bool EditControlCreated => _editControl != null;

	public DocumentEditControl EditControl
	{
		get
		{
			if (_editControl == null && _controlInfo != null)
			{
				_editControl = _controlInfo.CreateEditor();
			}
			return _editControl;
		}
	}

	public string RibbonTabName
	{
		get
		{
			if (_controlInfo != null)
			{
				string ribbonTabName = _controlInfo.RibbonTabName;
				if (!string.IsNullOrEmpty(ribbonTabName))
				{
					return ribbonTabName;
				}
			}
			return Name;
		}
	}

	public string Name
	{
		get
		{
			if (_controlInfo != null)
			{
				return _controlInfo.Name;
			}
			return "Unnamed";
		}
	}

	public ImageSource Icon
	{
		get
		{
			if (_controlInfo != null && _controlInfo.LargeImage != null)
			{
				return _controlInfo.LargeImage;
			}
			if (_controlInfo != null && _controlInfo.MediumImage != null)
			{
				return _controlInfo.MediumImage;
			}
			if (_controlInfo != null && _controlInfo.SmallImage != null)
			{
				return _controlInfo.SmallImage;
			}
			return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Images/Document32.png");
		}
	}

	public ImageSource MediumIcon
	{
		get
		{
			if (_controlInfo != null && _controlInfo.MediumImage != null)
			{
				return _controlInfo.MediumImage;
			}
			if (_controlInfo != null && _controlInfo.SmallImage != null)
			{
				return _controlInfo.SmallImage;
			}
			if (_controlInfo != null && _controlInfo.LargeImage != null)
			{
				return _controlInfo.LargeImage;
			}
			return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Images/Document32.png");
		}
	}

	public ImageSource SmallIcon
	{
		get
		{
			if (_controlInfo != null && _controlInfo.SmallImage != null)
			{
				return _controlInfo.SmallImage;
			}
			if (_controlInfo != null && _controlInfo.MediumImage != null)
			{
				return _controlInfo.MediumImage;
			}
			if (_controlInfo != null && _controlInfo.LargeImage != null)
			{
				return _controlInfo.LargeImage;
			}
			return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Images/Document32.png");
		}
	}

	public RibbonCommand Command => _editCommand;

	public bool IsChecked
	{
		get
		{
			return IsActive;
		}
		set
		{
			IsActive = value;
		}
	}

	public bool IsPrincipal
	{
		get
		{
			if (_controlInfo != null)
			{
				return _controlInfo.PrincipalEditor;
			}
			return true;
		}
	}

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			if (_isActive != value)
			{
				_isActive = value;
				Notify("IsActive");
				Notify("IsChecked");
			}
		}
	}

	public RibbonItemSize DefaultSizeDefinition
	{
		get
		{
			if (!_controlInfo.PrincipalEditor)
			{
				return RibbonItemSize.Medium;
			}
			return RibbonItemSize.Large;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DocumentEditorItem(DocumentEditor editor, IDocumentEditControlInfo controlInfo, bool isActive)
	{
		_owningEditor = editor;
		_isActive = isActive;
		_controlInfo = controlInfo;
		_editCommand = new RibbonCommand(Name, GetType());
		_editCommand.LabelTitle = Name;
		_editCommand.Executed += OnEditItem;
		_editCommand.LargeImageSource = Icon;
		_editCommand.SmallImageSource = SmallIcon;
		_editCommandBinding = new CommandBinding(_editCommand, OnEditItem, CanEditItem);
		((UIElement)(object)_owningEditor).GetCommandBindings().Add(_editCommandBinding);
	}

	public void MakeActiveEditor()
	{
		_owningEditor.SelectEditor(this);
	}

	private void OnEditItem(object sender, ExecutedRoutedEventArgs e)
	{
		MakeActiveEditor();
	}

	private void CanEditItem(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = IsActive;
		}
	}

	private void Notify(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public void Dispose()
	{
		((UIElement)(object)_owningEditor).GetCommandBindings().Remove(_editCommandBinding);
		_editCommand.Executed -= OnEditItem;
		_editCommand.LargeImageSource = null;
		_editCommand.SmallImageSource = null;
		_editCommand = null;
		GC.SuppressFinalize(this);
	}
}
