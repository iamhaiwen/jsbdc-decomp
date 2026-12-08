using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace EbbinghausWord.Entities;

public class DictionaryWord
{
	public string English { get; set; }

	public string Soundmark { get; set; }

	public string Chinese { get; set; }

	public List<WordGroupEntity> WordGroups { get; set; }

	public List<SentenceEntity> Sentences { get; set; }

	public List<SynonymEntity> Synonyms { get; set; }

	public static DictionaryWord FromXElement(XElement element)
	{
		string value = element.Element("E").Value;
		string value2 = element.Element("SM").Value;
		string value3 = element.Element("C").Value;
		List<WordGroupEntity> list = new List<WordGroupEntity>();
		IEnumerable<XElement> enumerable = element.Element("WGS").Elements("WG");
		foreach (XElement item in enumerable)
		{
			list.Add(new WordGroupEntity
			{
				English = item.Element("E").Value,
				Chinese = item.Element("C").Value
			});
		}
		List<SentenceEntity> list2 = new List<SentenceEntity>();
		IEnumerable<XElement> enumerable2 = element.Element("Sents").Elements("Sent");
		foreach (XElement item2 in enumerable2)
		{
			list2.Add(new SentenceEntity
			{
				English = item2.Element("E").Value,
				Chinese = item2.Element("C").Value
			});
		}
		List<SynonymEntity> list3 = new List<SynonymEntity>();
		IEnumerable<XElement> enumerable3 = element.Element("Syns").Elements("Syn");
		foreach (XElement item3 in enumerable3)
		{
			list3.Add(new SynonymEntity
			{
				English = item3.Element("E").Value,
				Chinese = item3.Element("C").Value
			});
		}
		DictionaryWord dictionaryWord = new DictionaryWord();
		dictionaryWord.English = value;
		dictionaryWord.Soundmark = value2;
		dictionaryWord.Chinese = value3;
		dictionaryWord.WordGroups = list;
		dictionaryWord.Sentences = list2;
		dictionaryWord.Synonyms = list3;
		return dictionaryWord;
	}

	public static DictionaryWord FromXElementString(string elementStr)
	{
		return FromXElement(XElement.Load((TextReader)new StringReader(elementStr)));
	}

	public static DictionaryWord CreateEmptyEntity(string english)
	{
		DictionaryWord dictionaryWord = new DictionaryWord();
		dictionaryWord.English = english;
		dictionaryWord.Chinese = "";
		dictionaryWord.Soundmark = "";
		dictionaryWord.Sentences = new List<SentenceEntity>();
		dictionaryWord.Synonyms = new List<SynonymEntity>();
		dictionaryWord.WordGroups = new List<WordGroupEntity>();
		return dictionaryWord;
	}
}
