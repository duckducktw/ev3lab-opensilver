using System;
using System.Windows;
using NationalInstruments.Controls.Data;

namespace NationalInstruments.Controls.Primitives;

public interface IScale
{
	object Label { get; set; }

	DataTemplate LabelTemplate { get; set; }

	Visibility Visibility { get; set; }

	event EventHandler Invalidated;

	IDataMapper GetDataMapper(object context);

	void Present(ScalePresenter presenter);

	void Clean(ScalePresenter presenter);
}
