using System.Globalization;
using System.Reflection;
using APRILSI.Functions;

namespace APRILSI.Application
{
    public partial class Form1 : Form
    {
        // ---------- Theme ----------
        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Slate800 = Color.FromArgb(30, 41, 59);
        private static readonly Color Slate700 = Color.FromArgb(51, 65, 85);
        private static readonly Color Slate600 = Color.FromArgb(71, 85, 105);
        private static readonly Color Slate500 = Color.FromArgb(100, 116, 139);
        private static readonly Color Slate400 = Color.FromArgb(148, 163, 184);
        private static readonly Color Slate300 = Color.FromArgb(203, 213, 225);
        private static readonly Color Slate200 = Color.FromArgb(226, 232, 240);
        private static readonly Color Slate100 = Color.FromArgb(241, 245, 249);
        private static readonly Color Slate50 = Color.FromArgb(248, 250, 252);
        private static readonly Color Canvas = Color.FromArgb(244, 246, 251);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color IndigoDark = Color.FromArgb(67, 56, 202);
        private static readonly Color Cyan = Color.FromArgb(8, 145, 178);
        private static readonly Color Amber = Color.FromArgb(217, 119, 6);
        private static readonly Color Emerald = Color.FromArgb(5, 150, 105);
        private static readonly Color Red = Color.FromArgb(185, 28, 28);

        private static readonly Font RemarkTrueFont = new("Segoe UI", 9F, FontStyle.Bold);

        private enum StatusKind { Info, Success, Error }

        private readonly SessionManager _sessions = new();
        private int? _activeSessionId = null;
        private bool? _wideLayout = null;

        public Form1()
        {
            InitializeComponent();
            BuildGridColumns();
            ApplyTheme();

            DoubleBuffered = true;
            EnableDoubleBuffer(dgvTable);
            LoadFormIcon();
            BindEvents();
            UpdateContentLayout();

            AcceptButton = btnCompute;
            Shown += (s, e) => txtFunction.Focus();
        }

