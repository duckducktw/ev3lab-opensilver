using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class UserPreferencesPageWrapper : Grid
{
	private Lazy<IUserPreferencesPage, IUserPreferencesPageInfo> _item;

	internal UserPreferencesPageWrapper(Lazy<IUserPreferencesPage, IUserPreferencesPageInfo> item)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		_item = item;
		((FrameworkElement)this).Loaded += UserPreferencesPageWrapper_Loaded;
	}

	internal void Commit()
	{
		_item.Value.CommitChanges();
	}

	internal ChangesRequireRestart RestartRequired()
	{
		return _item.Metadata.RestartNeeded;
	}

	private void UserPreferencesPageWrapper_Loaded(object sender, RoutedEventArgs e)
	{
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count == 0)
		{
			UIElementCollection children = ((Panel)this).Children;
			IUserPreferencesPage value = _item.Value;
			((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)((value is UIElement) ? value : null));
		}
	}
}
