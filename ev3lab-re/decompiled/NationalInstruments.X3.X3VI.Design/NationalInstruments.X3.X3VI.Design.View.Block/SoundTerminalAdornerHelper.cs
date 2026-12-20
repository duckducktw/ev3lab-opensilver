using System.Collections.Generic;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

internal static class SoundTerminalAdornerHelper
{
	private static Dictionary<string, string> _noteToToneDictionary;

	private static List<Note> _notes;

	internal static Dictionary<string, string> NoteToToneDictionary
	{
		get
		{
			if (_noteToToneDictionary == null)
			{
				_noteToToneDictionary = CreateNoteToToneDictionary();
			}
			return _noteToToneDictionary;
		}
	}

	internal static List<Note> Notes
	{
		get
		{
			if (_notes == null)
			{
				_notes = CreateNotes();
			}
			return _notes;
		}
	}

	private static Dictionary<string, string> CreateNoteToToneDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("C4", "261.626");
		dictionary.Add("C#4", "277.183");
		dictionary.Add("D4", "293.665");
		dictionary.Add("D#4", "311.127");
		dictionary.Add("E4", "329.628");
		dictionary.Add("F4", "349.228");
		dictionary.Add("F#4", "369.994");
		dictionary.Add("G4", "391.995");
		dictionary.Add("G#4", "415.305");
		dictionary.Add("A4", "440.000");
		dictionary.Add("A#4", "466.164");
		dictionary.Add("B4", "493.883");
		dictionary.Add("C5", "523.251");
		dictionary.Add("C#5", "554.365");
		dictionary.Add("D5", "587.330");
		dictionary.Add("D#5", "622.254");
		dictionary.Add("E5", "659.255");
		dictionary.Add("F5", "698.456");
		dictionary.Add("F#5", "739.989");
		dictionary.Add("G5", "783.991");
		dictionary.Add("G#5", "830.609");
		dictionary.Add("A5", "880.000");
		dictionary.Add("A#5", "932.328");
		dictionary.Add("B5", "987.767");
		dictionary.Add("C6", "1046.50");
		dictionary.Add("C#6", "1108.73");
		dictionary.Add("D6", "\t1174.66");
		dictionary.Add("D#6", "1244.51");
		dictionary.Add("E6", "1318.51");
		dictionary.Add("F6", "1396.91");
		dictionary.Add("F#6", "1479.98");
		dictionary.Add("G6", "1567.98");
		dictionary.Add("G#6", "1661.22");
		dictionary.Add("A6", "1760.00");
		dictionary.Add("A#6", "1864.66");
		dictionary.Add("B6", "1975.53");
		dictionary.Add("C7", "2093.00");
		return dictionary;
	}

	private static List<Note> CreateNotes()
	{
		List<Note> list = new List<Note>();
		list.Add(new Note("C", NoteToToneDictionary["C4"]));
		list.Add(new Note("C#", NoteToToneDictionary["C#4"]));
		list.Add(new Note("D", NoteToToneDictionary["D4"]));
		list.Add(new Note("D#", NoteToToneDictionary["D#4"]));
		list.Add(new Note("E", NoteToToneDictionary["E4"]));
		list.Add(new Note("F", NoteToToneDictionary["F4"]));
		list.Add(new Note("F#", NoteToToneDictionary["F#4"]));
		list.Add(new Note("G", NoteToToneDictionary["G4"]));
		list.Add(new Note("G#", NoteToToneDictionary["G#4"]));
		list.Add(new Note("A", NoteToToneDictionary["A4"]));
		list.Add(new Note("A#", NoteToToneDictionary["A#4"]));
		list.Add(new Note("B", NoteToToneDictionary["B4"]));
		list.Add(new Note("C", NoteToToneDictionary["C5"]));
		list.Add(new Note("C#", NoteToToneDictionary["C#5"]));
		list.Add(new Note("D", NoteToToneDictionary["D5"]));
		list.Add(new Note("D#", NoteToToneDictionary["D#5"]));
		list.Add(new Note("E", NoteToToneDictionary["E5"]));
		list.Add(new Note("F", NoteToToneDictionary["F5"]));
		list.Add(new Note("F#", NoteToToneDictionary["F#5"]));
		list.Add(new Note("G", NoteToToneDictionary["G5"]));
		list.Add(new Note("G#", NoteToToneDictionary["G#5"]));
		list.Add(new Note("A", NoteToToneDictionary["A5"]));
		list.Add(new Note("A#", NoteToToneDictionary["A#5"]));
		list.Add(new Note("B", NoteToToneDictionary["B5"]));
		list.Add(new Note("C", NoteToToneDictionary["C6"]));
		list.Add(new Note("C#", NoteToToneDictionary["C#6"]));
		list.Add(new Note("D", NoteToToneDictionary["D6"]));
		list.Add(new Note("D#", NoteToToneDictionary["D#6"]));
		list.Add(new Note("E", NoteToToneDictionary["E6"]));
		list.Add(new Note("F", NoteToToneDictionary["F6"]));
		list.Add(new Note("F#", NoteToToneDictionary["F#6"]));
		list.Add(new Note("G", NoteToToneDictionary["G6"]));
		list.Add(new Note("G#", NoteToToneDictionary["G#6"]));
		list.Add(new Note("A", NoteToToneDictionary["A6"]));
		list.Add(new Note("A#", NoteToToneDictionary["A#6"]));
		list.Add(new Note("B", NoteToToneDictionary["B6"]));
		list.Add(new Note("C", NoteToToneDictionary["C7"]));
		return list;
	}
}