        // =====================================================================
        // THEME / STYLING (kept out of the designer file on purpose)
        // =====================================================================
        private void ApplyTheme()
        {
            SuspendLayout();
            BackColor = Canvas;

            // ---- Sidebar ----
            pnlSidebar.BackColor = Ink;
            pnlSidebar.Padding = new Padding(20, 26, 20, 20);
            tlpSidebar.BackColor = Ink;

            lblBrand.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Margin = new Padding(0);

            lblBrandSub.Font = new Font("Segoe UI", 9.5F);
            lblBrandSub.ForeColor = Slate400;
            lblBrandSub.Margin = new Padding(2, 0, 0, 0);

            lblFormulaHint.Font = new Font("Consolas", 9F);
            lblFormulaHint.ForeColor = Color.FromArgb(165, 180, 252);
            lblFormulaHint.BackColor = Slate800;
            lblFormulaHint.Padding = new Padding(14, 8, 8, 8);
            lblFormulaHint.TextAlign = ContentAlignment.MiddleLeft;
            lblFormulaHint.Margin = new Padding(0, 22, 0, 0);

            lblSessionsTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSessionsTitle.ForeColor = Slate400;
            lblSessionsTitle.Margin = new Padding(0, 24, 0, 8);

            lstSessions.BackColor = Slate800;
            lstSessions.ForeColor = Slate300;
            lstSessions.BorderStyle = BorderStyle.None;
            lstSessions.Font = new Font("Consolas", 9.5F);
            lstSessions.DrawMode = DrawMode.OwnerDrawFixed;
            lstSessions.ItemHeight = 38;
            lstSessions.Margin = new Padding(0, 0, 0, 10);

            StyleButton(btnClearSessions, Slate800, Slate300, Slate700, Slate700, 8.5F);
            btnClearSessions.Margin = new Padding(0);

            // ---- Main area ----
            pnlMain.BackColor = Canvas;
            pnlMain.Padding = new Padding(24, 22, 24, 22);
            tlpMain.BackColor = Canvas;

            // ---- Input card ----
            StyleCard(pnlInputCard);
            pnlInputCard.Padding = new Padding(20, 12, 20, 12);
            pnlInputCard.Margin = new Padding(0, 0, 0, 14);
            tlpInput.BackColor = Color.White;

            lblInputTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblInputTitle.ForeColor = Indigo;
            lblInputTitle.TextAlign = ContentAlignment.MiddleLeft;

            flpSamples.BackColor = Color.White;
            flpSamples.Margin = new Padding(0);
            flpSamples.Padding = new Padding(0, 3, 0, 0);
            lblPresets.Font = new Font("Segoe UI", 8.5F);
            lblPresets.ForeColor = Slate500;
            lblPresets.Margin = new Padding(0, 6, 8, 0);
            StyleChip(btnSample1);
            StyleChip(btnSample2);
            StyleChip(btnSample3);

            StyleFieldLabel(lblFn);
            StyleFieldLabel(lblX0);
            StyleFieldLabel(lblXA);
            StyleFieldLabel(lblErr);
            StyleFieldLabel(lblMax);
            StyleFieldLabel(lblDec);

            StyleInput(txtFunction);
            StyleInput(txtX0);
            StyleInput(txtXA);
            StyleInput(txtTolerance);
            StyleInput(txtMaxIter);
            numDecimals.Font = new Font("Consolas", 11F);
            numDecimals.Margin = new Padding(0, 0, 0, 0);

            flpActions.BackColor = Color.White;
            flpActions.Margin = new Padding(0);
            flpActions.Padding = new Padding(0, 10, 0, 0);

            StyleButton(btnCompute, Indigo, Color.White, Indigo, IndigoDark, 10F);
            StyleButton(btnUpdate, Ink, Color.White, Ink, Slate800, 9F);
            StyleButton(btnDelete, Color.FromArgb(254, 242, 242), Red, Color.FromArgb(252, 165, 165), Color.FromArgb(254, 226, 226), 9F);
            StyleButton(btnReset, Slate100, Slate600, Slate300, Slate200, 9F);
            btnCompute.Margin = new Padding(0, 0, 10, 0);
            btnUpdate.Margin = new Padding(0, 0, 10, 0);
            btnDelete.Margin = new Padding(0, 0, 10, 0);
            btnReset.Margin = new Padding(0);

            // ---- KPI cards ----
            tlpMetrics.BackColor = Canvas;
            tlpMetrics.Margin = new Padding(0, 0, 0, 14);
            StyleKpi(cardRoot, stripRoot, lblRootTitle, lblRootValue, Indigo, 14);
            StyleKpi(cardFRoot, stripFRoot, lblFRootTitle, lblFRootValue, Cyan, 14);
            StyleKpi(cardError, stripError, lblErrorTitle, lblErrorValue, Amber, 14);
            StyleKpi(cardSteps, stripSteps, lblStepsTitle, lblStepsValue, Emerald, 0);

            // ---- Status banner ----
            StyleCard(pnlBanner);
            pnlBanner.Margin = new Padding(0, 0, 0, 14);
            stripBanner.Width = 5;
            lblStatusBanner.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStatusBanner.Padding = new Padding(16, 0, 8, 0);
            lblStatusBanner.TextAlign = ContentAlignment.MiddleLeft;
            lblStatusBanner.AutoEllipsis = true;
            SetStatus(lblStatusBanner.Text, StatusKind.Info);

            // ---- Table + log cards ----
            tlpContent.BackColor = Canvas;
            tlpContent.Margin = new Padding(0);

            StyleCard(pnlGridCard);
            StyleCard(pnlBreakdownCard);
            StyleCardHeader(lblGridHeader);
            StyleCardHeader(lblBreakdownHeader);

            StyleGrid();

            rtbSteps.ReadOnly = true;
            rtbSteps.BorderStyle = BorderStyle.None;
            rtbSteps.BackColor = Color.FromArgb(250, 251, 255);
            rtbSteps.ForeColor = Ink;
            rtbSteps.Font = new Font("Consolas", 9.5F);
            rtbSteps.ScrollBars = RichTextBoxScrollBars.Both;
            rtbSteps.WordWrap = false;

            ResumeLayout(true);
        }

