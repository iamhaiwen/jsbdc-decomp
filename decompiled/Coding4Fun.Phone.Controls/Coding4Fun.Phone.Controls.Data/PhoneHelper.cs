using System;
using System.Xml;

namespace Coding4Fun.Phone.Controls.Data;

public class PhoneHelper
{
	private const string AppManifestName = "WMAppManifest.xml";

	private const string AppNodeName = "App";

	public static string GetAppAttribute(string attributeName)
	{
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.XmlResolver = new XmlXapResolver();
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader xmlReader = XmlReader.Create("WMAppManifest.xml", settings);
			xmlReader.ReadToDescendant("App");
			if (!xmlReader.IsStartElement())
			{
				throw new FormatException("WMAppManifest.xml is missing App");
			}
			return xmlReader.GetAttribute(attributeName);
		}
		catch (Exception)
		{
			return "";
		}
	}
}
