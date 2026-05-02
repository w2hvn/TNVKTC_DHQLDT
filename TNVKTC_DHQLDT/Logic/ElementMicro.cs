using System;
using System.Collections;
using System.Text;
using System.Xml;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class ElementMicro
	{
		public long Id { get; set; }

		public BoundObject boundobject { get; set; }

		public BoundObject boundelement { get; set; }

		public ElementMicro(long _id, BoundObject _boundelement, BoundObject _boundobject)
		{
			this.Id = _id;
			this.boundelement = _boundelement;
			this.boundobject = _boundobject;
		}

		public ElementMicro()
		{
		}

		public string ExportToXLM()
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("ElementMicro");
					xmlWriter.WriteElementString("Id", this.Id.ToString());
					xmlWriter.WriteRaw("<BoundObject>" + this.boundobject.ExportToXMLString() + "</BoundObject>");
					xmlWriter.WriteRaw("<BoundElement>" + this.boundelement.ExportToXMLString() + "</BoundElement>");
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndDocument();
				}
				string text = stringBuilder.ToString();
				text = text.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
				text = text.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "");
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		public bool XMLToObject(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string name = xmlNode.Name;
					if (name != null)
					{
						if (!(name == "Id"))
						{
							if (!(name == "BoundObject"))
							{
								if (name == "BoundElement")
								{
									this.boundelement = new BoundObject();
									this.boundelement.XMLStringToBoundObject(xmlNode.InnerXml.Replace("\r\n", ""));
								}
							}
							else
							{
								this.boundobject = new BoundObject();
								this.boundobject.XMLStringToBoundObject(xmlNode.InnerXml.Replace("\r\n", ""));
							}
						}
						else
						{
							this.Id = Convert.ToInt64(xmlNode.InnerText.Replace("\r\n", ""));
						}
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}
	}
}
