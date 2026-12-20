using System.Collections.Generic;

namespace NationalInstruments.Controls.Primitives;

public interface INumericScale : IScale
{
	IList<TData> GetDivisions<TData>(object context);

	void CleanScale(object context);
}
