using System;
using System.Collections;
using System.Text;
using System.Xml;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200000B RID: 11
	public class ElementMicro
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0001E74C File Offset: 0x0001C94C
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x0000210F File Offset: 0x0000030F
		public long Id { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0001E764 File Offset: 0x0001C964
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002118 File Offset: 0x00000318
		public BoundObject boundobject { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0001E77C File Offset: 0x0001C97C
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002121 File Offset: 0x00000321
		public BoundObject boundelement { get; set; }

		// Token: 0x060000E8 RID: 232 RVA: 0x0000212A File Offset: 0x0000032A
		public ElementMicro(long _id, BoundObject _boundelement, BoundObject _boundobject)
		{
			this.Id = _id;
			this.boundelement = _boundelement;
			this.boundobject = _boundobject;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000214D File Offset: 0x0000034D
		public ElementMicro()
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0001E794 File Offset: 0x0001C994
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

		// Token: 0x060000EB RID: 235 RVA: 0x0001E89C File Offset: 0x0001CA9C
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
