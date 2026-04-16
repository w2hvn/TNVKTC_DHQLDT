using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200000D RID: 13
	public partial class FrmChuyenFont : Form
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00002196 File Offset: 0x00000396
		public FrmChuyenFont()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0001F088 File Offset: 0x0001D288
		private void FrmChuyenFont_Load(object sender, EventArgs e)
		{
			try
			{
				foreach (FontFamily fontFamily in FontFamily.Families)
				{
					this.cb_Fonts.Items.Add(fontFamily.Name);
				}
				this.cb_Fonts.Text = "VNI-Helve-Condense";
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.cb_Fonts.SelectedItem == null || this.cb_Fonts.Text.Trim() == "")
				{
					MessageBox.Show("Chưa chọn font để chuyển", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
					while (selectedElements.MoveNext())
					{
						if (selectedElements.Current.Type == MsdElementType.Text)
						{
							TextStyle textStyle = selectedElements.Current.AsTextElement().TextStyle;
							textStyle.Font =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Fonts.Find(textStyle.Font.Type, this.cb_Fonts.Text.Trim(), null);
							selectedElements.Current.AsTextElement().TextStyle = textStyle;
							selectedElements.Current.Redraw(MsdDrawingMode.Normal);
							selectedElements.Current.Rewrite();
						}
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}
	}
}
