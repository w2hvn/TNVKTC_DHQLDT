using System;
using System.Collections;
using System.Text;
using System.Xml;
using NumberBusiness;
using TerraExplorerX;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000038 RID: 56
	public class ThongTinHieuUng3D
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00043D90 File Offset: 0x00041F90
		// (set) Token: 0x0600037E RID: 894 RVA: 0x000029C6 File Offset: 0x00000BC6
		public int Id { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00043DA8 File Offset: 0x00041FA8
		// (set) Token: 0x06000380 RID: 896 RVA: 0x000029CF File Offset: 0x00000BCF
		public string TenHieuUng { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00043DC0 File Offset: 0x00041FC0
		// (set) Token: 0x06000382 RID: 898 RVA: 0x000029D8 File Offset: 0x00000BD8
		public string Canh { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00043DD8 File Offset: 0x00041FD8
		// (set) Token: 0x06000384 RID: 900 RVA: 0x000029E1 File Offset: 0x00000BE1
		public int KieuHieuUng { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00043DF0 File Offset: 0x00041FF0
		// (set) Token: 0x06000386 RID: 902 RVA: 0x000029EA File Offset: 0x00000BEA
		public IPosition65 postition { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00043E08 File Offset: 0x00042008
		// (set) Token: 0x06000388 RID: 904 RVA: 0x000029F3 File Offset: 0x00000BF3
		public ArrayList IdElement { get; set; }

		// Token: 0x06000389 RID: 905 RVA: 0x000029FC File Offset: 0x00000BFC
		public ThongTinHieuUng3D(SGWorld65 _sgworld)
		{
			this.sgworld = _sgworld;
			this.IdElement = new ArrayList();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00043E20 File Offset: 0x00042020
		private string IdElementToXML()
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("IdElements");
					for (int i = 0; i < this.IdElement.Count; i++)
					{
						xmlWriter.WriteStartElement("IdElement");
						xmlWriter.WriteElementString("Id", this.IdElement[i].ToString());
						xmlWriter.WriteEndElement();
					}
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

		// Token: 0x0600038B RID: 907 RVA: 0x00043F1C File Offset: 0x0004211C
		public bool XMLToIdElement(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				this.IdElement = new ArrayList();
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string name = xmlNode.Name;
					if (name != null)
					{
						if (name == "IdElement")
						{
							this.IdElement.Add(Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", "")));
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

		// Token: 0x0600038C RID: 908 RVA: 0x0004400C File Offset: 0x0004220C
		private string PostitionToXML()
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("ThongTinHieuUng3D");
					xmlWriter.WriteElementString("X", this.postition.X.ToString());
					xmlWriter.WriteElementString("Y", this.postition.Y.ToString());
					xmlWriter.WriteElementString("Altitude", this.postition.Altitude.ToString());
					xmlWriter.WriteElementString("AltitudeType", this.postition.AltitudeType.ToString());
					xmlWriter.WriteElementString("Yaw", this.postition.Yaw.ToString());
					xmlWriter.WriteElementString("Pitch", this.postition.Pitch.ToString());
					xmlWriter.WriteElementString("Roll", this.postition.Roll.ToString());
					xmlWriter.WriteElementString("Distance", this.postition.Distance.ToString());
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

		// Token: 0x0600038D RID: 909 RVA: 0x000441D0 File Offset: 0x000423D0
		public bool XMLToPostition(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				double distance;
				double roll;
				double pitch;
				double yaw;
				double altitude;
				double x;
				double y = x = (altitude = (yaw = (pitch = (roll = (distance = 0.0)))));
				AltitudeTypeCode altitudeType = AltitudeTypeCode.ATC_TERRAIN_RELATIVE;
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text = xmlNode.Name;
					switch (text)
					{
					case "X":
						x = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Y":
						y = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Altitude":
						altitude = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "AltitudeType":
						text = xmlNode.InnerText.Replace("\r\n", "");
						if (text != null)
						{
							if (!(text == "ATC_TERRAIN_RELATIVE"))
							{
								if (!(text == "ATC_PIVOT_RELATIVE"))
								{
									if (!(text == "ATC_ON_TERRAIN"))
									{
										if (text == "ATC_TERRAIN_ABSOLUTE")
										{
											altitudeType = AltitudeTypeCode.ATC_TERRAIN_ABSOLUTE;
										}
									}
									else
									{
										altitudeType = AltitudeTypeCode.ATC_ON_TERRAIN;
									}
								}
								else
								{
									altitudeType = AltitudeTypeCode.ATC_PIVOT_RELATIVE;
								}
							}
							else
							{
								altitudeType = AltitudeTypeCode.ATC_TERRAIN_RELATIVE;
							}
						}
						break;
					case "Yaw":
						yaw = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Pitch":
						pitch = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Roll":
						roll = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Distance":
						distance = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					}
				}
				this.postition = this.sgworld.Creator.CreatePosition(x, y, altitude, altitudeType, yaw, pitch, roll, distance);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000444E0 File Offset: 0x000426E0
		public string ExportToXML()
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("ThongTinHieuUng3D");
					xmlWriter.WriteElementString("Id", this.Id.ToString());
					xmlWriter.WriteElementString("TenHieuUng", this.TenHieuUng);
					xmlWriter.WriteElementString("Canh", this.Canh);
					xmlWriter.WriteElementString("KieuHieuUng", this.KieuHieuUng.ToString());
					xmlWriter.WriteRaw("<Postition>" + this.PostitionToXML() + "</Postition>");
					xmlWriter.WriteRaw("<IdElement>" + this.IdElementToXML() + "</IdElement>");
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

		// Token: 0x0600038F RID: 911 RVA: 0x00044634 File Offset: 0x00042834
		public bool XMLToObject(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string name = xmlNode.Name;
					if (name != null)
					{
						if (!(name == "Id"))
						{
							if (!(name == "TenHieuUng"))
							{
								if (!(name == "Canh"))
								{
									if (!(name == "KieuHieuUng"))
									{
										if (!(name == "Postition"))
										{
											if (name == "IdElement")
											{
												this.XMLToIdElement(xmlNode.InnerXml.Replace("\r\n", ""));
											}
										}
										else
										{
											this.XMLToPostition(xmlNode.InnerXml.Replace("\r\n", ""));
										}
									}
									else
									{
										this.KieuHieuUng = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
									}
								}
								else
								{
									this.Canh = xmlNode.InnerText.Replace("\r\n", "");
								}
							}
							else
							{
								this.TenHieuUng = xmlNode.InnerText.Replace("\r\n", "");
							}
						}
						else
						{
							this.Id = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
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

		// Token: 0x040002D0 RID: 720
		public SGWorld65 sgworld;
	}
}
