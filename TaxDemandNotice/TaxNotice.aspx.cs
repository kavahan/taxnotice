using iTextSharp.text;
using iTextSharp.text.pdf;
using Npgsql;
using System;
using System.Configuration;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TaxDemandNotice
{
    public partial class TaxNotice : System.Web.UI.Page
    {
        string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(constr))
                {
                    string query = "SELECT DISTINCT o.regn_no as regnNo, o.off_cd as off_Cd, o.regn_dt as regnDate, " +
                                   "o.owner_name as owner, o.f_name, t.tax_upto AS expiry " +
                                   "FROM vow4.vt_owner o " +
                                   "INNER JOIN (SELECT regn_no, MAX(tax_upto) AS max_tax_upto FROM vow4.vt_tax GROUP BY regn_no) lt " +
                                   "ON o.regn_no = lt.regn_no " +
                                   "INNER JOIN vow4.vt_tax t ON t.regn_no = lt.regn_no AND t.tax_upto = lt.max_tax_upto " +
                                   "WHERE lt.max_tax_upto < CURRENT_DATE ORDER BY t.tax_upto DESC;";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        
                        cmd.CommandTimeout = 120; // 2 minutes, adjust as needed

                        con.Open();
                        NpgsqlDataReader dr = cmd.ExecuteReader();
                        GridView1.DataSource = dr;
                        GridView1.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

        //protected void btnPrint_Click(object sender, EventArgs e)
        //{
        //    Document doc = new Document(PageSize.A4, 50, 50, 80, 50);
        //    using (MemoryStream ms = new MemoryStream())
        //    {
        //        PdfWriter.GetInstance(doc, ms);
        //        doc.Open();

        //        string logoPath = Server.MapPath("~/Content/images/rto_logo.png"); // Optional logo

        //        foreach (GridViewRow row in GridView1.Rows)
        //        {
        //            CheckBox chk = row.FindControl("chkSelect") as CheckBox;
        //            if (chk != null && chk.Checked)
        //            {
        //                string regnNo = row.Cells[1].Text;
        //                string regnDate = row.Cells[2].Text;
        //                string owner = row.Cells[3].Text;
        //                string expiry = row.Cells[4].Text;

        //                if (File.Exists(logoPath))
        //                {
        //                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
        //                    logo.ScaleAbsolute(60f, 60f);
        //                    logo.Alignment = Element.ALIGN_LEFT;
        //                    doc.Add(logo);
        //                }

        //                Paragraph header = new Paragraph("Regional Transport Office", new Font(Font.FontFamily.HELVETICA, 16, Font.BOLD));
        //                header.Alignment = Element.ALIGN_CENTER;
        //                doc.Add(header);

        //                doc.Add(new Paragraph("\n"));

        //                Paragraph p1 = new Paragraph(
        //                    $"Notice: The vehicle number {regnNo}, registered on {regnDate}, owned by {owner}, has expired fitness on {expiry}. " +
        //                    $"The vehicle is required to undergo fitness testing at the RTO office.",
        //                    new Font(Font.FontFamily.TIMES_ROMAN, 12));
        //                p1.SpacingAfter = 20f;
        //                doc.Add(p1);

        //                Paragraph p2 = new Paragraph("Thanks and regards,\nRTO Office",
        //                    new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.ITALIC));
        //                doc.Add(p2);

        //                doc.NewPage();
        //            }
        //        }

        //        doc.Close();



        //        Response.Clear();
        //        Response.ContentType = "application/pdf";
        //        Response.AddHeader("Content-Disposition", "inline; filename=Notices.pdf"); 
        //        Response.OutputStream.Write(ms.ToArray(), 0, ms.ToArray().Length);
        //        Response.Flush();
        //        Response.End();

        //    }
        //}

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.Append("<html><head>");
            sb.Append("<title>Print Notice</title>");
            sb.Append("<style>");
            sb.Append("body { font-family: 'Times New Roman', Times, serif; margin: 40px; }");
            sb.Append("h2 { text-align: center; font-weight: bold; margin-bottom: 20px; }");
            sb.Append("p { font-size: 14px; line-height: 1.5; margin-bottom: 20px; }");
            sb.Append("img { width: 60px; height: 60px; float: left; margin-right: 15px; }");
            sb.Append(".notice { page-break-after: always; clear: both; }");
            sb.Append("</style>");
            sb.Append("</head><body>");

            bool anySelected = false;
            foreach (GridViewRow row in GridView1.Rows)
            {
                CheckBox chk = row.FindControl("chkSelect") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    anySelected = true;

                    string regnNo = row.Cells[1].Text;
                    string regnDate = row.Cells[2].Text;
                    string owner = row.Cells[3].Text;
                    string expiry = row.Cells[4].Text;

                    string logoUrl = ResolveUrl("~/Content/images/rto_logo.png");

                    sb.Append("<div class='notice'>");
                    sb.AppendFormat("<img src='{0}' alt='RTO Logo' />", logoUrl);
                    sb.Append("<h2>Regional Transport Office</h2>");
                    sb.AppendFormat("<p>Notice: The vehicle number <strong>{0}</strong>, registered on <strong>{1}</strong>, owned by <strong>{2}</strong>, has expired fitness on <strong>{3}</strong>. The vehicle is required to undergo fitness testing at the RTO office.</p>",
                                    regnNo, regnDate, owner, expiry);
                    sb.Append("<p>Thanks and regards,<br />RTO Office</p>");
                    sb.Append("</div>");
                }
            }

            sb.Append("</body></html>");

            if (!anySelected)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please select at least one row to print.');", true);
                return;
            }

            // Escape for JavaScript string
            string noticeHtml = sb.ToString()
                .Replace("\\", "\\\\")
                .Replace("\r", "")
                .Replace("\n", "")
                .Replace("'", "\\'")
                .Replace("\"", "\\\"");

            string script = $@"
        var newWin = window.open('', '_blank');
        if (newWin) {{
            newWin.document.open();
            newWin.document.write('{noticeHtml}');
            newWin.document.close();
            newWin.focus();
            newWin.print();
            // newWin.close();
        }} else {{
            alert('Popup blocked! Please allow popups for this site.');
        }}
    ";

            ScriptManager.RegisterStartupScript(this, GetType(), "PrintNotice", script, true);
        }

    }
}
