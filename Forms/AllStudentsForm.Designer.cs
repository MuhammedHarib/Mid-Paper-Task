// ================================================================
//  SmartStudentSystem – Forms/AllStudentsForm.Designer.cs
//  Dark-mode redesign  |  net10.0-windows
// ================================================================

using System.Drawing;
using System.Windows.Forms;

namespace SmartStudentSystem.Forms
{
    partial class AllStudentsForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel              pnlHeader   = null!;
        private Label              lblTitle    = null!;
        private Label              lblTotal    = null!;
        private DataGridView       dgvStudents = null!;
        private Panel              pnlFooter   = null!;
        private Button             btnExport   = null!;
        private Button             btnClose    = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var C_BG      = Color.FromArgb(18,  18,  24);
            var C_SURFACE = Color.FromArgb(28,  28,  38);
            var C_ACCENT  = Color.FromArgb(99, 102, 241);
            var C_TEXT    = Color.FromArgb(220, 220, 235);
            var C_MUTED   = Color.FromArgb(130, 130, 155);
            var C_BORDER  = Color.FromArgb(55,  55,  75);
            var C_GREEN   = Color.FromArgb(52,  211, 153);
            var C_RED     = Color.FromArgb(248, 113, 113);
            var C_ROW_ALT = Color.FromArgb(32,  32,  44);

            Text          = "📋 All Student Records — Smart Result Prediction System";
            Size          = new Size(1100, 620);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize   = new Size(900, 500);
            BackColor     = C_BG;
            Font          = new Font("Segoe UI", 9f);

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = C_SURFACE };

            var accentBar = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = C_ACCENT };

            lblTitle = new Label
            {
                Text = "📋  All Student Records",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = C_TEXT, AutoSize = false,
                Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft, Width = 400
            };
            lblTotal = new Label
            {
                Text = "Loading…",
                Font = new Font("Segoe UI", 10f),
                ForeColor = C_MUTED, AutoSize = false,
                Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight, Width = 400
            };
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblTotal, accentBar });

            // ── DataGridView ─────────────────────────────────────────────────
            dgvStudents = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = C_BG,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                GridColor = C_BORDER,
                EnableHeadersVisualStyles = false,
                DefaultCellStyle = { BackColor = C_BG, ForeColor = C_TEXT, SelectionBackColor = C_ACCENT, SelectionForeColor = Color.White },
                AlternatingRowsDefaultCellStyle = { BackColor = C_ROW_ALT, ForeColor = C_TEXT }
            };
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = C_SURFACE;
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = C_TEXT;
            dgvStudents.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvStudents.ColumnHeadersHeight = 36;
            dgvStudents.RowTemplate.Height  = 28;

            string[] cols = { "ID","Name","Age","Math","English","Science","Urdu","Islamiat","Average","Grade","Result","ML Pred." };
            foreach (var col in cols)
                dgvStudents.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = col, SortMode = DataGridViewColumnSortMode.Automatic });

            // ── Footer ────────────────────────────────────────────────────────
            pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 55, BackColor = C_SURFACE, Padding = new Padding(15,10,15,10) };

            btnExport = new Button
            {
                Text = "⬇  Export CSV", Size = new Size(130,35), Location = new Point(15,10),
                BackColor = C_GREEN, ForeColor = C_BG, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI",9f,FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += btnExport_Click;

            btnClose = new Button
            {
                Text = "✖  Close", Size = new Size(110,35), Location = new Point(160,10),
                BackColor = C_RED, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI",9f,FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += btnClose_Click;

            pnlFooter.Controls.AddRange(new Control[] { btnExport, btnClose });
            Controls.AddRange(new Control[] { dgvStudents, pnlHeader, pnlFooter });
        }
    }
}
