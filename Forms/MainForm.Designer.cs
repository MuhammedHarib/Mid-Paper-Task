// ================================================================
//  SmartStudentSystem – Forms/MainForm.Designer.cs
//  Dark-mode redesign  |  net10.0-windows
// ================================================================

using System.Drawing;
using System.Windows.Forms;

namespace SmartStudentSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private static readonly Color C_BG       = Color.FromArgb(18,  18,  24);
        private static readonly Color C_SURFACE  = Color.FromArgb(28,  28,  38);
        private static readonly Color C_SURFACE2 = Color.FromArgb(40,  40,  55);
        private static readonly Color C_BORDER   = Color.FromArgb(55,  55,  75);
        private static readonly Color C_ACCENT   = Color.FromArgb(99, 102, 241);
        private static readonly Color C_ACCENT2  = Color.FromArgb(139,  92, 246);
        private static readonly Color C_TEXT     = Color.FromArgb(220, 220, 235);
        private static readonly Color C_MUTED    = Color.FromArgb(130, 130, 155);
        private static readonly Color C_GREEN    = Color.FromArgb( 52, 211, 153);
        private static readonly Color C_ORANGE   = Color.FromArgb(251, 146,  60);

        private Panel   pnlHeader    = null!;
        private Label   lblAppTitle  = null!;
        private Label   lblSubtitle  = null!;
        private Panel   pnlInput     = null!;
        private Label   lblInputTitle= null!;

        private Label   lblId        = null!;  private TextBox txtId        = null!;
        private Label   lblName      = null!;  private TextBox txtName      = null!;
        private Label   lblAge       = null!;  private TextBox txtAge       = null!;
        private Label   lblMath      = null!;  private TextBox txtMath      = null!;
        private Label   lblEnglish   = null!;  private TextBox txtEnglish   = null!;
        private Label   lblScience   = null!;  private TextBox txtScience   = null!;
        private Label   lblUrdu      = null!;  private TextBox txtUrdu      = null!;
        private Label   lblIslamiat  = null!;  private TextBox txtIslamiat  = null!;

        private Button  btnAdd        = null!;
        private Button  btnClear      = null!;
        private Button  btnViewAll    = null!;
        private Button  btnShowResult = null!;
        private Button  btnRetrain    = null!;

        private Panel   pnlList      = null!;
        private Label   lblListTitle = null!;
        private ListBox lstStudents  = null!;

        private Panel   pnlResult       = null!;
        private Label   lblResultTitle  = null!;
        private Label   lblResultId     = null!;
        private Label   lblResultName   = null!;

        private Label   lblRMath      = null!;  private TextBox txtRMath        = null!;
        private Label   lblREnglish   = null!;  private TextBox txtREnglish     = null!;
        private Label   lblRScience   = null!;  private TextBox txtRScience     = null!;
        private Label   lblRUrdu      = null!;  private TextBox txtRUrdu        = null!;
        private Label   lblRIslamiat  = null!;  private TextBox txtRIslamiat    = null!;
        private Label   lblAvgH       = null!;  private TextBox txtAverage      = null!;
        private Label   lblGradeH     = null!;  private TextBox txtGrade        = null!;

        private Label   lblRuleH      = null!;
        private Label   lblRuleResult = null!;
        private Label   lblMLH        = null!;
        private Label   lblMLResult   = null!;
        private Label   lblConfH      = null!;  private TextBox txtMLConfidence = null!;
        private Label   lblScoreH     = null!;  private TextBox txtMLScore      = null!;

        private StatusStrip          statusStrip = null!;
        private ToolStripStatusLabel ssLabel     = null!;
        private Label                lblMetrics  = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text          = "🎓 Smart Student Result Prediction System";
            Size          = new Size(1280, 800);
            MinimumSize   = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = C_BG;
            Font          = new Font("Segoe UI", 9f);

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = C_SURFACE };

            var accentBar = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = C_ACCENT };

            lblAppTitle = new Label
            {
                Text = "🎓  Smart Student Result Prediction System",
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                ForeColor = C_TEXT, AutoSize = true, Location = new Point(22, 10)
            };
            lblSubtitle = new Label
            {
                Text = "Department of Computer Science  |  ML.NET  |  .NET 10  |  Dark Mode",
                Font = new Font("Segoe UI", 9f),
                ForeColor = C_MUTED, AutoSize = true, Location = new Point(25, 46)
            };
            pnlHeader.Controls.AddRange(new Control[] { lblAppTitle, lblSubtitle, accentBar });

            // ── Left: Input ───────────────────────────────────────────────────
            pnlInput = new Panel { Width = 345, Dock = DockStyle.Left, BackColor = C_SURFACE, Padding = new Padding(18,15,18,10) };

            lblInputTitle = DL("➕  Student Data Entry", new Point(18,14), 10f, FontStyle.Bold, C_TEXT);

            int y = 50;
            (lblId,       txtId)       = MRow("Student ID *",   new Point(18,y)); y+=56;
            (lblName,     txtName)     = MRow("Full Name *",    new Point(18,y)); y+=56;
            (lblAge,      txtAge)      = MRow("Age *",          new Point(18,y)); y+=56;

            var lblMarks = DL("Subject Marks  (0 – 100)", new Point(18,y), 8.5f, FontStyle.Bold|FontStyle.Italic, C_MUTED);
            y += 22;

            (lblMath,     txtMath)     = MRow("Mathematics *",  new Point(18,y)); y+=52;
            (lblEnglish,  txtEnglish)  = MRow("English *",      new Point(18,y)); y+=52;
            (lblScience,  txtScience)  = MRow("Science *",      new Point(18,y)); y+=52;
            (lblUrdu,     txtUrdu)     = MRow("Urdu *",         new Point(18,y)); y+=52;
            (lblIslamiat, txtIslamiat) = MRow("Islamiat *",     new Point(18,y)); y+=62;

            btnAdd        = MBtn("✅  Add Student",       new Point(18,y), C_GREEN,   Color.FromArgb(18,18,24)); y+=46;
            btnClear      = MBtn("🗑  Clear Form",        new Point(18,y), C_SURFACE2, C_MUTED); y+=46;
            btnShowResult = MBtn("🔍  Show Selected",     new Point(18,y), C_ACCENT,  Color.White); y+=46;
            btnViewAll    = MBtn("📋  View All Records",  new Point(18,y), C_ACCENT2, Color.White); y+=46;
            btnRetrain    = MBtn("🔄  Retrain Model",    new Point(18,y), C_ORANGE,  Color.FromArgb(18,18,24));

            btnAdd.Click        += btnAdd_Click;
            btnClear.Click      += btnClear_Click;
            btnShowResult.Click += btnShowResult_Click;
            btnViewAll.Click    += btnViewAll_Click;
            btnRetrain.Click    += btnRetrain_Click;

            pnlInput.Controls.AddRange(new Control[]
            {
                lblInputTitle, lblMarks,
                lblId, txtId, lblName, txtName, lblAge, txtAge,
                lblMath, txtMath, lblEnglish, txtEnglish,
                lblScience, txtScience, lblUrdu, txtUrdu,
                lblIslamiat, txtIslamiat,
                btnAdd, btnClear, btnShowResult, btnViewAll, btnRetrain
            });

            // ── Middle: List ──────────────────────────────────────────────────
            pnlList = new Panel { Width = 262, Dock = DockStyle.Left, BackColor = C_BG, Padding = new Padding(10,15,10,10) };
            lblListTitle = DL("👥  Students Added", new Point(10,14), 10f, FontStyle.Bold, C_TEXT);
            lstStudents = new ListBox
            {
                Location = new Point(10,48), Size = new Size(240,590),
                Font = new Font("Segoe UI",9f), BorderStyle = BorderStyle.FixedSingle,
                BackColor = C_SURFACE, ForeColor = C_TEXT, SelectionMode = SelectionMode.One, IntegralHeight = false
            };
            lstStudents.SelectedIndexChanged += (s,e) => btnShowResult.Enabled = lstStudents.SelectedIndex >= 0;
            pnlList.Controls.AddRange(new Control[] { lblListTitle, lstStudents });

            // ── Right: Results ────────────────────────────────────────────────
            pnlResult = new Panel { Dock = DockStyle.Fill, BackColor = C_BG, Padding = new Padding(24,15,24,15) };

            lblResultTitle = DL("📊  Prediction Results", new Point(24,14), 10f, FontStyle.Bold, C_TEXT);
            lblResultId    = DL("—", new Point(24,50), 14f, FontStyle.Bold, C_ACCENT);
            lblResultName  = DL("Select or add a student", new Point(24,72), 11f, FontStyle.Regular, C_MUTED);

            int ry = 108;
            (lblRMath,     txtRMath)     = MRRow("Mathematics", new Point(24,ry)); ry+=40;
            (lblREnglish,  txtREnglish)  = MRRow("English",     new Point(24,ry)); ry+=40;
            (lblRScience,  txtRScience)  = MRRow("Science",     new Point(24,ry)); ry+=40;
            (lblRUrdu,     txtRUrdu)     = MRRow("Urdu",        new Point(24,ry)); ry+=40;
            (lblRIslamiat, txtRIslamiat) = MRRow("Islamiat",    new Point(24,ry)); ry+=52;

            var sep = new Panel { Location = new Point(24,ry), Size = new Size(560,1), BackColor = C_BORDER };
            ry += 14;

            (lblAvgH,   txtAverage) = MRRow("Average %", new Point(24,ry)); ry+=40;
            (lblGradeH, txtGrade)   = MRRow("Grade",     new Point(24,ry)); ry+=54;

            lblRuleH      = DL("📐  Rule-Based Result", new Point(24,ry), 10f, FontStyle.Bold, C_TEXT); ry+=36;
            lblRuleResult = DL("—", new Point(24,ry), 22f, FontStyle.Bold, C_MUTED); ry+=58;

            lblMLH      = DL("🤖  ML.NET Prediction  (FastTree Binary Classification)", new Point(24,ry), 10f, FontStyle.Bold, C_TEXT); ry+=36;
            lblMLResult = DL("—", new Point(24,ry), 22f, FontStyle.Bold, C_MUTED); ry+=54;

            (lblConfH,  txtMLConfidence) = MRRow("Confidence", new Point(24,ry)); ry+=40;
            (lblScoreH, txtMLScore)      = MRRow("Raw Score",  new Point(24,ry)); ry+=52;

            lblMetrics = new Label
            {
                Location = new Point(24,ry), AutoSize = true,
                Font = new Font("Segoe UI",8.5f,FontStyle.Italic),
                ForeColor = C_MUTED, BackColor = Color.Transparent,
                Text = "Model metrics will appear here after training…"
            };

            pnlResult.Controls.AddRange(new Control[]
            {
                lblResultTitle, lblResultId, lblResultName, sep,
                lblRMath, txtRMath, lblREnglish, txtREnglish,
                lblRScience, txtRScience, lblRUrdu, txtRUrdu,
                lblRIslamiat, txtRIslamiat,
                lblAvgH, txtAverage, lblGradeH, txtGrade,
                lblRuleH, lblRuleResult, lblMLH, lblMLResult,
                lblConfH, txtMLConfidence, lblScoreH, txtMLScore,
                lblMetrics
            });

            // ── Status bar ────────────────────────────────────────────────────
            statusStrip = new StatusStrip { BackColor = C_SURFACE, SizingGrip = false };
            ssLabel = new ToolStripStatusLabel { ForeColor = C_MUTED, Font = new Font("Segoe UI",8.5f), Text = "Initialising…" };
            statusStrip.Items.Add(ssLabel);

            Controls.AddRange(new Control[] { pnlResult, pnlList, pnlInput, pnlHeader, statusStrip });
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private Label DL(string text, Point loc, float size, FontStyle style, Color color) => new Label
        {
            Text = text, Location = loc, AutoSize = true,
            Font = new Font("Segoe UI", size, style),
            ForeColor = color, BackColor = Color.Transparent
        };

        private (Label, TextBox) MRow(string cap, Point loc)
        {
            var lbl = new Label { Text = cap, Location = loc, AutoSize = true, Font = new Font("Segoe UI",8.5f), ForeColor = C_MUTED, BackColor = Color.Transparent };
            var txt = new TextBox { Location = new Point(loc.X, loc.Y+18), Width = 298, Font = new Font("Segoe UI",10f), BorderStyle = BorderStyle.FixedSingle, BackColor = C_SURFACE2, ForeColor = C_TEXT };
            return (lbl, txt);
        }

        private (Label, TextBox) MRRow(string cap, Point loc)
        {
            var lbl = new Label { Text = cap, Location = loc, Size = new Size(130,22), Font = new Font("Segoe UI",8.5f), ForeColor = C_MUTED, TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent };
            var txt = new TextBox { Location = new Point(loc.X+135, loc.Y), Width = 200, Font = new Font("Segoe UI",9.5f), ReadOnly = true, BorderStyle = BorderStyle.FixedSingle, BackColor = C_SURFACE, ForeColor = C_TEXT };
            return (lbl, txt);
        }

        private Button MBtn(string text, Point loc, Color bg, Color fg)
        {
            var btn = new Button { Text = text, Location = loc, Size = new Size(300,38), Font = new Font("Segoe UI",9.5f,FontStyle.Bold), BackColor = bg, ForeColor = fg, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = C_BORDER;
            return btn;
        }
    }
}
