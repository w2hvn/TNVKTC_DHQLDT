using System;
using System.Collections;
using System.Text;
using System.Xml;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000026 RID: 38
	public class SlaverElement3D
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0003E030 File Offset: 0x0003C230
		// (set) Token: 0x0600028C RID: 652 RVA: 0x000025D6 File Offset: 0x000007D6
		public long Id { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0003E048 File Offset: 0x0003C248
		// (set) Token: 0x0600028E RID: 654 RVA: 0x000025DF File Offset: 0x000007DF
		public BoundObject Bound { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0003E060 File Offset: 0x0003C260
		// (set) Token: 0x06000290 RID: 656 RVA: 0x000025E8 File Offset: 0x000007E8
		public int Color { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0003E078 File Offset: 0x0003C278
		// (set) Token: 0x06000292 RID: 658 RVA: 0x000025F1 File Offset: 0x000007F1
		public string LineStyle { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0003E090 File Offset: 0x0003C290
		// (set) Token: 0x06000294 RID: 660 RVA: 0x000025FA File Offset: 0x000007FA
		public double LineWeight { get; set; }

		// Token: 0x06000296 RID: 662 RVA: 0x0003E0A8 File Offset: 0x0003C2A8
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

		// Token: 0x06000297 RID: 663 RVA: 0x0003E0E4 File Offset: 0x0003C2E4
		private void XMLStringToBoundElement(string xml)
		{
			try
			{
				this.Bound = new BoundObject();
				this.Bound.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0003E128 File Offset: 0x0003C328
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

		// Token: 0x06000299 RID: 665 RVA: 0x0003E250 File Offset: 0x0003C450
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