        private void StyleCard(Panel card)
        {
            card.BackColor = Color.White;
            card.Padding = new Padding(1);
            card.Paint -= DrawCardBorder;
            card.Paint += DrawCardBorder;
            card.Resize -= InvalidateOnResize;
            card.Resize += InvalidateOnResize;
            EnableDoubleBuffer(card);
        }

        private void StyleCardHeader(Label header)
        {
            header.Height = 40;
            header.BackColor = Slate50;
            header.ForeColor = Ink;
            header.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            header.TextAlign = ContentAlignment.MiddleLeft;
            header.Padding = new Padding(16, 0, 0, 0);
        }

        private void StyleKpi(Panel card, Panel strip, Label title, Label value, Color accent, int rightMargin)
        {
            StyleCard(card);
            card.Margin = new Padding(0, 0, rightMargin, 0);

            strip.BackColor = accent;
            strip.Width = 5;

            title.Height = 36;
            title.Padding = new Padding(16, 14, 0, 0);
            title.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            title.ForeColor = Slate500;

            value.Padding = new Padding(16, 0, 0, 6);
            value.Font = new Font("Consolas", 17F, FontStyle.Bold);
            value.ForeColor = Ink;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.AutoEllipsis = true;
        }

        private static void StyleFieldLabel(Label l)
        {
            l.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            l.ForeColor = Slate600;
            l.Margin = new Padding(0, 0, 10, 4);
        }

        private static void StyleInput(TextBox t)
        {
            t.Font = new Font("Consolas", 11F);
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Slate50;
            t.ForeColor = Ink;
            t.Margin = new Padding(0, 0, 10, 0);
        }

        private static void StyleChip(Button b)
        {
            b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            b.Padding = new Padding(6, 1, 6, 1);
            b.Margin = new Padding(0, 0, 6, 0);
            b.MinimumSize = new Size(0, 26);
            b.BackColor = Slate100;
            b.ForeColor = Slate800;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Slate300;
            b.FlatAppearance.MouseOverBackColor = Slate200;
            b.Font = new Font("Segoe UI", 8.5F);
            b.Cursor = Cursors.Hand;
        }

        private static void StyleButton(Button b, Color back, Color fore, Color border, Color hover, float fontSize)
        {
            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = border;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        private void BuildGridColumns()
        {
            dgvTable.Columns.Add(CreateCol("colN", "n", 40, 40));
            dgvTable.Columns.Add(CreateCol("colXn", "x_n", 90, 78));
            dgvTable.Columns.Add(CreateCol("colFXn", "f(x_n)", 90, 78));
            dgvTable.Columns.Add(CreateCol("colDeltaX", "x_n - x_A", 90, 78));
            dgvTable.Columns.Add(CreateCol("colDeltaF", "f(x_n) - f(x_A)", 110, 100));
            dgvTable.Columns.Add(CreateCol("colNextX", "x_(n+1)", 90, 78));
            dgvTable.Columns.Add(CreateCol("colErr", "|x_(n+1) - x_n|", 110, 100));
            dgvTable.Columns.Add(CreateCol("colRemarks", "Remarks", 70, 64));
        }

        private static DataGridViewTextBoxColumn CreateCol(string name, string header, float weight, int minWidth)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                MinimumWidth = minWidth,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private void StyleGrid()
        {
            dgvTable.AllowUserToAddRows = false;
            dgvTable.AllowUserToDeleteRows = false;
            dgvTable.AllowUserToResizeRows = false;
            dgvTable.ReadOnly = true;
            dgvTable.RowHeadersVisible = false;
            dgvTable.ScrollBars = ScrollBars.Both;
            dgvTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTable.MultiSelect = false;
            dgvTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTable.EnableHeadersVisualStyles = false;
            dgvTable.BorderStyle = BorderStyle.None;
            dgvTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTable.GridColor = Slate200;
            dgvTable.BackgroundColor = Color.White;
            dgvTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTable.ColumnHeadersHeight = 38;
            dgvTable.RowTemplate.Height = 32;

            dgvTable.ColumnHeadersDefaultCellStyle.BackColor = Ink;
            dgvTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ink;
            dgvTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvTable.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvTable.DefaultCellStyle.BackColor = Color.White;
            dgvTable.DefaultCellStyle.ForeColor = Slate800;
            dgvTable.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
            dgvTable.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dgvTable.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 48, 163);
            dgvTable.AlternatingRowsDefaultCellStyle.BackColor = Slate50;
        }

