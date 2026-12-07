namespace APRILSI.Application
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        // Sidebar
        private Panel pnlSidebar = null!;
        private TableLayoutPanel tlpSidebar = null!;
        private Label lblBrand = null!;
        private Label lblBrandSub = null!;
        private Label lblFormulaHint = null!;
        private Label lblSessionsTitle = null!;
        private ListBox lstSessions = null!;
        private Button btnClearSessions = null!;

        // Main area
        private Panel pnlMain = null!;
        private TableLayoutPanel tlpMain = null!;

        // Input card
        private Panel pnlInputCard = null!;
        private TableLayoutPanel tlpInput = null!;
        private Label lblInputTitle = null!;
        private FlowLayoutPanel flpSamples = null!;
        private Label lblPresets = null!;
        private Button btnSample1 = null!;
        private Button btnSample2 = null!;
        private Button btnSample3 = null!;
        private Label lblFn = null!;
        private Label lblX0 = null!;
        private Label lblXA = null!;
        private Label lblErr = null!;
        private Label lblMax = null!;
        private Label lblDec = null!;
        private TextBox txtFunction = null!;
        private TextBox txtX0 = null!;
        private TextBox txtXA = null!;
        private TextBox txtTolerance = null!;
        private TextBox txtMaxIter = null!;
        private NumericUpDown numDecimals = null!;
        private FlowLayoutPanel flpActions = null!;
        private Button btnCompute = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnReset = null!;

        // KPI cards
        private TableLayoutPanel tlpMetrics = null!;
        private Panel cardRoot = null!;
        private Panel stripRoot = null!;
        private Label lblRootTitle = null!;
        private Label lblRootValue = null!;
        private Panel cardFRoot = null!;
        private Panel stripFRoot = null!;
        private Label lblFRootTitle = null!;
        private Label lblFRootValue = null!;
        private Panel cardError = null!;
        private Panel stripError = null!;
        private Label lblErrorTitle = null!;
        private Label lblErrorValue = null!;
        private Panel cardSteps = null!;
        private Panel stripSteps = null!;
        private Label lblStepsTitle = null!;
        private Label lblStepsValue = null!;

        // Status banner
        private Panel pnlBanner = null!;
        private Panel stripBanner = null!;
        private Label lblStatusBanner = null!;

        // Table + log
        private TableLayoutPanel tlpContent = null!;
        private Panel pnlGridCard = null!;
        private Label lblGridHeader = null!;
        private DataGridView dgvTable = null!;
        private Panel pnlBreakdownCard = null!;
        private Label lblBreakdownHeader = null!;
        private RichTextBox rtbSteps = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            tlpSidebar = new TableLayoutPanel();
            lblBrand = new Label();
            lblBrandSub = new Label();
            lblFormulaHint = new Label();
            lblSessionsTitle = new Label();
            lstSessions = new ListBox();
            btnClearSessions = new Button();
            pnlMain = new Panel();
            tlpMain = new TableLayoutPanel();
            pnlInputCard = new Panel();
            tlpInput = new TableLayoutPanel();
            lblInputTitle = new Label();
            flpSamples = new FlowLayoutPanel();
            lblPresets = new Label();
            btnSample1 = new Button();
            btnSample2 = new Button();
            btnSample3 = new Button();
            lblFn = new Label();
            lblX0 = new Label();
            lblXA = new Label();
            lblErr = new Label();
            lblMax = new Label();
            lblDec = new Label();
            txtFunction = new TextBox();
            txtX0 = new TextBox();
            txtXA = new TextBox();
            txtTolerance = new TextBox();
            txtMaxIter = new TextBox();
            numDecimals = new NumericUpDown();
            flpActions = new FlowLayoutPanel();
            btnCompute = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnReset = new Button();
            tlpMetrics = new TableLayoutPanel();
            cardRoot = new Panel();
            lblRootValue = new Label();
            lblRootTitle = new Label();
            stripRoot = new Panel();
            cardFRoot = new Panel();
            lblFRootValue = new Label();
            lblFRootTitle = new Label();
            stripFRoot = new Panel();
            cardError = new Panel();
            lblErrorValue = new Label();
            lblErrorTitle = new Label();
            stripError = new Panel();
            cardSteps = new Panel();
            lblStepsValue = new Label();
            lblStepsTitle = new Label();
            stripSteps = new Panel();
            pnlBanner = new Panel();
            lblStatusBanner = new Label();
            stripBanner = new Panel();
            tlpContent = new TableLayoutPanel();
            pnlGridCard = new Panel();
            dgvTable = new DataGridView();
            lblGridHeader = new Label();
            pnlBreakdownCard = new Panel();
            rtbSteps = new RichTextBox();
            lblBreakdownHeader = new Label();
            pnlSidebar.SuspendLayout();
            tlpSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlInputCard.SuspendLayout();
            tlpInput.SuspendLayout();
            flpSamples.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDecimals).BeginInit();
            flpActions.SuspendLayout();
            tlpMetrics.SuspendLayout();
            cardRoot.SuspendLayout();
            cardFRoot.SuspendLayout();
            cardError.SuspendLayout();
            cardSteps.SuspendLayout();
            pnlBanner.SuspendLayout();
            tlpContent.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTable).BeginInit();
            pnlBreakdownCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(tlpSidebar);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(270, 780);
            pnlSidebar.TabIndex = 1;
            // 
            // tlpSidebar
            // 
            tlpSidebar.ColumnCount = 1;
            tlpSidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSidebar.Controls.Add(lblBrand, 0, 0);
            tlpSidebar.Controls.Add(lblBrandSub, 0, 1);
            tlpSidebar.Controls.Add(lblFormulaHint, 0, 2);
            tlpSidebar.Controls.Add(lblSessionsTitle, 0, 3);
            tlpSidebar.Controls.Add(lstSessions, 0, 4);
            tlpSidebar.Controls.Add(btnClearSessions, 0, 5);
            tlpSidebar.Dock = DockStyle.Fill;
            tlpSidebar.Location = new Point(0, 0);
            tlpSidebar.Name = "tlpSidebar";
            tlpSidebar.RowCount = 6;
            tlpSidebar.RowStyles.Add(new RowStyle());
            tlpSidebar.RowStyles.Add(new RowStyle());
            tlpSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            tlpSidebar.RowStyles.Add(new RowStyle());
            tlpSidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpSidebar.Size = new Size(270, 780);
            tlpSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(3, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(47, 15);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "APRILSI";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Location = new Point(3, 15);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(128, 15);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Regula-Falsi Calculator";
            // 
            // lblFormulaHint
            // 
            lblFormulaHint.Dock = DockStyle.Fill;
            lblFormulaHint.Location = new Point(3, 30);
            lblFormulaHint.Name = "lblFormulaHint";
            lblFormulaHint.Size = new Size(264, 128);
            lblFormulaHint.TabIndex = 2;
            lblFormulaHint.Text = "x_(n+1) = x_n -\r\n  f(x_n)(x_n - x_A)\r\n  -----------------\r\n  f(x_n) - f(x_A)";
            // 
            // lblSessionsTitle
            // 
            lblSessionsTitle.AutoSize = true;
            lblSessionsTitle.Location = new Point(3, 158);
            lblSessionsTitle.Name = "lblSessionsTitle";
            lblSessionsTitle.Size = new Size(95, 15);
            lblSessionsTitle.TabIndex = 3;
            lblSessionsTitle.Text = "SAVED SESSIONS";
            // 
            // lstSessions
            // 
            lstSessions.Dock = DockStyle.Fill;
            lstSessions.IntegralHeight = false;
            lstSessions.Location = new Point(3, 176);
            lstSessions.Name = "lstSessions";
            lstSessions.Size = new Size(264, 553);
            lstSessions.TabIndex = 4;
            // 
            // btnClearSessions
            // 
            btnClearSessions.Dock = DockStyle.Fill;
            btnClearSessions.Location = new Point(3, 735);
            btnClearSessions.Name = "btnClearSessions";
            btnClearSessions.Size = new Size(264, 42);
            btnClearSessions.TabIndex = 5;
            btnClearSessions.Text = "Clear All Sessions";
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(tlpMain);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(270, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1050, 780);
            pnlMain.TabIndex = 0;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlInputCard, 0, 0);
            tlpMain.Controls.Add(tlpMetrics, 0, 1);
            tlpMain.Controls.Add(pnlBanner, 0, 2);
            tlpMain.Controls.Add(tlpContent, 0, 3);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 196F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1050, 780);
            tlpMain.TabIndex = 0;
            // 
            // pnlInputCard
            // 
            pnlInputCard.Controls.Add(tlpInput);
            pnlInputCard.Dock = DockStyle.Fill;
            pnlInputCard.Location = new Point(3, 3);
            pnlInputCard.Name = "pnlInputCard";
            pnlInputCard.Size = new Size(1044, 190);
            pnlInputCard.TabIndex = 0;
            // 
            // tlpInput
            // 
            tlpInput.ColumnCount = 6;
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpInput.Controls.Add(lblInputTitle, 0, 0);
            tlpInput.Controls.Add(flpSamples, 2, 0);
            tlpInput.Controls.Add(lblFn, 0, 1);
            tlpInput.Controls.Add(lblX0, 1, 1);
            tlpInput.Controls.Add(lblXA, 2, 1);
            tlpInput.Controls.Add(lblErr, 3, 1);
            tlpInput.Controls.Add(lblMax, 4, 1);
            tlpInput.Controls.Add(lblDec, 5, 1);
            tlpInput.Controls.Add(txtFunction, 0, 2);
            tlpInput.Controls.Add(txtX0, 1, 2);
            tlpInput.Controls.Add(txtXA, 2, 2);
            tlpInput.Controls.Add(txtTolerance, 3, 2);
            tlpInput.Controls.Add(txtMaxIter, 4, 2);
            tlpInput.Controls.Add(numDecimals, 5, 2);
            tlpInput.Controls.Add(flpActions, 0, 3);
            tlpInput.Dock = DockStyle.Fill;
            tlpInput.Location = new Point(0, 0);
            tlpInput.Name = "tlpInput";
            tlpInput.RowCount = 4;
            tlpInput.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpInput.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpInput.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpInput.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInput.Size = new Size(1044, 190);
            tlpInput.TabIndex = 0;
            // 
            // lblInputTitle
            // 
            tlpInput.SetColumnSpan(lblInputTitle, 2);
            lblInputTitle.Dock = DockStyle.Fill;
            lblInputTitle.Location = new Point(3, 0);
            lblInputTitle.Name = "lblInputTitle";
            lblInputTitle.Size = new Size(483, 34);
            lblInputTitle.TabIndex = 0;
            lblInputTitle.Text = "EQUATION & INTERVAL";
            // 
            // flpSamples
            // 
            tlpInput.SetColumnSpan(flpSamples, 4);
            flpSamples.Controls.Add(lblPresets);
            flpSamples.Controls.Add(btnSample1);
            flpSamples.Controls.Add(btnSample2);
            flpSamples.Controls.Add(btnSample3);
            flpSamples.Dock = DockStyle.Fill;
            flpSamples.Location = new Point(492, 3);
            flpSamples.Name = "flpSamples";
            flpSamples.Size = new Size(549, 28);
            flpSamples.TabIndex = 1;
            flpSamples.WrapContents = false;
            // 
            // lblPresets
            // 
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(3, 0);
            lblPresets.Name = "lblPresets";
            lblPresets.Size = new Size(76, 15);
            lblPresets.TabIndex = 0;
            lblPresets.Text = "Try a sample:";
            // 
            // btnSample1
            // 
            btnSample1.AutoSize = true;
            btnSample1.Location = new Point(85, 3);
            btnSample1.Name = "btnSample1";
            btnSample1.Size = new Size(75, 25);
            btnSample1.TabIndex = 1;
            btnSample1.Text = "x³ - 2x - 5";
            // 
            // btnSample2
            // 
            btnSample2.AutoSize = true;
            btnSample2.Location = new Point(166, 3);
            btnSample2.Name = "btnSample2";
            btnSample2.Size = new Size(75, 25);
            btnSample2.TabIndex = 2;
            btnSample2.Text = "cos(x) - x";
            // 
            // btnSample3
            // 
            btnSample3.AutoSize = true;
            btnSample3.Location = new Point(247, 3);
            btnSample3.Name = "btnSample3";
            btnSample3.Size = new Size(75, 25);
            btnSample3.TabIndex = 3;
            btnSample3.Text = "e^x - 3x";
            // 
            // lblFn
            // 
            lblFn.Dock = DockStyle.Fill;
            lblFn.Location = new Point(3, 34);
            lblFn.Name = "lblFn";
            lblFn.Size = new Size(348, 24);
            lblFn.TabIndex = 2;
            lblFn.Text = "Function  f(x)";
            lblFn.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblX0
            // 
            lblX0.Dock = DockStyle.Fill;
            lblX0.Location = new Point(357, 34);
            lblX0.Name = "lblX0";
            lblX0.Size = new Size(129, 24);
            lblX0.TabIndex = 3;
            lblX0.Text = "Initial  X_0";
            lblX0.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblXA
            // 
            lblXA.Dock = DockStyle.Fill;
            lblXA.Location = new Point(492, 34);
            lblXA.Name = "lblXA";
            lblXA.Size = new Size(129, 24);
            lblXA.TabIndex = 4;
            lblXA.Text = "Boundary  X_A";
            lblXA.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblErr
            // 
            lblErr.Dock = DockStyle.Fill;
            lblErr.Location = new Point(627, 34);
            lblErr.Name = "lblErr";
            lblErr.Size = new Size(161, 24);
            lblErr.TabIndex = 5;
            lblErr.Text = "Absolute Error";
            lblErr.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblMax
            // 
            lblMax.Dock = DockStyle.Fill;
            lblMax.Location = new Point(794, 34);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(119, 24);
            lblMax.TabIndex = 6;
            lblMax.Text = "Max Iter.";
            lblMax.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblDec
            // 
            lblDec.Dock = DockStyle.Fill;
            lblDec.Location = new Point(919, 34);
            lblDec.Name = "lblDec";
            lblDec.Size = new Size(122, 24);
            lblDec.TabIndex = 7;
            lblDec.Text = "Decimals";
            lblDec.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtFunction
            // 
            txtFunction.Dock = DockStyle.Fill;
            txtFunction.Location = new Point(3, 61);
            txtFunction.Name = "txtFunction";
            txtFunction.Size = new Size(348, 23);
            txtFunction.TabIndex = 8;
            txtFunction.Text = "x^3 - 2*x - 5";
            // 
            // txtX0
            // 
            txtX0.Dock = DockStyle.Fill;
            txtX0.Location = new Point(357, 61);
            txtX0.Name = "txtX0";
            txtX0.Size = new Size(129, 23);
            txtX0.TabIndex = 9;
            txtX0.Text = "2";
            // 
            // txtXA
            // 
            txtXA.Dock = DockStyle.Fill;
            txtXA.Location = new Point(492, 61);
            txtXA.Name = "txtXA";
            txtXA.Size = new Size(129, 23);
            txtXA.TabIndex = 10;
            txtXA.Text = "3";
            // 
            // txtTolerance
            // 
            txtTolerance.Dock = DockStyle.Fill;
            txtTolerance.Location = new Point(627, 61);
            txtTolerance.Name = "txtTolerance";
            txtTolerance.Size = new Size(161, 23);
            txtTolerance.TabIndex = 11;
            txtTolerance.Text = "0.0001";
            // 
            // txtMaxIter
            // 
            txtMaxIter.Dock = DockStyle.Fill;
            txtMaxIter.Location = new Point(794, 61);
            txtMaxIter.Name = "txtMaxIter";
            txtMaxIter.Size = new Size(119, 23);
            txtMaxIter.TabIndex = 12;
            txtMaxIter.Text = "100";
            // 
            // numDecimals
            // 
            numDecimals.Dock = DockStyle.Fill;
            numDecimals.Location = new Point(919, 61);
            numDecimals.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDecimals.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numDecimals.Name = "numDecimals";
            numDecimals.Size = new Size(122, 23);
            numDecimals.TabIndex = 13;
            numDecimals.Value = new decimal(new int[] { 6, 0, 0, 0 });
            // 
            // flpActions
            // 
            tlpInput.SetColumnSpan(flpActions, 6);
            flpActions.Controls.Add(btnCompute);
            flpActions.Controls.Add(btnUpdate);
            flpActions.Controls.Add(btnDelete);
            flpActions.Controls.Add(btnReset);
            flpActions.Dock = DockStyle.Fill;
            flpActions.Location = new Point(3, 101);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(1038, 86);
            flpActions.TabIndex = 14;
            // 
            // btnCompute
            // 
            btnCompute.Location = new Point(3, 3);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(170, 40);
            btnCompute.TabIndex = 0;
            btnCompute.Text = "SOLVE EQUATION";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(179, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 40);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update Saved";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(305, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(401, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(90, 40);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            // 
            // tlpMetrics
            // 
            tlpMetrics.ColumnCount = 4;
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.Controls.Add(cardRoot, 0, 0);
            tlpMetrics.Controls.Add(cardFRoot, 1, 0);
            tlpMetrics.Controls.Add(cardError, 2, 0);
            tlpMetrics.Controls.Add(cardSteps, 3, 0);
            tlpMetrics.Dock = DockStyle.Fill;
            tlpMetrics.Location = new Point(3, 199);
            tlpMetrics.Name = "tlpMetrics";
            tlpMetrics.RowCount = 1;
            tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMetrics.Size = new Size(1044, 90);
            tlpMetrics.TabIndex = 1;
            // 
            // cardRoot
            // 
            cardRoot.Controls.Add(lblRootValue);
            cardRoot.Controls.Add(lblRootTitle);
            cardRoot.Controls.Add(stripRoot);
            cardRoot.Dock = DockStyle.Fill;
            cardRoot.Location = new Point(3, 3);
            cardRoot.Name = "cardRoot";
            cardRoot.Size = new Size(255, 84);
            cardRoot.TabIndex = 0;
            // 
            // lblRootValue
            // 
            lblRootValue.Dock = DockStyle.Fill;
            lblRootValue.Location = new Point(200, 23);
            lblRootValue.Name = "lblRootValue";
            lblRootValue.Size = new Size(55, 61);
            lblRootValue.TabIndex = 0;
            lblRootValue.Text = "---";
            // 
            // lblRootTitle
            // 
            lblRootTitle.Dock = DockStyle.Top;
            lblRootTitle.Location = new Point(200, 0);
            lblRootTitle.Name = "lblRootTitle";
            lblRootTitle.Size = new Size(55, 23);
            lblRootTitle.TabIndex = 1;
            lblRootTitle.Text = "APPROXIMATE ROOT";
            // 
            // stripRoot
            // 
            stripRoot.Dock = DockStyle.Left;
            stripRoot.Location = new Point(0, 0);
            stripRoot.Name = "stripRoot";
            stripRoot.Size = new Size(200, 84);
            stripRoot.TabIndex = 2;
            // 
            // cardFRoot
            // 
            cardFRoot.Controls.Add(lblFRootValue);
            cardFRoot.Controls.Add(lblFRootTitle);
            cardFRoot.Controls.Add(stripFRoot);
            cardFRoot.Dock = DockStyle.Fill;
            cardFRoot.Location = new Point(264, 3);
            cardFRoot.Name = "cardFRoot";
            cardFRoot.Size = new Size(255, 84);
            cardFRoot.TabIndex = 1;
            // 
            // lblFRootValue
            // 
            lblFRootValue.Dock = DockStyle.Fill;
            lblFRootValue.Location = new Point(200, 23);
            lblFRootValue.Name = "lblFRootValue";
            lblFRootValue.Size = new Size(55, 61);
            lblFRootValue.TabIndex = 0;
            lblFRootValue.Text = "---";
            // 
            // lblFRootTitle
            // 
            lblFRootTitle.Dock = DockStyle.Top;
            lblFRootTitle.Location = new Point(200, 0);
            lblFRootTitle.Name = "lblFRootTitle";
            lblFRootTitle.Size = new Size(55, 23);
            lblFRootTitle.TabIndex = 1;
            lblFRootTitle.Text = "f(ROOT)";
            // 
            // stripFRoot
            // 
            stripFRoot.Dock = DockStyle.Left;
            stripFRoot.Location = new Point(0, 0);
            stripFRoot.Name = "stripFRoot";
            stripFRoot.Size = new Size(200, 84);
            stripFRoot.TabIndex = 2;
            // 
            // cardError
            // 
            cardError.Controls.Add(lblErrorValue);
            cardError.Controls.Add(lblErrorTitle);
            cardError.Controls.Add(stripError);
            cardError.Dock = DockStyle.Fill;
            cardError.Location = new Point(525, 3);
            cardError.Name = "cardError";
            cardError.Size = new Size(255, 84);
            cardError.TabIndex = 2;
            // 
            // lblErrorValue
            // 
            lblErrorValue.Dock = DockStyle.Fill;
            lblErrorValue.Location = new Point(200, 23);
            lblErrorValue.Name = "lblErrorValue";
            lblErrorValue.Size = new Size(55, 61);
            lblErrorValue.TabIndex = 0;
            lblErrorValue.Text = "---";
            // 
            // lblErrorTitle
            // 
            lblErrorTitle.Dock = DockStyle.Top;
            lblErrorTitle.Location = new Point(200, 0);
            lblErrorTitle.Name = "lblErrorTitle";
            lblErrorTitle.Size = new Size(55, 23);
            lblErrorTitle.TabIndex = 1;
            lblErrorTitle.Text = "FINAL ABS. ERROR";
            // 
            // stripError
            // 
            stripError.Dock = DockStyle.Left;
            stripError.Location = new Point(0, 0);
            stripError.Name = "stripError";
            stripError.Size = new Size(200, 84);
            stripError.TabIndex = 2;
            // 
            // cardSteps
            // 
            cardSteps.Controls.Add(lblStepsValue);
            cardSteps.Controls.Add(lblStepsTitle);
            cardSteps.Controls.Add(stripSteps);
            cardSteps.Dock = DockStyle.Fill;
            cardSteps.Location = new Point(786, 3);
            cardSteps.Name = "cardSteps";
            cardSteps.Size = new Size(255, 84);
            cardSteps.TabIndex = 3;
            // 
            // lblStepsValue
            // 
            lblStepsValue.Dock = DockStyle.Fill;
            lblStepsValue.Location = new Point(200, 23);
            lblStepsValue.Name = "lblStepsValue";
            lblStepsValue.Size = new Size(55, 61);
            lblStepsValue.TabIndex = 0;
            lblStepsValue.Text = "---";
            // 
            // lblStepsTitle
            // 
            lblStepsTitle.Dock = DockStyle.Top;
            lblStepsTitle.Location = new Point(200, 0);
            lblStepsTitle.Name = "lblStepsTitle";
            lblStepsTitle.Size = new Size(55, 23);
            lblStepsTitle.TabIndex = 1;
            lblStepsTitle.Text = "ITERATIONS (n)";
            // 
            // stripSteps
            // 
            stripSteps.Dock = DockStyle.Left;
            stripSteps.Location = new Point(0, 0);
            stripSteps.Name = "stripSteps";
            stripSteps.Size = new Size(200, 84);
            stripSteps.TabIndex = 2;
            // 
            // pnlBanner
            // 
            pnlBanner.Controls.Add(lblStatusBanner);
            pnlBanner.Controls.Add(stripBanner);
            pnlBanner.Dock = DockStyle.Fill;
            pnlBanner.Location = new Point(3, 295);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(1044, 44);
            pnlBanner.TabIndex = 2;
            // 
            // lblStatusBanner
            // 
            lblStatusBanner.Dock = DockStyle.Fill;
            lblStatusBanner.Location = new Point(200, 0);
            lblStatusBanner.Name = "lblStatusBanner";
            lblStatusBanner.Size = new Size(844, 44);
            lblStatusBanner.TabIndex = 0;
            lblStatusBanner.Text = "Enter f(x), X_0, X_A and the absolute error, then click SOLVE EQUATION.";
            // 
            // stripBanner
            // 
            stripBanner.Dock = DockStyle.Left;
            stripBanner.Location = new Point(0, 0);
            stripBanner.Name = "stripBanner";
            stripBanner.Size = new Size(200, 44);
            stripBanner.TabIndex = 1;
            // 
            // tlpContent
            // 
            tlpContent.ColumnCount = 2;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpContent.Controls.Add(pnlGridCard, 0, 0);
            tlpContent.Controls.Add(pnlBreakdownCard, 1, 0);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(3, 345);
            tlpContent.Name = "tlpContent";
            tlpContent.RowCount = 2;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            tlpContent.Size = new Size(1044, 432);
            tlpContent.TabIndex = 3;
            // 
            // pnlGridCard
            // 
            pnlGridCard.Controls.Add(dgvTable);
            pnlGridCard.Controls.Add(lblGridHeader);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Location = new Point(3, 3);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Size = new Size(641, 426);
            pnlGridCard.TabIndex = 0;
            // 
            // dgvTable
            // 
            dgvTable.Dock = DockStyle.Fill;
            dgvTable.Location = new Point(0, 23);
            dgvTable.Name = "dgvTable";
            dgvTable.Size = new Size(641, 403);
            dgvTable.TabIndex = 0;
            // 
            // lblGridHeader
            // 
            lblGridHeader.Dock = DockStyle.Top;
            lblGridHeader.Location = new Point(0, 0);
            lblGridHeader.Name = "lblGridHeader";
            lblGridHeader.Size = new Size(641, 23);
            lblGridHeader.TabIndex = 1;
            lblGridHeader.Text = "ITERATION TABLE";
            // 
            // pnlBreakdownCard
            // 
            pnlBreakdownCard.Controls.Add(rtbSteps);
            pnlBreakdownCard.Controls.Add(lblBreakdownHeader);
            pnlBreakdownCard.Dock = DockStyle.Fill;
            pnlBreakdownCard.Location = new Point(650, 3);
            pnlBreakdownCard.Name = "pnlBreakdownCard";
            pnlBreakdownCard.Size = new Size(391, 426);
            pnlBreakdownCard.TabIndex = 1;
            // 
            // rtbSteps
            // 
            rtbSteps.Dock = DockStyle.Fill;
            rtbSteps.Location = new Point(0, 23);
            rtbSteps.Name = "rtbSteps";
            rtbSteps.Size = new Size(391, 403);
            rtbSteps.TabIndex = 0;
            rtbSteps.Text = "Click SOLVE EQUATION to generate the step-by-step Regula-Falsi breakdown.";
            // 
            // lblBreakdownHeader
            // 
            lblBreakdownHeader.Dock = DockStyle.Top;
            lblBreakdownHeader.Location = new Point(0, 0);
            lblBreakdownHeader.Name = "lblBreakdownHeader";
            lblBreakdownHeader.Size = new Size(391, 23);
            lblBreakdownHeader.TabIndex = 1;
            lblBreakdownHeader.Text = "SOLUTION BREAKDOWN";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1320, 780);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1000, 660);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "APRILSI — Regula-Falsi Calculator";
            pnlSidebar.ResumeLayout(false);
            tlpSidebar.ResumeLayout(false);
            tlpSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlInputCard.ResumeLayout(false);
            tlpInput.ResumeLayout(false);
            tlpInput.PerformLayout();
            flpSamples.ResumeLayout(false);
            flpSamples.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDecimals).EndInit();
            flpActions.ResumeLayout(false);
            tlpMetrics.ResumeLayout(false);
            cardRoot.ResumeLayout(false);
            cardFRoot.ResumeLayout(false);
            cardError.ResumeLayout(false);
            cardSteps.ResumeLayout(false);
            pnlBanner.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTable).EndInit();
            pnlBreakdownCard.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}