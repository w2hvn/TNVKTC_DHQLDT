using System;
using System.Collections;
using System.Text;
using System.Xml;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class SlaverElement3D
	{
		public long Id { get; set; }

		public BoundObject Bound { get; set; }

		public int Color { get; set; }

		public string LineStyle { get; set; }

		public double LineWeight { get; set; }

		private string GetXMLStringBoundElement()
		{
			string result;
			try
			{
				result = this.Bound.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		private void XMLStringToBoundElement(string xml)
		{
			try
			{
				this.Bound = new BoundObject();
				this.Bound.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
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
					xmlWriter.WriteStartElement("SlaverElement3D");
					xmlWriter.WriteElementString("Id", this.Id.ToString());
					xmlWriter.WriteRaw("<Bound>" + this.GetXMLStringBoundElement() + "</Bound>");
					xmlWriter.WriteElementString("Color", this.Color.ToString());
					xmlWriter.WriteElementString("LineStyle", this.LineStyle);
					xmlWriter.WriteElementString("LineWeight", this.LineWeight.ToString());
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
							if (!(name == "Bound"))
							{
								if (!(name == "Color"))
								{
									if (!(name == "LineStyle"))
									{
										if (name == "LineWeight")
										{
											this.LineWeight = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
										}
									}
									else
									{
										this.LineStyle = xmlNode.InnerText.Replace("\r\n", "");
									}
								}
								else
								{
									this.Color = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
								}
							}
							else
							{
								this.Bound = new BoundObject();
								this.XMLStringToBoundElement(xmlNode.InnerXml.Replace("\r\n", ""));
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
