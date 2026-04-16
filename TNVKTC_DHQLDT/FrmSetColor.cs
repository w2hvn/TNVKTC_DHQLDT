using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using ColorBusiness;
using DataBase;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200001C RID: 28
	public partial class FrmSetColor : Form
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x00030620 File Offset: 0x0002E820
		private void Init()
		{
			try
			{
				this.Ta_GD1.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD1.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD1.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD1.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Ta_GD2.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD2.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD2.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD2.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Ta_GD3.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD3.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD3.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD3.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Ta_GD4.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD4.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD4.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD4.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Ta_GD5.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD5.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD5.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD5.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Ta_GD6.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD6.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD6.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD6.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Ta_GD7.DrawMode = DrawMode.OwnerDrawVariable;
				this.Ta_GD7.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Ta_GD7.DrawItem += this.Ta_GD1_DrawItem;
				this.Ta_GD7.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD1.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD1.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD1.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD1.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD2.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD2.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD2.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD2.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD3.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD3.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD3.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD3.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD4.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD4.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD4.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD4.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD5.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD5.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD5.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD5.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD6.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD6.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD6.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD6.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Dich_GD7.DrawMode = DrawMode.OwnerDrawVariable;
				this.Dich_GD7.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Dich_GD7.DrawItem += this.Ta_GD1_DrawItem;
				this.Dich_GD7.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Chinh_Ta.DrawMode = DrawMode.OwnerDrawVariable;
				this.Chinh_Ta.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Chinh_Ta.DrawItem += this.Ta_GD1_DrawItem;
				this.Chinh_Ta.MeasureItem += this.Ta_GD1_MeasureItem;
				this.Chinh_Dich.DrawMode = DrawMode.OwnerDrawVariable;
				this.Chinh_Dich.DropDownStyle = ComboBoxStyle.DropDownList;
				this.Chinh_Dich.DrawItem += this.Ta_GD1_DrawItem;
				this.Chinh_Dich.MeasureItem += this.Ta_GD1_MeasureItem;
				this.cb_BinhChung.DrawMode = DrawMode.OwnerDrawVariable;
				this.cb_BinhChung.DropDownStyle = ComboBoxStyle.DropDownList;
				this.cb_BinhChung.DrawItem += this.Ta_GD1_DrawItem;
				this.cb_BinhChung.MeasureItem += this.Ta_GD1_MeasureItem;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Init is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00030B5C File Offset: 0x0002ED5C
		public FrmSetColor(Bentley.Interop.MicroStationDGN.Application microapp, MauTheoGiaiDoan cmau)
		{
			try
			{
				this.InitializeComponent();
				this.MicroApp = microapp;
				this.cMauTheoGiaiDoan = cmau;
				ColorTable colorTable = this.MicroApp.ActiveDesignFile.ExtractColorTable();
				int[] array = new int[255];
				for (int i = 0; i < 255; i++)
				{
					array[i] = colorTable.GetColorAtIndex(i);
				}
				this.ArrColor = array;
				this.Init();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function FrmSetColor is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00030C10 File Offset: 0x0002EE10
		public FrmSetColor()
		{
			try
			{
				this.InitializeComponent();
				this.MicroApp = new ApplicationClass();
				ColorTable colorTable = this.MicroApp.ActiveDesignFile.ExtractColorTable();
				int[] array = new int[255];
				for (int i = 0; i < 255; i++)
				{
					array[i] = colorTable.GetColorAtIndex(i);
				}
				this.ArrColor = array;
				this.Init();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function FrmSetColor is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002288 File Offset: 0x00000488
		private void Ta_GD1_MeasureItem(object sender, MeasureItemEventArgs e)
		{
			e.ItemHeight = 40;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00030CC4 File Offset: 0x0002EEC4
		private void Ta_GD1_DrawItem(object sender, DrawItemEventArgs e)
		{
			try
			{
				if (e.Index < 0)
				{
					e.DrawBackground();
					e.DrawFocusRectangle();
				}
				else if (e.Index <= this.ArrColor.Length - 1)
				{
					byte[] bytes = BitConverter.GetBytes(Convert.ToInt32(this.ArrColor.GetValue(e.Index)));
					if (!BitConverter.IsLittleEndian)
					{
						Array.Reverse(bytes);
					}
					byte red = bytes[0];
					byte green = bytes[1];
					byte blue = bytes[2];
					Color color = Color.FromArgb((int)red, (int)green, (int)blue);
					Rectangle rect = new Rectangle(2, e.Bounds.Top + 2, e.Bounds.Width, e.Bounds.Height - 2);
					e.DrawBackground();
					e.DrawFocusRectangle();
					Brush brush;
					if (e.State == DrawItemState.Selected)
					{
						brush = Brushes.White;
					}
					else
					{
						brush = Brushes.Black;
					}
					e.Graphics.DrawRectangle(new Pen(color), rect);
					e.Graphics.FillRectangle(new SolidBrush(color), rect);
					rect.Inflate(1, 1);
					e.Graphics.DrawRectangle(Pens.Black, rect);
					System.Drawing.Font font = new System.Drawing.Font("Times New Roman", 14f);
					e.Graphics.DrawString(e.Index.ToString(), font, brush, (float)(e.Bounds.Height + 5), (float)((e.Bounds.Height - font.Height) / 2 + e.Bounds.Top));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Ta_GD1_DrawItem is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00030EC8 File Offset: 0x0002F0C8
		private void FrmSetColor_Load(object sender, EventArgs e)
		{
			try
			{
				if (this.MicroApp == null)
				{
					MessageBox.Show("Chưa khởi tạo được chương trình", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					this.DestroyHandle();
				}
				if (this.ArrColor != null && this.ArrColor.Length > 0)
				{
					for (int i = 0; i < this.ArrColor.Length; i++)
					{
						this.Ta_GD1.Items.Add(i.ToString());
						this.Ta_GD2.Items.Add(i.ToString());
						this.Ta_GD3.Items.Add(i.ToString());
						this.Ta_GD4.Items.Add(i.ToString());
						this.Ta_GD5.Items.Add(i.ToString());
						this.Ta_GD6.Items.Add(i.ToString());
						this.Ta_GD7.Items.Add(i.ToString());
						this.Dich_GD1.Items.Add(i.ToString());
						this.Dich_GD2.Items.Add(i.ToString());
						this.Dich_GD3.Items.Add(i.ToString());
						this.Dich_GD4.Items.Add(i.ToString());
						this.Dich_GD5.Items.Add(i.ToString());
						this.Dich_GD6.Items.Add(i.ToString());
						this.Dich_GD7.Items.Add(i.ToString());
						this.Chinh_Dich.Items.Add(i.ToString());
						this.Chinh_Ta.Items.Add(i.ToString());
						this.cb_BinhChung.Items.Add(i.ToString());
					}
					int num = 0;
					int num2 = 0;
					this.cMauTheoGiaiDoan.LayMauChinh(ref num, ref num2);
					this.Chinh_Ta.Text = num.ToString();
					this.Chinh_Dich.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan1(ref num, ref num2);
					this.Ta_GD1.Text = num.ToString();
					this.Dich_GD1.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan2(ref num, ref num2);
					this.Ta_GD2.Text = num.ToString();
					this.Dich_GD2.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan3(ref num, ref num2);
					this.Ta_GD3.Text = num.ToString();
					this.Dich_GD3.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan4(ref num, ref num2);
					this.Ta_GD4.Text = num.ToString();
					this.Dich_GD4.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan5(ref num, ref num2);
					this.Ta_GD5.Text = num.ToString();
					this.Dich_GD5.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan6(ref num, ref num2);
					this.Ta_GD6.Text = num.ToString();
					this.Dich_GD6.Text = num2.ToString();
					this.cMauTheoGiaiDoan.LayGiaiDoan7(ref num, ref num2);
					this.Ta_GD7.Text = num.ToString();
					this.Dich_GD7.Text = num2.ToString();
					int num3 = 0;
					this.cMauTheoGiaiDoan.LayMauBinhChung(ref num3);
					this.cb_BinhChung.Text = num3.ToString();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Đã xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.DestroyHandle();
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000021C2 File Offset: 0x000003C2
		private void b_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0003130C File Offset: 0x0002F50C
		private void b_ChapNhan_Click(object sender, EventArgs e)
		{
			try
			{
				ColorBusiness.ColorBusiness colorBusiness = new ColorBusiness.ColorBusiness();
				if (colorBusiness.UpdateMauTheoGiaiDoan(this.ArrColor, this.Chinh_Ta, this.Chinh_Dich, this.cb_BinhChung, this.Ta_GD1, this.Ta_GD2, this.Ta_GD3, this.Ta_GD4, this.Ta_GD5, this.Ta_GD6, this.Ta_GD7, this.Dich_GD1, this.Dich_GD2, this.Dich_GD3, this.Dich_GD4, this.Dich_GD5, this.Dich_GD6, this.Dich_GD7))
				{
					MessageBox.Show("Cập nhật màu vẽ theo các giai đoạnt thành công", "Thông báo");
					this.DestroyHandle();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select ChapNhan is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x04000199 RID: 409
		public Bentley.Interop.MicroStationDGN.Application MicroApp;

		// Token: 0x0400019A RID: 410
		private Array ArrColor;

		// Token: 0x0400019B RID: 411
		public MauTheoGiaiDoan cMauTheoGiaiDoan;
	}
}
