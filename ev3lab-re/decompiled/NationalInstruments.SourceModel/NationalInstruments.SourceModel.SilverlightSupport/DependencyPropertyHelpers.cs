using System;
using System.Windows;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public static class DependencyPropertyHelpers
{
	public static DependencyProperty RegisterAttached(string name, Type type, Type ownerType)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		return RegisterAttached(name, type, ownerType, new PropertyMetadata((PropertyChangedCallback)null));
	}

	public static DependencyProperty RegisterAttached(string name, Type type, Type ownerType, PropertyMetadata metadata)
	{
		return DependencyProperty.RegisterAttached(name, type, ownerType, metadata);
	}
}
