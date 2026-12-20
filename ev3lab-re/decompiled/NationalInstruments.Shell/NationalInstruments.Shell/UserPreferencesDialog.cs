using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class UserPreferencesDialog : BaseWindow
{



	private StudioWindow StudioWindow { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IUserPreferencesPage, IUserPreferencesPageInfo>> Pages { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private UserPreferencesDialogViewModel ViewModel => (UserPreferencesDialogViewModel)((FrameworkElement)this).DataContext;

	public UserPreferencesDialog(StudioWindow owner)
	{
		StudioWindow = owner;
		((FrameworkElement)this).DataContext = new UserPreferencesDialogViewModel(StudioWindow.Host);
		Pages = StudioWindow.Host.CompositionContainer.GetExports<IUserPreferencesPage, IUserPreferencesPageInfo>();
		InitializeComponent();
		InitializePages();
	}

	private void InitializePages()
	{
		foreach (Lazy<IUserPreferencesPage, IUserPreferencesPageInfo> page in Pages)
		{
			TabItem tabItem = new TabItem();
			tabItem.Header = page.Metadata.Name;
			UserPreferencesPageWrapper content = new UserPreferencesPageWrapper(page);
			((ContentControl)tabItem).Content = content;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_tabControl).Items).Add((object)tabItem);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void _tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ChangesRequireRestart currentPageRestartInfo = ChangesRequireRestart.NoneRequireRestart;
		if (sender is TabControl { SelectedItem: TabItem selectedItem } && ((ContentControl)selectedItem).Content is UserPreferencesPageWrapper userPreferencesPageWrapper)
		{
			currentPageRestartInfo = userPreferencesPageWrapper.RestartRequired();
		}
		ViewModel.CurrentPageRestartInfo = currentPageRestartInfo;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnOK(object sender, RoutedEventArgs e)
	{
		CommitDialog();
	}

	public void CommitDialog()
	{
		foreach (object item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)_tabControl).Items)
		{
			if (((ContentControl)(TabItem)item).Content is UserPreferencesPageWrapper userPreferencesPageWrapper)
			{
				userPreferencesPageWrapper.Commit();
			}
		}
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnCancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