        private static void DrawCardBorder(object? sender, PaintEventArgs e)
        {
            if (sender is Control ctrl)
            {
                ControlPaint.DrawBorder(e.Graphics, ctrl.ClientRectangle, Slate300, ButtonBorderStyle.Solid);
            }
        }

        private static void InvalidateOnResize(object? sender, EventArgs e)
        {
            (sender as Control)?.Invalidate();
        }

        // =====================================================================
        // RESPONSIVE: table + log side by side when wide, stacked when narrow
        // =====================================================================
        private void UpdateContentLayout()
        {
            bool wide = tlpContent.ClientSize.Width >= 1000;
            if (_wideLayout == wide) return;
            _wideLayout = wide;

            tlpContent.SuspendLayout();
            tlpContent.ColumnStyles.Clear();
            tlpContent.RowStyles.Clear();

            if (wide)
            {
                tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
                tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
                tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
                tlpContent.SetCellPosition(pnlGridCard, new TableLayoutPanelCellPosition(0, 0));
                tlpContent.SetCellPosition(pnlBreakdownCard, new TableLayoutPanelCellPosition(1, 0));
                pnlGridCard.Margin = new Padding(0, 0, 14, 0);
                pnlBreakdownCard.Margin = new Padding(0);
            }
            else
            {
                tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));
                tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
                tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
                tlpContent.SetCellPosition(pnlGridCard, new TableLayoutPanelCellPosition(0, 0));
                tlpContent.SetCellPosition(pnlBreakdownCard, new TableLayoutPanelCellPosition(0, 1));
                pnlGridCard.Margin = new Padding(0, 0, 0, 14);
                pnlBreakdownCard.Margin = new Padding(0);
            }

