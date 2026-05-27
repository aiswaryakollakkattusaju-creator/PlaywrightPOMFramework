using System;
using System.IO;
using System.Xml;

namespace PageObjectModelPW.utilities
{
    internal class XMLLocatorReader
    {
        public static string GetLocatorValue(string pageName, string elementName)
        {
            string locatorValue = null;

            // Load the XML File using cross-platform path building
            XmlDocument xmlDoc = new XmlDocument();
            
            string baseDir = AppContext.BaseDirectory;
            string projectRoot = Directory.GetParent(baseDir).Parent.Parent.Parent.FullName;
            string xmlPath = Path.Combine(projectRoot, "resources", "locators.xml");

            if (!File.Exists(xmlPath))
            {
                throw new FileNotFoundException($"The locator XML file was not found at: {xmlPath}");
            }

            xmlDoc.Load(xmlPath);

            // Get the root element
            XmlElement root = xmlDoc.DocumentElement;

            // Construct XPATH expression to select the specified element
            string xpath = $"/locators/{pageName}/{elementName}";

            // Select the locator value node
            XmlNode locatorValueNode = root?.SelectSingleNode(xpath);

            if (locatorValueNode != null)
            {
                locatorValue = locatorValueNode.InnerText;
            }
            else
            {
                throw new Exception($"Locator not found for Page: '{pageName}', Element: '{elementName}' using XPath: '{xpath}'");
            }

            return locatorValue;
        }
    }
}