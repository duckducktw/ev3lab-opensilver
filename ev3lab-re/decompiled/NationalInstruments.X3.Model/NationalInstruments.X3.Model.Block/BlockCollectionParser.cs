using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.Model.Block;

[Export]
public class BlockCollectionParser
{
	[Import]
	public BlockCollectionParserCore BlockCollectionParserCore { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	public void MyBlockParseEditorDefinitions(string filename, PolyGroupManager polyGroupManager, out List<BlockDefinition> blockList, out List<HardwareDefinition> hardwareList)
	{
		blockList = new List<BlockDefinition>();
		hardwareList = new List<HardwareDefinition>();
		using Stream stream = ArbitraryFileHelper.ReadFileFromProject(filename);
		BlockCollectionParserCore.ParseEditorDefinitionsCore(stream, filename, polyGroupManager, "MyBlockModuleName_C9740221-A4CD-4EB7-9EEB-E033EC89089A", blockList, hardwareList);
	}
}
