using System;
using System.Collections;
using Bentley.Interop.MicroStationDGN;
using ElementInfomation;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class InfomationObject3D
	{
		public long IdMasterElement { get; set; }

		public string IdObject { get; set; }

		public BoundObject boundelement { get; set; }

		public BoundObject boundobject { get; set; }

		public Point3d Origin { get; set; }

		public ArrayList IdSlaverElement { get; set; }

		public bool Object3D { get; set; }

		public string FileImage { get; set; }

		public string PhienHieuDonVi { get; set; }

		public int Sort { get; set; }

		public string ElementType { get; set; }

		public string ThuMuc { get; set; }

		public string TenDoiTuong { get; set; }

		public int MauSac { get; set; }

		public string LineStyle { get; set; }

		public double LineWeight { get; set; }

		public InfomationObject3D()
		{
			this.Object3D = false;
		}

		public string GetXMLStringBoundElement()
		{
			string result;
			try
			{
				result = this.boundelement.ExportToXMLString();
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
				this.boundelement = new BoundObject();
				this.boundelement.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		public string GetXMLStringBoundObject()
		{
			string result;
			try
			{
				result = this.boundobject.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		public void XMLStringToBoundObject(string xml)
		{
			try
			{
				this.boundobject = new BoundObject();
				this.boundobject.XMLStringToBoundObject(xml);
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
				if (this.IdSlaverElement == null || this.IdSlaverElement.Count <= 0)
				{
					result = "";
				}
				else
				{
					string str = "<SlaverElements>";
					for (int i = 0; i < this.IdSlaverElement.Count; i++)
					{
						str = str + "<SlaverElement>" + this.IdSlaverElement[i].ToString() + "</SlaverElement>";
					}
					result = str + "</SlaverElements>";
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		public string XMLStringToSlaverElement(string xml)
		{
			string result;
			try
			{
				if (this.IdSlaverElement == null || this.IdSlaverElement.Count <= 0)
				{
					result = "";
				}
				else
				{
					string str = "<SlaverElements>";
					for (int i = 0; i < this.IdSlaverElement.Count; i++)
					{
						str = str + "<SlaverElement>" + this.IdSlaverElement[i].ToString() + "</SlaverElement>";
					}
					result = str + "</SlaverElements>";
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}
	}
}
