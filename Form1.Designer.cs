namespace AIExpenseAnalyzer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIncome;

        private System.Windows.Forms.TextBox txtIncome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnAddExpense;
        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Label lblTotalExpenses;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblAISuggestion;
        private System.Windows.Forms.Label lblCategoryStats;
        private System.Windows.Forms.ListBox lstCategories;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnOpenChat;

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
            this.lblIncome = new System.Windows.Forms.Label();
            this.txtIncome = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnAddExpense = new System.Windows.Forms.Button();
            this.dgvExpenses = new System.Windows.Forms.DataGridView();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.lblTotalExpenses = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblAISuggestion = new System.Windows.Forms.Label();
            this.lblCategoryStats = new System.Windows.Forms.Label();
            this.lstCategories = new System.Windows.Forms.ListBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnOpenChat = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
            this.SuspendLayout();

            // lblIncome
            this.lblIncome.AutoSize = true;
            this.lblIncome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIncome.Location = new System.Drawing.Point(15, 20);
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.Size = new System.Drawing.Size(107, 19);
            this.lblIncome.TabIndex = 0;
            this.lblIncome.Text = "Monthly Income:";

            // txtIncome
            this.txtIncome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIncome.Location = new System.Drawing.Point(128, 17);
            this.txtIncome.Name = "txtIncome";
            this.txtIncome.Size = new System.Drawing.Size(200, 25);
            this.txtIncome.TabIndex = 1;

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.Location = new System.Drawing.Point(15, 55);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(79, 19);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Description:";

            // txtDescription
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescription.Location = new System.Drawing.Point(100, 52);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(350, 25);
            this.txtDescription.TabIndex = 3;

            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAmount.Location = new System.Drawing.Point(470, 20);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(61, 19);
            this.lblAmount.TabIndex = 4;
            this.lblAmount.Text = "Amount:";

            // txtAmount
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAmount.Location = new System.Drawing.Point(537, 17);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(150, 25);
            this.txtAmount.TabIndex = 5;

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.Location = new System.Drawing.Point(470, 55);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(43, 19);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Date:";

            // dtpDate
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDate.Location = new System.Drawing.Point(519, 52);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(168, 25);
            this.dtpDate.TabIndex = 6;
            this.dtpDate.Value = System.DateTime.Now;

            // btnAddExpense
            this.btnAddExpense.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAddExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExpense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddExpense.ForeColor = System.Drawing.Color.White;
            this.btnAddExpense.Location = new System.Drawing.Point(720, 35);
            this.btnAddExpense.Name = "btnAddExpense";
            this.btnAddExpense.Size = new System.Drawing.Size(150, 45);
            this.btnAddExpense.TabIndex = 8;
            this.btnAddExpense.Text = "➕ Add Expense";
            this.btnAddExpense.UseVisualStyleBackColor = false;

            // dgvExpenses
            this.dgvExpenses.AllowUserToAddRows = false;
            this.dgvExpenses.AllowUserToDeleteRows = false;
            this.dgvExpenses.BackgroundColor = System.Drawing.Color.White;
            this.dgvExpenses.Location = new System.Drawing.Point(15, 100);
            this.dgvExpenses.Name = "dgvExpenses";
            this.dgvExpenses.ReadOnly = true;
            this.dgvExpenses.Size = new System.Drawing.Size(700, 300);
            this.dgvExpenses.TabIndex = 9;

            // btnAnalyze
            this.btnAnalyze.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnAnalyze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyze.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnalyze.ForeColor = System.Drawing.Color.White;
            this.btnAnalyze.Location = new System.Drawing.Point(15, 550);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(120, 40);
            this.btnAnalyze.TabIndex = 10;
            this.btnAnalyze.Text = "🤖 AI Analyze";
            this.btnAnalyze.UseVisualStyleBackColor = false;

            // lblTotalExpenses
            this.lblTotalExpenses.AutoSize = true;
            this.lblTotalExpenses.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalExpenses.Location = new System.Drawing.Point(15, 420);
            this.lblTotalExpenses.Name = "lblTotalExpenses";
            this.lblTotalExpenses.Size = new System.Drawing.Size(114, 19);
            this.lblTotalExpenses.TabIndex = 11;
            this.lblTotalExpenses.Text = "Total Expenses: $0.00";

            // lblRemaining
            this.lblRemaining.AutoSize = true;
            this.lblRemaining.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.Location = new System.Drawing.Point(15, 450);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(83, 19);
            this.lblRemaining.TabIndex = 12;
            this.lblRemaining.Text = "Remaining: $0.00";

            // lblAISuggestion
            this.lblAISuggestion.AutoSize = true;
            this.lblAISuggestion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAISuggestion.Location = new System.Drawing.Point(15, 490);
            this.lblAISuggestion.MaximumSize = new System.Drawing.Size(700, 0);
            this.lblAISuggestion.Name = "lblAISuggestion";
            this.lblAISuggestion.Size = new System.Drawing.Size(110, 15);
            this.lblAISuggestion.TabIndex = 13;
            this.lblAISuggestion.Text = "AI Suggestion: Ready";

            // lblCategoryStats
            this.lblCategoryStats.AutoSize = true;
            this.lblCategoryStats.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCategoryStats.Location = new System.Drawing.Point(730, 110);
            this.lblCategoryStats.Name = "lblCategoryStats";
            this.lblCategoryStats.Size = new System.Drawing.Size(145, 21);
            this.lblCategoryStats.TabIndex = 14;
            this.lblCategoryStats.Text = "📊 Category Stats:";

            // lstCategories
            this.lstCategories.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstCategories.FormattingEnabled = true;
            this.lstCategories.ItemHeight = 15;
            this.lstCategories.Location = new System.Drawing.Point(730, 140);
            this.lstCategories.Name = "lstCategories";
            this.lstCategories.Size = new System.Drawing.Size(350, 259);
            this.lstCategories.TabIndex = 15;

            // btnExport
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(150, 550);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 40);
            this.btnExport.TabIndex = 16;
            this.btnExport.Text = "📁 Export";
            this.btnExport.UseVisualStyleBackColor = false;

            // btnClearAll
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(260, 550);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(100, 40);
            this.btnClearAll.TabIndex = 17;
            this.btnClearAll.Text = "🗑️ Clear All";
            this.btnClearAll.UseVisualStyleBackColor = false;

            // btnOpenChat
            this.btnOpenChat.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnOpenChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenChat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnOpenChat.ForeColor = System.Drawing.Color.White;
            this.btnOpenChat.Location = new System.Drawing.Point(1010, 690);
            this.btnOpenChat.Name = "btnOpenChat";
            this.btnOpenChat.Size = new System.Drawing.Size(70, 60);
            this.btnOpenChat.TabIndex = 19;
            this.btnOpenChat.Text = "💬\nChat";
            this.btnOpenChat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnOpenChat.UseVisualStyleBackColor = false;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.btnOpenChat);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.lstCategories);
            this.Controls.Add(this.lblCategoryStats);
            this.Controls.Add(this.lblAISuggestion);
            this.Controls.Add(this.lblRemaining);
            this.Controls.Add(this.lblTotalExpenses);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.btnAddExpense);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtIncome);
            this.Controls.Add(this.lblIncome);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI Expense Analyzer Pro - Smart Budget Assistant";

            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            // Floating Chat Button
            this.btnOpenChat = new System.Windows.Forms.Button();
            this.btnOpenChat.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnOpenChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenChat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnOpenChat.ForeColor = System.Drawing.Color.White;
            this.btnOpenChat.Location = new System.Drawing.Point(1010, 690);
            this.btnOpenChat.Name = "btnOpenChat";
            this.btnOpenChat.Size = new System.Drawing.Size(70, 60);
            this.btnOpenChat.TabIndex = 19;
            this.btnOpenChat.Text = "💬\nChat";
            this.btnOpenChat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnOpenChat.UseVisualStyleBackColor = false;
            this.Controls.Add(this.btnOpenChat);
        }
    }
}