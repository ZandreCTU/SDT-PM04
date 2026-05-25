namespace SDT_PM04.UI
{
    partial class ContractorPayrollForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();

            // Input Panel
            this.InputPanel = new Panel();
            this.ContractorNameLabel = new Label();
            this.ContractorNameTextBox = new TextBox();
            this.HoursWorkedLabel = new Label();
            this.HoursWorkedTextBox = new TextBox();
            this.DependentsLabel = new Label();
            this.DependentsTextBox = new TextBox();
            this.CalculateButton = new Button();
            this.ResetButton = new Button();
            this.ExitButton = new Button();
            this.TitleLabel = new Label();

            // Output Panel
            this.OutputPanel = new Panel();
            this.OutputTitleLabel = new Label();
            this.GrossPayLabel = new Label();
            this.GrossPayValueLabel = new Label();
            this.PAYELabel = new Label();
            this.PAYEValueLabel = new Label();
            this.UIFLabel = new Label();
            this.UIFValueLabel = new Label();
            this.MembershipFeeLabel = new Label();
            this.MembershipFeeValueLabel = new Label();
            this.TotalDeductionsLabel = new Label();
            this.TotalDeductionsValueLabel = new Label();
            this.NetPayLabel = new Label();
            this.NetPayValueLabel = new Label();

            this.SuspendLayout();

            // ========== INPUT PANEL ==========
            this.InputPanel.BackColor = Color.FromArgb(0, 51, 153); // Navy Blue
            this.InputPanel.Location = new Point(0, 0);
            this.InputPanel.Name = "InputPanel";
            this.InputPanel.Size = new Size(350, 330);
            this.InputPanel.TabIndex = 0;

            // Title
            this.TitleLabel.AutoSize = false;
            this.TitleLabel.ForeColor = Color.White;
            this.TitleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            this.TitleLabel.Location = new Point(15, 15);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new Size(320, 35);
            this.TitleLabel.TabIndex = 100;
            this.TitleLabel.Text = "Mzansi Tech Contractors";
            this.TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.InputPanel.Controls.Add(this.TitleLabel);

            // ContractorNameLabel
            this.ContractorNameLabel.AutoSize = true;
            this.ContractorNameLabel.ForeColor = Color.White;
            this.ContractorNameLabel.Font = new Font("Arial", 10);
            this.ContractorNameLabel.Location = new Point(20, 65);
            this.ContractorNameLabel.Name = "ContractorNameLabel";
            this.ContractorNameLabel.TabIndex = 0;
            this.ContractorNameLabel.Text = "Contractor Name:";
            this.InputPanel.Controls.Add(this.ContractorNameLabel);

            // ContractorNameTextBox
            this.ContractorNameTextBox.Location = new Point(20, 85);
            this.ContractorNameTextBox.Name = "ContractorNameTextBox";
            this.ContractorNameTextBox.Size = new Size(310, 23);
            this.ContractorNameTextBox.TabIndex = 1;
            this.InputPanel.Controls.Add(this.ContractorNameTextBox);

            // HoursWorkedLabel
            this.HoursWorkedLabel.AutoSize = true;
            this.HoursWorkedLabel.ForeColor = Color.White;
            this.HoursWorkedLabel.Font = new Font("Arial", 10);
            this.HoursWorkedLabel.Location = new Point(20, 120);
            this.HoursWorkedLabel.Name = "HoursWorkedLabel";
            this.HoursWorkedLabel.TabIndex = 2;
            this.HoursWorkedLabel.Text = "Hours Worked:";
            this.InputPanel.Controls.Add(this.HoursWorkedLabel);

            // HoursWorkedTextBox
            this.HoursWorkedTextBox.Location = new Point(20, 140);
            this.HoursWorkedTextBox.Name = "HoursWorkedTextBox";
            this.HoursWorkedTextBox.Size = new Size(310, 23);
            this.HoursWorkedTextBox.TabIndex = 3;
            this.InputPanel.Controls.Add(this.HoursWorkedTextBox);

            // DependentsLabel
            this.DependentsLabel.AutoSize = true;
            this.DependentsLabel.ForeColor = Color.White;
            this.DependentsLabel.Font = new Font("Arial", 10);
            this.DependentsLabel.Location = new Point(20, 175);
            this.DependentsLabel.Name = "DependentsLabel";
            this.DependentsLabel.TabIndex = 4;
            this.DependentsLabel.Text = "Number of Dependents:";
            this.InputPanel.Controls.Add(this.DependentsLabel);

            // DependentsTextBox
            this.DependentsTextBox.Location = new Point(20, 195);
            this.DependentsTextBox.Name = "DependentsTextBox";
            this.DependentsTextBox.Size = new Size(310, 23);
            this.DependentsTextBox.TabIndex = 5;
            this.InputPanel.Controls.Add(this.DependentsTextBox);

            // CalculateButton
            this.CalculateButton.BackColor = Color.White;
            this.CalculateButton.ForeColor = Color.FromArgb(0, 51, 153);
            this.CalculateButton.Font = new Font("Arial", 8, FontStyle.Bold);
            this.CalculateButton.Location = new Point(20, 240);
            this.CalculateButton.Name = "CalculateButton";
            this.CalculateButton.Size = new Size(85, 32);
            this.CalculateButton.TabIndex = 6;
            this.CalculateButton.Text = "Calculate\r\nPay";
            this.CalculateButton.UseVisualStyleBackColor = false;
            this.CalculateButton.TextAlign = ContentAlignment.MiddleCenter;
            this.CalculateButton.Click += new EventHandler(this.CalculateButton_Click);
            this.InputPanel.Controls.Add(this.CalculateButton);

            // ResetButton
            this.ResetButton.BackColor = Color.White;
            this.ResetButton.ForeColor = Color.FromArgb(0, 51, 153);
            this.ResetButton.Font = new Font("Arial", 9, FontStyle.Bold);
            this.ResetButton.Location = new Point(115, 240);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.Size = new Size(85, 32);
            this.ResetButton.TabIndex = 7;
            this.ResetButton.Text = "Reset";
            this.ResetButton.UseVisualStyleBackColor = false;
            this.ResetButton.TextAlign = ContentAlignment.MiddleCenter;
            this.ResetButton.Click += new EventHandler(this.ResetButton_Click);
            this.InputPanel.Controls.Add(this.ResetButton);

            // ExitButton
            this.ExitButton.BackColor = Color.White;
            this.ExitButton.ForeColor = Color.FromArgb(0, 51, 153);
            this.ExitButton.Font = new Font("Arial", 9, FontStyle.Bold);
            this.ExitButton.Location = new Point(210, 240);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new Size(85, 32);
            this.ExitButton.TabIndex = 8;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.TextAlign = ContentAlignment.MiddleCenter;
            this.ExitButton.Click += new EventHandler(this.ExitButton_Click);
            this.InputPanel.Controls.Add(this.ExitButton);

            // ========== OUTPUT PANEL ==========
            this.OutputPanel.BackColor = Color.FromArgb(0, 51, 153); // Navy Blue
            this.OutputPanel.Location = new Point(350, 0);
            this.OutputPanel.Name = "OutputPanel";
            this.OutputPanel.Size = new Size(380, 330);
            this.OutputPanel.TabIndex = 1;

            // Output Title
            this.OutputTitleLabel.AutoSize = false;
            this.OutputTitleLabel.ForeColor = Color.White;
            this.OutputTitleLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            this.OutputTitleLabel.Location = new Point(15, 15);
            this.OutputTitleLabel.Name = "OutputTitleLabel";
            this.OutputTitleLabel.Size = new Size(350, 30);
            this.OutputTitleLabel.TabIndex = 101;
            this.OutputTitleLabel.Text = "Mzansi Tech Contractors";
            this.OutputTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.OutputPanel.Controls.Add(this.OutputTitleLabel);

            // Gross Pay
            this.GrossPayLabel.AutoSize = true;
            this.GrossPayLabel.ForeColor = Color.White;
            this.GrossPayLabel.Font = new Font("Arial", 9);
            this.GrossPayLabel.Location = new Point(20, 60);
            this.GrossPayLabel.Name = "GrossPayLabel";
            this.GrossPayLabel.TabIndex = 10;
            this.GrossPayLabel.Text = "Gross Pay:";
            this.OutputPanel.Controls.Add(this.GrossPayLabel);

            this.GrossPayValueLabel.BackColor = Color.White;
            this.GrossPayValueLabel.BorderStyle = BorderStyle.FixedSingle;
            this.GrossPayValueLabel.ForeColor = Color.FromArgb(0, 51, 153);
            this.GrossPayValueLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.GrossPayValueLabel.Location = new Point(250, 58);
            this.GrossPayValueLabel.Name = "GrossPayValueLabel";
            this.GrossPayValueLabel.Size = new Size(110, 23);
            this.GrossPayValueLabel.TabIndex = 20;
            this.GrossPayValueLabel.TextAlign = ContentAlignment.MiddleRight;
            this.GrossPayValueLabel.Padding = new Padding(0, 0, 5, 0);
            this.OutputPanel.Controls.Add(this.GrossPayValueLabel);

            // PAYE
            this.PAYELabel.AutoSize = true;
            this.PAYELabel.ForeColor = Color.White;
            this.PAYELabel.Font = new Font("Arial", 9);
            this.PAYELabel.Location = new Point(20, 95);
            this.PAYELabel.Name = "PAYELabel";
            this.PAYELabel.TabIndex = 11;
            this.PAYELabel.Text = "PAYE Deduction:";
            this.OutputPanel.Controls.Add(this.PAYELabel);

            this.PAYEValueLabel.BackColor = Color.White;
            this.PAYEValueLabel.BorderStyle = BorderStyle.FixedSingle;
            this.PAYEValueLabel.ForeColor = Color.FromArgb(0, 51, 153);
            this.PAYEValueLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.PAYEValueLabel.Location = new Point(250, 93);
            this.PAYEValueLabel.Name = "PAYEValueLabel";
            this.PAYEValueLabel.Size = new Size(110, 23);
            this.PAYEValueLabel.TabIndex = 21;
            this.PAYEValueLabel.TextAlign = ContentAlignment.MiddleRight;
            this.PAYEValueLabel.Padding = new Padding(0, 0, 5, 0);
            this.OutputPanel.Controls.Add(this.PAYEValueLabel);

            // UIF
            this.UIFLabel.AutoSize = true;
            this.UIFLabel.ForeColor = Color.White;
            this.UIFLabel.Font = new Font("Arial", 9);
            this.UIFLabel.Location = new Point(20, 130);
            this.UIFLabel.Name = "UIFLabel";
            this.UIFLabel.TabIndex = 12;
            this.UIFLabel.Text = "UIF Deduction:";
            this.OutputPanel.Controls.Add(this.UIFLabel);

            this.UIFValueLabel.BackColor = Color.White;
            this.UIFValueLabel.BorderStyle = BorderStyle.FixedSingle;
            this.UIFValueLabel.ForeColor = Color.FromArgb(0, 51, 153);
            this.UIFValueLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.UIFValueLabel.Location = new Point(250, 128);
            this.UIFValueLabel.Name = "UIFValueLabel";
            this.UIFValueLabel.Size = new Size(110, 23);
            this.UIFValueLabel.TabIndex = 22;
            this.UIFValueLabel.TextAlign = ContentAlignment.MiddleRight;
            this.UIFValueLabel.Padding = new Padding(0, 0, 5, 0);
            this.OutputPanel.Controls.Add(this.UIFValueLabel);

            // Membership Fee
            this.MembershipFeeLabel.AutoSize = true;
            this.MembershipFeeLabel.ForeColor = Color.White;
            this.MembershipFeeLabel.Font = new Font("Arial", 9);
            this.MembershipFeeLabel.Location = new Point(20, 165);
            this.MembershipFeeLabel.Name = "MembershipFeeLabel";
            this.MembershipFeeLabel.TabIndex = 13;
            this.MembershipFeeLabel.Text = "Membership Fee:";
            this.OutputPanel.Controls.Add(this.MembershipFeeLabel);

            this.MembershipFeeValueLabel.BackColor = Color.White;
            this.MembershipFeeValueLabel.BorderStyle = BorderStyle.FixedSingle;
            this.MembershipFeeValueLabel.ForeColor = Color.FromArgb(0, 51, 153);
            this.MembershipFeeValueLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.MembershipFeeValueLabel.Location = new Point(250, 163);
            this.MembershipFeeValueLabel.Name = "MembershipFeeValueLabel";
            this.MembershipFeeValueLabel.Size = new Size(110, 23);
            this.MembershipFeeValueLabel.TabIndex = 23;
            this.MembershipFeeValueLabel.TextAlign = ContentAlignment.MiddleRight;
            this.MembershipFeeValueLabel.Padding = new Padding(0, 0, 5, 0);
            this.OutputPanel.Controls.Add(this.MembershipFeeValueLabel);

            // Total Deductions
            this.TotalDeductionsLabel.AutoSize = true;
            this.TotalDeductionsLabel.ForeColor = Color.White;
            this.TotalDeductionsLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.TotalDeductionsLabel.Location = new Point(20, 200);
            this.TotalDeductionsLabel.Name = "TotalDeductionsLabel";
            this.TotalDeductionsLabel.TabIndex = 14;
            this.TotalDeductionsLabel.Text = "Total Deductions:";
            this.OutputPanel.Controls.Add(this.TotalDeductionsLabel);

            this.TotalDeductionsValueLabel.BackColor = Color.White;
            this.TotalDeductionsValueLabel.BorderStyle = BorderStyle.FixedSingle;
            this.TotalDeductionsValueLabel.ForeColor = Color.FromArgb(0, 51, 153);
            this.TotalDeductionsValueLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.TotalDeductionsValueLabel.Location = new Point(250, 198);
            this.TotalDeductionsValueLabel.Name = "TotalDeductionsValueLabel";
            this.TotalDeductionsValueLabel.Size = new Size(110, 23);
            this.TotalDeductionsValueLabel.TabIndex = 24;
            this.TotalDeductionsValueLabel.TextAlign = ContentAlignment.MiddleRight;
            this.TotalDeductionsValueLabel.Padding = new Padding(0, 0, 5, 0);
            this.OutputPanel.Controls.Add(this.TotalDeductionsValueLabel);

            // Net Pay
            this.NetPayLabel.AutoSize = true;
            this.NetPayLabel.ForeColor = Color.Lime;
            this.NetPayLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            this.NetPayLabel.Location = new Point(20, 240);
            this.NetPayLabel.Name = "NetPayLabel";
            this.NetPayLabel.TabIndex = 15;
            this.NetPayLabel.Text = "Net Pay:";
            this.OutputPanel.Controls.Add(this.NetPayLabel);

            this.NetPayValueLabel.BackColor = Color.Lime;
            this.NetPayValueLabel.BorderStyle = BorderStyle.FixedSingle;
            this.NetPayValueLabel.ForeColor = Color.FromArgb(0, 51, 153);
            this.NetPayValueLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            this.NetPayValueLabel.Location = new Point(250, 237);
            this.NetPayValueLabel.Name = "NetPayValueLabel";
            this.NetPayValueLabel.Size = new Size(110, 28);
            this.NetPayValueLabel.TabIndex = 25;
            this.NetPayValueLabel.TextAlign = ContentAlignment.MiddleRight;
            this.NetPayValueLabel.Padding = new Padding(0, 0, 5, 0);
            this.OutputPanel.Controls.Add(this.NetPayValueLabel);

            // ========== MAIN FORM ==========
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(730, 330);
            this.Controls.Add(this.OutputPanel);
            this.Controls.Add(this.InputPanel);
            this.Name = "ContractorPayrollForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Mzansi Tech Contractors - Payroll System";
            this.FormBorderStyle = FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel InputPanel;
        private Panel OutputPanel;
        private Label TitleLabel;
        private Label OutputTitleLabel;
        private Label ContractorNameLabel;
        private TextBox ContractorNameTextBox;
        private Label HoursWorkedLabel;
        private TextBox HoursWorkedTextBox;
        private Label DependentsLabel;
        private TextBox DependentsTextBox;
        private Button CalculateButton;
        private Button ResetButton;
        private Button ExitButton;
        private Label GrossPayLabel;
        private Label GrossPayValueLabel;
        private Label PAYELabel;
        private Label PAYEValueLabel;
        private Label UIFLabel;
        private Label UIFValueLabel;
        private Label MembershipFeeLabel;
        private Label MembershipFeeValueLabel;
        private Label TotalDeductionsLabel;
        private Label TotalDeductionsValueLabel;
        private Label NetPayLabel;
        private Label NetPayValueLabel;
    }
}
