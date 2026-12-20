using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.Exports;

[Export(typeof(IProductInfo))]
public class X3ProductInfo : IProductInfo
{
	private Dictionary<string, string> _productInformation;

	public Dictionary<string, string> ProductInfo => _productInformation;

	public X3ProductInfo()
	{
		_productInformation = new Dictionary<string, string>();
		_productInformation.Add("Webpage", "http://www.lego.com");
		_productInformation.Add("LocalWebPrefix", "x3://");
		_productInformation.Add("ZipFileName", "ActivityAssets.laz");
		_productInformation.Add("FullContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-Full.png");
		_productInformation.Add("OneThirdTwoThirdColumnsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-OneThirdTwoThirdColumns.png");
		_productInformation.Add("HalfColumnsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-HalfColumns.png");
		_productInformation.Add("TwoThirdOneThirdColumnsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-TwoThirdOneThirdColumns.png");
		_productInformation.Add("SmallBigRowsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-SmallBigRows.png");
		_productInformation.Add("BigSmallRowsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-BigSmallRows.png");
		_productInformation.Add("HalfRowsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-HalfRows.png");
		_productInformation.Add("SmallBigSmallRowsContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-SmallBigSmallRows.png");
		_productInformation.Add("HalfWithRightSplitContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-HalfWithRightSplit.png");
		_productInformation.Add("OneThirdTwoThirdWithRightSplitContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-OneThirdTwoThirdWithRightSplit.png");
		_productInformation.Add("TwoThirdOneThirdWithRightSplitContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-TwoThirdOneThirdWithRightSplit.png");
		_productInformation.Add("SmallBigSmallRowsWithSplitMiddleContainer", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-SmallBigSmallRowsWithSplitMiddle.png");
		_productInformation.Add("Complex1Container", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-Complex1.png");
		_productInformation.Add("Complex2Container", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-Complex2.png");
		_productInformation.Add("Complex3Container", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-Complex3.png");
		_productInformation.Add("Complex4Container", "/NationalInstruments.X3.ActivityEditor.Design;component/View/Resources/container-Complex4.png");
	}
}
