using System;
using System.Collections;
using Bentley.Interop.MicroStationDGN;
using CoordinateTransform;
using ElementInfomation;
using Objects;

namespace TNVKTC_DHQLDT
{
	public class InfomationObject3DSkyLine
	{
		public long IdMasterElement { get; set; }

		public string IdObject { get; set; }

		public BoundObject boundelement { get; set; }

		public BoundObject boundobject { get; set; }

		public Point3d Origin { get; set; }

		public ArrayList IdSlaverElement { get; set; }

		public int Object3D { get; set; }

		public string FileImage { get; set; }

		public string PhienHieuDonVi { get; set; }

		public int Sort { get; set; }

		public string ElementType { get; set; }

		public string ThuMuc { get; set; }

		public string TenDoiTuong { get; set; }

		public int MauSac { get; set; }

		public string LineStyle { get; set; }

		public double LineWeight { get; set; }

		public InfomationObject3DSkyLine()
		{
			this.Object3D = 0;
		}

		public BoundObject ChuyenVungBaoCuaMicroSangSky(BoundObject boundelem, double kinhtuyen, int zone, double LechTrungBinhX, double LechTrungBinhY)
		{
			BoundObject result;
			try
			{
				CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
				Point3d[] array = new Point3d[4];
				array[0].X = boundelem.Left;
				array[0].Y = boundelem.Top;
				array[0].Z = 0.0;
				array[1].X = boundelem.Right;
				array[1].Y = boundelem.Top;
				array[1].Z = 0.0;
				array[2].X = boundelem.Right;
				array[2].Y = boundelem.Buttom;
				array[2].Z = 0.0;
				array[3].X = boundelem.Left;
				array[3].Y = boundelem.Buttom;
				array[3].Z = 0.0;
				Point3d[] array2 = new Point3d[4];
				coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2, kinhtuyen, zone);
				result = new BoundObject(array2[0].X - LechTrungBinhX, array2[0].Y - LechTrungBinhY, array2[2].X - LechTrungBinhX, array2[2].Y - LechTrungBinhY);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		public bool ChuyenTuMasterElementSangSkyLine(MasterElement3D master, double kinhtuyen, int zone, double LechTrungBinhX, double LechTrungBinhY)
		{
			bool result;
			try
			{
				this.IdMasterElement = master.Id;
				this.boundelement = master.BoundAllElems;
				this.boundobject = this.ChuyenVungBaoCuaMicroSangSky(master.BoundAllElems, kinhtuyen, zone, LechTrungBinhX, LechTrungBinhY);
				this.Origin = master.Origin;
				this.IdSlaverElement = new ArrayList();
				for (int i = 0; i < master.SlaverElement.Count; i++)
				{
					this.IdSlaverElement.Add(((SlaverElement3D)master.SlaverElement[i]).Id);
				}
				this.Object3D = master.Object3D;
				this.FileImage = master.FileImage;
				this.PhienHieuDonVi = master.PhienHieuDonVi;
				this.Sort = master.Sort;
				this.ElementType = master.ElementType;
				this.ThuMuc = master.ThuMuc;
				this.TenDoiTuong = master.TenDoiTuong;
				this.MauSac = master.Color;
				this.LineStyle = master.LineStyle;
				this.LineWeight = master.LineWeight;
				result = true;
			}
			catch
			{
				result = true;
			}
			return result;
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
