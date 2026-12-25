using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;

namespace NationalInstruments.X3.Menu;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(MenuManager))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class MenuManager : IPartImportsSatisfiedNotification
{
	private Dictionary<string, ICommand> _tagToCommandMap = new Dictionary<string, ICommand>();

	private Dictionary<ICommand, EventHandler> _commandToCanExecuteHandlerMap = new Dictionary<ICommand, EventHandler>();

	private List<UpdateMenuItem> _queuedUpdates = new List<UpdateMenuItem>();

	private Dictionary<string, UpdateMenuItem> _tagToLastStateMap = new Dictionary<string, UpdateMenuItem>();

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public void OnImportsSatisfied()
	{
		if (OperatingSystem.IsBrowser())
		{
			return; // WASM: no threads
		}
		Thread thread = new Thread(() =>
		{
			while (true)
			{
				BatchUpdateMenuItemRequest batchUpdateMenuItemRequest = null;
				lock (_queuedUpdates)
				{
					if (_queuedUpdates.Any())
					{
						batchUpdateMenuItemRequest = new BatchUpdateMenuItemRequest
						{
							Updates = _queuedUpdates.ToList()
						};
						_queuedUpdates.Clear();
					}
				}
				if (batchUpdateMenuItemRequest != null)
				{
					Client.IssueRequest(batchUpdateMenuItemRequest, null);
				}
				Thread.Sleep(200);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public void ExecuteCommand(string tag)
	{
		if (_tagToCommandMap.ContainsKey(tag))
		{
			ICommand command = _tagToCommandMap[tag];
			((DependencyObject)Application.Current.RootVisual).Dispatcher.BeginInvoke((Action)(() =>
			{
				if (command is RoutedCommand routed)
				{
					var target = (System.Windows.Input.FocusManager.GetFocusedElement() as IInputElement) ?? Application.Current.RootVisual;
					routed.Execute(null, target);
				}
				else
				{
					command.Execute(null);
				}
			}));
		}
	}

	public void AddCommand(string tag, ICommand command)
	{
		_tagToCommandMap[tag] = command;
		_commandToCanExecuteHandlerMap[command] = GetEventHandlerFromTag(tag, command);
		command.CanExecuteChanged += _commandToCanExecuteHandlerMap[command];
	}

	private EventHandler GetEventHandlerFromTag(string tag, ICommand command)
	{
		return (object sender, EventArgs e) =>
		{
			if (tag != null)
			{
				bool flag = false;
				CanExecuteParameter canExecuteParameter = new CanExecuteParameter();
				bool flag2 = command.CanExecute(canExecuteParameter);
				bool isChecked = canExecuteParameter.IsChecked;
				if (!_tagToLastStateMap.ContainsKey(tag))
				{
					flag = true;
					_tagToLastStateMap[tag] = new UpdateMenuItem
					{
						Tag = tag
					};
				}
				UpdateMenuItem updateMenuItem = _tagToLastStateMap[tag];
				UpdateMenuItem updateMenuItem2 = new UpdateMenuItem
				{
					Tag = tag
				};
				if (!object.Equals(updateMenuItem.IsEnabled, flag2))
				{
					flag = true;
					updateMenuItem.IsEnabled = flag2;
					updateMenuItem2.IsEnabled = flag2;
				}
				if (!object.Equals(updateMenuItem.IsChecked, isChecked))
				{
					flag = true;
					updateMenuItem.IsChecked = isChecked;
					updateMenuItem2.IsChecked = isChecked;
				}
				if (flag)
				{
					lock (_queuedUpdates)
					{
						_queuedUpdates.Add(updateMenuItem2);
					}
				}
			}
		};
	}
}
