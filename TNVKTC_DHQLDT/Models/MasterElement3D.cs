using System;
using System.Collections;
using System.Text;
using System.Xml;
using Bentley.Interop.MicroStationDGN;
using ElementInfomation;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class MasterElement3D
	{
		public long Id { get; set; }

		public BoundObject Bound { get; set; }

		public BoundObject BoundAllElems { get; set; }

		public Point3d Origin { get; set; }

		public ArrayList SlaverElement { get; set; }

		public int Object3D { get; set; }

		public string FileImage { get; set; }

		public string PhienHieuDonVi { get; set; }

		public int Sort { get; set; }

		public string ElementType { get; set; }

		public string ThuMuc { get; set; }

		public string TenDoiTuong { get; set; }

		public int Color { get; set; }

		public string LineStyle { get; set; }

		public double LineWeight { get; set; }

		public string CellName { get; set; }

		public int SlaverColor { get; set; }

		public MasterElement3D()
		{
			this.Object3D = 0;
			this.SlaverElement = new ArrayList();
		}

		public MasterElement3D(long _IdMasterElement)
		{
			this.Object3D = 0;
			this.SlaverElement = new ArrayList();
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
					xmlWriter.WriteStartElement("MasterElement3D");
					xmlWriter.WriteElementString("Id", this.Id.ToString());
					xmlWriter.WriteRaw("<Bound>" + this.GetXMLStringBoundElement() + "</Bound>");
					xmlWriter.WriteRaw("<BoundAllElems>" + this.GetXMLStringBoundAllElements() + "</BoundAllElems>");
					xmlWriter.WriteRaw("<Origin>" + this.GetXMLStringOrigin() + "</Origin>");
					xmlWriter.WriteRaw("<SlaverElement>" + this.GetXMLStringSlaverElement() + "</SlaverElement>");
					xmlWriter.WriteElementString("Object3D", this.Object3D.ToString());
					xmlWriter.WriteElementString("FileImage", this.FileImage);
					xmlWriter.WriteElementString("PhienHieuDonVi", this.PhienHieuDonVi);
					xmlWriter.WriteElementString("Sort", this.Sort.ToString());
					xmlWriter.WriteElementString("ElementType", this.ElementType);
					if (this.ThuMuc != null)
					{
						xmlWriter.WriteElementString("ThuMuc", this.ThuMuc);
					}
					else
					{
						xmlWriter.WriteElementString("ThuMuc", "");
					}
					if (this.TenDoiTuong != null)
					{
						xmlWriter.WriteElementString("TenDoiTuong", this.TenDoiTuong);
					}
					else
					{
						xmlWriter.WriteElementString("TenDoiTuong", "");
					}
					xmlWriter.WriteElementString("Color", this.Color.ToString());
					xmlWriter.WriteElementString("LineStyle", this.LineStyle);
					xmlWriter.WriteElementString("LineWeight", this.LineWeight.ToString());
					if (this.CellName != null)
					{
						xmlWriter.WriteElementString("CellName", this.CellName);
					}
					else
					{
						xmlWriter.WriteElementString("CellName", "");
					}
					xmlWriter.WriteElementString("SlaverColor", this.SlaverColor.ToString());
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
					switch (name)
					{
					case "Id":
						this.Id = Convert.ToInt64(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Bound":
						this.Bound = new BoundObject();
						this.XMLStringToBoundElement(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "BoundAllElems":
						this.BoundAllElems = new BoundObject();
						this.XMLStringToBoundAllElements(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "Origin":
						this.Origin = default(Point3d);
						this.XMLStringToOrigin(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "SlaverElement":
						this.SlaverElement = new ArrayList();
						this.XMLStringToSlaverElement(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "Object3D":
						this.Object3D = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "FileImage":
						this.FileImage = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "PhienHieuDonVi":
						this.PhienHieuDonVi = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "Sort":
						this.Sort = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "ElementType":
						this.ElementType = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "ThuMuc":
						this.ThuMuc = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "TenDoiTuong":
						this.TenDoiTuong = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "Color":
						this.Color = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "LineStyle":
						this.LineStyle = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "LineWeight":
						this.LineWeight = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "CellName":
						this.CellName = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "SlaverColor":
						this.SlaverColor = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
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

		public string GetXMLStringBoundElement()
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

		public void XMLStringToBoundElement(string xml)
		{
			try
			{
				this.Bound = new BoundObject();
				this.Bound.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		public string GetXMLStringBoundAllElements()
		{
			string result;
			try
			{
				result = this.BoundAllElems.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		public void XMLStringToBoundAllElements(string xml)
		{
			try
			{
				this.BoundAllElems = new BoundObject();
				this.BoundAllElems.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		public string GetXMLStringOrigin()
		{
			string result;
			try
			{
				Point3dObject point3dObject = new Point3dObject(this.Origin);
				result = point3dObject.ExportToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		public void XMLStringToOrigin(string xml)
		{
			try
			{
				Point3dObject point3dObject = new Point3dObject();
				point3dObject.ToPoint3dObject(xml);
				this.Origin = new Point3d
				{
					X = point3dObject.X,
					Y = point3dObject.Y,
					Z = point3dObject.Z
				};
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		public string GetXMLStringSlaverElement()
		{
			string result;
			try
			{
				if (this.SlaverElement == null || this.SlaverElement.Count <= 0)
				{
					result = "";
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
					{
						xmlWriter.WriteStartDocument();
						xmlWriter.WriteStartElement("SlaverElements");
						for (int i = 0; i < this.SlaverElement.Count; i++)
						{
							xmlWriter.WriteStartElement("SlaverElement");
							SlaverElement3D slaverElement3D = (SlaverElement3D)this.SlaverElement[i];
							xmlWriter.WriteRaw(slaverElement3D.ExportToXLM());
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
			}
			catch
			{
				result = "";
			}
			return result;
		}

		public bool XMLStringToSlaverElement(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				this.SlaverElement = new ArrayList();
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					SlaverElement3D slaverElement3D = new SlaverElement3D();
					slaverElement3D.XMLToObject(xmlNode.InnerXml.Replace("\r\n", ""));
					this.SlaverElement.Add(slaverElement3D);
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
