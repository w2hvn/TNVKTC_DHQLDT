using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	public partial class FrmChuyenFont : Form
	{
		public FrmChuyenFont()
		{
			this.InitializeComponent();
		}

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
