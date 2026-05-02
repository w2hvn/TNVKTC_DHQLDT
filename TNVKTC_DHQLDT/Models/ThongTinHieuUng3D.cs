using System;
using System.Collections;
using System.Text;
using System.Xml;
using NumberBusiness;
using TerraExplorerX;

namespace TNVKTC_DHQLDT
{
	public class ThongTinHieuUng3D
	{
		public int Id { get; set; }

		public string TenHieuUng { get; set; }

		public string Canh { get; set; }

		public int KieuHieuUng { get; set; }

		public IPosition65 postition { get; set; }

		public ArrayList IdElement { get; set; }

		public ThongTinHieuUng3D(SGWorld65 _sgworld)
		{
			this.sgworld = _sgworld;
			this.IdElement = new ArrayList();
		}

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

		public SGWorld65 sgworld;
	}
}
