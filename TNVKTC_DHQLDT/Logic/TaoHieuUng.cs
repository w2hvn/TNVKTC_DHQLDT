using System;
using System.Collections;
using System.IO;
using System.Xml;
using TerraExplorerX;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000037 RID: 55
	public class TaoHieuUng
	{
		// Token: 0x0600037A RID: 890 RVA: 0x000029B4 File Offset: 0x00000BB4
		public TaoHieuUng(SGWorld65 _sgworld)
		{
			this.sgworld = _sgworld;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00043B84 File Offset: 0x00041D84
		public bool ReadInfo(string filename, ref ArrayList arrinfo)
		{
			FrmWait frmWait = new FrmWait();
			bool result;
			try
			{
				FileStream fileStream = File.OpenRead(filename);
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileStream);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				ArrayList arrayList = new ArrayList();
				arrinfo = new ArrayList();
				int num = 0;
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.Name.Trim() == "HieuUng3D")
					{
						ThongTinHieuUng3D thongTinHieuUng3D = new ThongTinHieuUng3D(this.sgworld);
						thongTinHieuUng3D.XMLToObject(xmlNode.InnerXml.Replace("\r\n", ""));
						arrinfo.Add(thongTinHieuUng3D);
						num++;
						frmWait.SetValue(num);
					}
				}
				fileStream.Close();
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00043CB0 File Offset: 0x00041EB0
		public bool WriteInfo(string filename, ArrayList arrinfo)
		{
			bool result;
			try
			{
				try
				{
					if (File.Exists(filename))
					{
						File.Delete(filename);
					}
				}
				catch (Exception ex) { Console.WriteLine(ex.Message); }
				using (XmlWriter xmlWriter = XmlWriter.Create(filename))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("HieuUng3Ds");
					for (int i = 0; i < arrinfo.Count; i++)
					{
						xmlWriter.WriteStartElement("HieuUng3D");
						xmlWriter.WriteRaw(((ThongTinHieuUng3D)arrinfo[i]).ExportToXML());
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndDocument();
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x040002CF RID: 719
		public SGWorld65 sgworld;
	}
}