            tlpContent.ResumeLayout(true);
        }

        // =====================================================================
        // EVENTS
        // =====================================================================
        private void BindEvents()
        {
            tlpContent.Resize += (s, e) => UpdateContentLayout();

            btnSample1.Click += (s, e) => FillPreset("x^3 - 2*x - 5", "2", "3", "0.0001");
            btnSample2.Click += (s, e) => FillPreset("cos(x) - x", "0", "1", "0.0001");
            btnSample3.Click += (s, e) => FillPreset("e^x - 3*x", "0", "1", "0.0001");

            btnCompute.Click += BtnCompute_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnReset.Click += BtnReset_Click;

            lstSessions.DrawItem += LstSessions_DrawItem;
            lstSessions.SelectedIndexChanged += LstSessions_SelectedIndexChanged;
            btnClearSessions.Click += BtnClearSessions_Click;

            dgvTable.CellFormatting += DgvTable_CellFormatting;
        }

        private void LstSessions_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var bg = new SolidBrush(Slate800))
                e.Graphics.FillRectangle(bg, e.Bounds);

            if (selected)
            {
                using var sel = new SolidBrush(Indigo);
                e.Graphics.FillRectangle(sel, Rectangle.Inflate(e.Bounds, -2, -2));
            }

            var textRect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                lstSessions.Items[e.Index].ToString() ?? string.Empty,
                lstSessions.Font,
                textRect,
                selected ? Color.White : Slate300,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void SetStatus(string message, StatusKind kind)
        {
            Color back, fore, strip;
            switch (kind)
            {
                case StatusKind.Success:
                    back = Color.FromArgb(236, 253, 245); fore = Color.FromArgb(4, 120, 87); strip = Emerald;
                    break;
                case StatusKind.Error:
                    back = Color.FromArgb(254, 242, 242); fore = Red; strip = Red;
                    break;
                default:
                    back = Color.White; fore = Slate600; strip = Slate400;
                    break;
            }

            pnlBanner.BackColor = back;
            lblStatusBanner.BackColor = back;
            lblStatusBanner.ForeColor = fore;
            stripBanner.BackColor = strip;
            lblStatusBanner.Text = message;
        }

        private void FillPreset(string expr, string x0, string xA, string tol)
        {
            txtFunction.Text = expr;
            txtX0.Text = x0;
            txtXA.Text = xA;
            txtTolerance.Text = tol;
            txtMaxIter.Text = "100";
            numDecimals.Value = 6;
            txtFunction.Focus();
        }

        private SolverParameters ParseInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFunction.Text))
                throw new ArgumentException("Please enter a function f(x).");

            if (!double.TryParse(txtX0.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double x0))
                throw new ArgumentException("Initial X_0 must be a valid number.");

            if (!double.TryParse(txtXA.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double xA))
                throw new ArgumentException("Boundary X_A must be a valid number.");

            if (!double.TryParse(txtTolerance.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double tol) || tol <= 0)
                throw new ArgumentException("Absolute Error must be a positive number (e.g., 0.0001).");

            if (!int.TryParse(txtMaxIter.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int maxIter) || maxIter <= 0)
                throw new ArgumentException("Max Iterations must be a positive whole number.");

            return new SolverParameters
            {
                FunctionExpression = txtFunction.Text.Trim(),
                X0 = x0,
                XA = xA,
                ErrorTolerance = tol,
                IterationLimit = maxIter,
                Precision = (int)numDecimals.Value
            };
        }

        private void RenderReport(CalculationReport report)
        {
            dgvTable.Rows.Clear();

            if (!report.IsValid)
            {
                lblRootValue.Text = "---";
                lblFRootValue.Text = "---";
                lblErrorValue.Text = "---";
                lblStepsValue.Text = "---";
                SetStatus($"⚠ {report.StatusNote}", StatusKind.Error);
                rtbSteps.Text = $"Calculation could not proceed:\n\n{report.StatusNote}";
                return;
            }

            string fmt = $"F{report.Parameters.Precision}";

            lblRootValue.Text = report.EstimatedRoot.ToString(fmt, CultureInfo.InvariantCulture);
            lblFRootValue.Text = report.RootFunctionValue.ToString(fmt, CultureInfo.InvariantCulture);
            lblErrorValue.Text = report.FinalError.ToString(fmt, CultureInfo.InvariantCulture);
            lblStepsValue.Text = report.StepsExecuted.ToString();

            SetStatus(
                $"✓ {report.StatusNote}   |   f(X_0) = {report.InitialFX0.ToString(fmt, CultureInfo.InvariantCulture)}, " +
                $"f(X_A) = {report.InitialFXA.ToString(fmt, CultureInfo.InvariantCulture)}",
                StatusKind.Success);

            foreach (StepRecord step in report.Steps)
            {
                dgvTable.Rows.Add(
                    step.StepIndex,
                    step.Xn.ToString(fmt, CultureInfo.InvariantCulture),
                    step.FXn.ToString(fmt, CultureInfo.InvariantCulture),
                    step.DeltaX.ToString(fmt, CultureInfo.InvariantCulture),
                    step.DeltaF.ToString(fmt, CultureInfo.InvariantCulture),
                    step.NextX.ToString(fmt, CultureInfo.InvariantCulture),
                    step.ErrorMagnitude.ToString(fmt, CultureInfo.InvariantCulture),
                    step.Remarks
                );
            }

            if (dgvTable.Rows.Count > 0)
            {
                dgvTable.FirstDisplayedScrollingRowIndex = dgvTable.Rows.Count - 1;
            }

            rtbSteps.Text = report.DetailedLog;
        }

        private void RefreshSessionsList(int? selectId = null)
        {
            lstSessions.SelectedIndexChanged -= LstSessions_SelectedIndexChanged;
            lstSessions.Items.Clear();

            var all = _sessions.FetchAll();
            int targetIdx = -1;

            for (int i = 0; i < all.Count; i++)
            {
                lstSessions.Items.Add(new SessionListEntry(all[i]));
                if (selectId.HasValue && all[i].SessionId == selectId.Value)
                {
                    targetIdx = i;
                }
            }

            if (targetIdx >= 0)
            {
                lstSessions.SelectedIndex = targetIdx;
            }

            lstSessions.SelectedIndexChanged += LstSessions_SelectedIndexChanged;
        }

        private void BtnCompute_Click(object? sender, EventArgs e)
        {
            try
            {
                SolverParameters parameters = ParseInputs();
                CalculationReport report = _sessions.RunAndStore(parameters);

                if (report.IsValid)
                {
                    _activeSessionId = report.SessionId;
                    RefreshSessionsList(report.SessionId);
                }

                RenderReport(report);
            }
            catch (Exception ex)
            {
                SetStatus($"⚠ {ex.Message}", StatusKind.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_activeSessionId is null)
            {
                MessageBox.Show("Select a saved session from the left sidebar first.", "No Session Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SolverParameters updated = ParseInputs();
                CalculationReport report = _sessions.ModifySession(_activeSessionId.Value, updated);
                RenderReport(report);
                RefreshSessionsList(_activeSessionId.Value);
            }
            catch (Exception ex)
            {
                SetStatus($"⚠ {ex.Message}", StatusKind.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_activeSessionId is null)
            {
                MessageBox.Show("Select a saved session from the left sidebar first.", "No Session Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_sessions.RemoveSession(_activeSessionId.Value))
            {
                _activeSessionId = null;
                dgvTable.Rows.Clear();
                rtbSteps.Text = "Saved session removed.";
                SetStatus("Session deleted.", StatusKind.Info);
                RefreshSessionsList();
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            _activeSessionId = null;
            txtFunction.Clear();
            txtX0.Clear();
            txtXA.Clear();
            txtTolerance.Text = "0.0001";
            txtMaxIter.Text = "100";
            numDecimals.Value = 6;

            lblRootValue.Text = "---";
            lblFRootValue.Text = "---";
            lblErrorValue.Text = "---";
            lblStepsValue.Text = "---";
            SetStatus("Inputs reset. Enter f(x), X_0, X_A and the absolute error to solve.", StatusKind.Info);

            dgvTable.Rows.Clear();
            lstSessions.ClearSelected();
            rtbSteps.Text = "Click SOLVE EQUATION to generate the step-by-step Regula-Falsi breakdown.";
            txtFunction.Focus();
        }

        private void LstSessions_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstSessions.SelectedItem is not SessionListEntry entry) return;

            CalculationReport rep = entry.Report;
            _activeSessionId = rep.SessionId;
            txtFunction.Text = rep.Parameters.FunctionExpression;
            txtX0.Text = rep.Parameters.X0.ToString(CultureInfo.InvariantCulture);
            txtXA.Text = rep.Parameters.XA.ToString(CultureInfo.InvariantCulture);
            txtTolerance.Text = rep.Parameters.ErrorTolerance.ToString("G", CultureInfo.InvariantCulture);
            txtMaxIter.Text = rep.Parameters.IterationLimit.ToString(CultureInfo.InvariantCulture);
            numDecimals.Value = Math.Clamp(rep.Parameters.Precision, (int)numDecimals.Minimum, (int)numDecimals.Maximum);

            RenderReport(rep);
        }

        private void BtnClearSessions_Click(object? sender, EventArgs e)
        {
            _sessions.ClearAll();
            _activeSessionId = null;
            RefreshSessionsList();
            SetStatus("All saved sessions cleared.", StatusKind.Info);
        }

        private void DgvTable_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || dgvTable.Columns[e.ColumnIndex].Name != "colRemarks")
                return;

            string? val = e.Value?.ToString();
            if (string.Equals(val, "True", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor = Emerald;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.Font = RemarkTrueFont;
            }
            else if (string.Equals(val, "False", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Slate400;
            }
        }

        private void LoadFormIcon()
        {
            try
            {
                string? exePath = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exePath))
                {
                    var icon = Icon.ExtractAssociatedIcon(exePath);
                    if (icon != null) Icon = icon;
                }
            }
            catch
            {
                // Keep default icon if none is embedded
            }
        }

        private static void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?
                .SetValue(control, true, null);
        }

        private sealed class SessionListEntry(CalculationReport report)
        {
            public CalculationReport Report { get; } = report;

            public override string ToString()
            {
                string fmt = $"F{Report.Parameters.Precision}";
                return $"#{Report.SessionId} | {Report.Parameters.FunctionExpression} -> {Report.EstimatedRoot.ToString(fmt, CultureInfo.InvariantCulture)}";
            }
        }
    }
}