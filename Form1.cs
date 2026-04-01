using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;

namespace AIExpenseAnalyzer
{
    public partial class Form1 : Form
    {
        private List<Expense> expenses = new List<Expense>();
        private decimal monthlyIncome = 0;
        private AIModel aiModel;
        private System.Windows.Forms.Timer successTimer;

        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
            aiModel = new AIModel();
            InitializeForm();
            SetupEventHandlers();

            // Attach click events
            this.btnAddExpense.Click += new System.EventHandler(this.btnAddExpense_Click);
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            this.btnOpenChat.Click += new System.EventHandler(this.btnOpenChat_Click);
        }

        private void InitializeForm()
        {
            lblTotalExpenses.Text = "📊 Total Expenses: $0.00";
            lblRemaining.Text = "💰 Remaining: $0.00";
            lblAISuggestion.Text = "🤖 AI Suggestion: Add your monthly income and expenses to get personalized insights!";
            lblAISuggestion.ForeColor = Color.FromArgb(52, 73, 94);
            dtpDate.Value = DateTime.Now;
            dtpDate.MaxDate = DateTime.Now;
            txtIncome.Text = "";
            txtIncome.ForeColor = Color.Gray;

            successTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            successTimer.Tick += (s, e) =>
            {
                if (lblAISuggestion.Text.StartsWith("✅"))
                {
                    lblAISuggestion.Text = "🤖 AI Suggestion: Click 'AI Analyze' for detailed insights!";
                    lblAISuggestion.ForeColor = Color.FromArgb(52, 73, 94);
                }
                successTimer.Stop();
            };
        }

        private void SetupEventHandlers()
        {
            txtAmount.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    btnAddExpense.PerformClick();
                }
            };

            txtDescription.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    txtAmount.Focus();
                }
            };

            txtAmount.TextChanged += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    if (!decimal.TryParse(txtAmount.Text, out _))
                    {
                        txtAmount.BackColor = Color.LightPink;
                    }
                    else
                    {
                        txtAmount.BackColor = Color.White;
                    }
                }
                else
                {
                    txtAmount.BackColor = Color.White;
                }
            };
        }

        private void SetupDataGridView()
        {
            dgvExpenses.Columns.Clear();
            dgvExpenses.Columns.Add("Date", "📅 Date");
            dgvExpenses.Columns.Add("Description", "📝 Description");
            dgvExpenses.Columns.Add("Amount", "💰 Amount");
            dgvExpenses.Columns.Add("Category", "🏷️ Category");

            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.RowTemplate.Height = 35;
            dgvExpenses.Font = new Font("Segoe UI", 10F);
            dgvExpenses.AllowUserToOrderColumns = true;

            if (dgvExpenses.Columns["Amount"] != null)
            {
                dgvExpenses.Columns["Amount"].DefaultCellStyle.Format = "C2";
                dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            dgvExpenses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.Fixed3D;
            dgvExpenses.GridColor = Color.FromArgb(200, 200, 200);
        }

        private async void btnAddExpense_Click(object sender, EventArgs e)
        {
            try
            {
                if (expenses.Count == 0 && string.IsNullOrWhiteSpace(txtIncome.Text))
                {
                    ShowValidationMessage("Please enter your monthly income to start tracking expenses.",
                        "Income Required", txtIncome);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(txtIncome.Text))
                {
                    if (decimal.TryParse(txtIncome.Text, out decimal newIncome))
                    {
                        monthlyIncome = newIncome;
                        txtIncome.BackColor = Color.White;
                    }
                    else
                    {
                        ShowValidationMessage("Please enter a valid numeric value for monthly income.",
                            "Invalid Income", txtIncome);
                        return;
                    }
                }

                string description = txtDescription.Text.Trim();
                if (string.IsNullOrWhiteSpace(description))
                {
                    ShowValidationMessage("Please enter a description for the expense.",
                        "Description Required", txtDescription);
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    ShowValidationMessage("Please enter a valid positive amount for the expense.",
                        "Invalid Amount", txtAmount);
                    return;
                }

                btnAddExpense.Enabled = false;
                btnAddExpense.Text = "⏳ Adding...";
                Application.DoEvents();

                string category = await Task.Run(() => aiModel.CategorizeExpense(description, amount));
                DateTime expenseDate = dtpDate.Value;

                Expense expense = new Expense
                {
                    Date = expenseDate,
                    Description = description,
                    Amount = amount,
                    Category = category
                };
                expenses.Add(expense);

                int rowIndex = dgvExpenses.Rows.Add(
                    expense.Date.ToShortDateString(),
                    expense.Description,
                    expense.Amount,
                    expense.Category
                );

                if (dgvExpenses.Rows.Count > 0 && rowIndex >= 0)
                {
                    dgvExpenses.FirstDisplayedScrollingRowIndex = rowIndex;
                    dgvExpenses.Rows[rowIndex].Selected = true;
                }

                txtDescription.Clear();
                txtAmount.Clear();
                txtDescription.Focus();

                UpdateTotalsDisplay();
                UpdateCategoryList();

                ShowSuccessMessage($"✅ Expense added successfully! Category: {category}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding expense: {ex.Message}\n\nPlease try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddExpense.Enabled = true;
                btnAddExpense.Text = "➕ Add Expense";
            }
        }

        private void ShowValidationMessage(string message, string title, TextBox focusedTextBox)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusedTextBox.Focus();
            focusedTextBox.SelectAll();
        }

        private void ShowSuccessMessage(string message)
        {
            lblAISuggestion.Text = message;
            lblAISuggestion.ForeColor = Color.Green;
            successTimer.Start();
        }

        private void UpdateTotalsDisplay()
        {
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal remaining = monthlyIncome - totalExpenses;

            lblTotalExpenses.Text = $"📊 Total Expenses: {totalExpenses:C}";

            if (monthlyIncome > 0)
            {
                lblRemaining.Text = $"💰 Remaining: {remaining:C}";

                if (remaining < 0)
                {
                    lblRemaining.ForeColor = Color.Red;
                    lblRemaining.Text += " ⚠️ (Over Budget!)";
                }
                else if (remaining < monthlyIncome * 0.1m)
                {
                    lblRemaining.ForeColor = Color.Orange;
                    lblRemaining.Text += " ⚠️ (Low Savings)";
                }
                else
                {
                    lblRemaining.ForeColor = Color.Green;
                    lblRemaining.Text += " ✓ (On Track)";
                }
            }
            else
            {
                lblRemaining.Text = $"💰 Remaining: ${remaining:F2}";
                lblRemaining.ForeColor = Color.Gray;
            }
        }

        private void UpdateCategoryList()
        {
            lstCategories.Items.Clear();

            if (expenses.Count == 0)
            {
                lstCategories.Items.Add("No expenses added yet");
                lstCategories.ForeColor = Color.Gray;
                return;
            }

            lstCategories.ForeColor = Color.Black;
            var categorySummary = expenses
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount), Count = g.Count() })
                .OrderByDescending(g => g.Total)
                .ToList();

            foreach (var cat in categorySummary)
            {
                string percentage = monthlyIncome > 0 ? $" ({(cat.Total / monthlyIncome):P1})" : "";
                string item = $"{cat.Category}: {cat.Total:C} - {cat.Count} items{percentage}";
                lstCategories.Items.Add(item);
            }
        }

        private async void btnAnalyze_Click(object sender, EventArgs e)
        {
            try
            {
                if (expenses.Count == 0)
                {
                    MessageBox.Show("Please add some expenses first to get AI-powered analysis.",
                        "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (monthlyIncome == 0)
                {
                    MessageBox.Show("Please set your monthly income for accurate analysis.",
                        "Income Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtIncome.Focus();
                    return;
                }

                btnAnalyze.Enabled = false;
                btnAnalyze.Text = "🤖 Analyzing...";
                Application.DoEvents();

                var analysis = await Task.Run(() => aiModel.AnalyzeExpenses(expenses, monthlyIncome));

                lblAISuggestion.Text = analysis.Suggestion;
                lblAISuggestion.ForeColor = analysis.IsWarning ? Color.Red : Color.DarkGreen;

                if (analysis.Recommendations != null && analysis.Recommendations.Any())
                {
                    string recommendations = "💡 AI Recommendations:\n\n";
                    foreach (var rec in analysis.Recommendations)
                    {
                        recommendations += $"• {rec}\n";
                    }

                    DialogResult result = MessageBox.Show(recommendations + "\n\nWould you like to save these recommendations?",
                        "AI Insights", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        SaveRecommendations(analysis.Recommendations);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during analysis: {ex.Message}\n\nPlease try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAnalyze.Text = "🤖 AI Analyze";
                btnAnalyze.Enabled = true;
            }
        }

        private void SaveRecommendations(List<string> recommendations)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    saveFileDialog.DefaultExt = "txt";
                    saveFileDialog.FileName = $"AI_Recommendations_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                    saveFileDialog.Title = "Save AI Recommendations";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string content = "AI EXPENSE ANALYZER RECOMMENDATIONS\n";
                        content += "=====================================\n\n";
                        content += $"Generated on: {DateTime.Now:MMMM dd, yyyy HH:mm:ss}\n\n";
                        content += "RECOMMENDATIONS:\n";
                        content += "----------------\n\n";

                        for (int i = 0; i < recommendations.Count; i++)
                        {
                            content += $"{i + 1}. {recommendations[i]}\n\n";
                        }

                        File.WriteAllText(saveFileDialog.FileName, content);

                        MessageBox.Show("Recommendations saved successfully!", "Save Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving recommendations: {ex.Message}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (expenses.Count == 0)
                {
                    MessageBox.Show("No expenses to export. Please add some expenses first.",
                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    saveFileDialog.DefaultExt = "csv";
                    saveFileDialog.FileName = $"Expense_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    saveFileDialog.Title = "Export Expenses Report";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        btnExport.Enabled = false;
                        btnExport.Text = "📁 Exporting...";
                        Application.DoEvents();

                        string content = await Task.Run(() => GenerateCSVContent());
                        await File.WriteAllTextAsync(saveFileDialog.FileName, content);

                        MessageBox.Show($"Expenses exported successfully!\n\nFile saved to:\n{saveFileDialog.FileName}",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnExport.Enabled = true;
                btnExport.Text = "📁 Export";
            }
        }

        private string GenerateCSVContent()
        {
            var lines = new List<string>();
            lines.Add("\"Date\",\"Description\",\"Amount\",\"Category\"");

            foreach (var e in expenses)
            {
                lines.Add($"\"{e.Date:yyyy-MM-dd}\",\"{e.Description.Replace("\"", "\"\"")}\",{e.Amount},\"{e.Category}\"");
            }

            lines.Add("");
            lines.Add("\"SUMMARY\"");
            lines.Add($"\"Total Expenses\",\"{expenses.Sum(e => e.Amount):C}\"");
            lines.Add($"\"Monthly Income\",\"{monthlyIncome:C}\"");
            lines.Add($"\"Remaining\",\"{(monthlyIncome - expenses.Sum(e => e.Amount)):C}\"");
            lines.Add($"\"Number of Transactions\",\"{expenses.Count}\"");
            lines.Add($"\"Average Expense\",\"{(expenses.Sum(e => e.Amount) / expenses.Count):C}\"");
            lines.Add($"\"Generated On\",\"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\"");

            return string.Join(Environment.NewLine, lines);
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear ALL expenses? This action cannot be undone.",
                "Confirm Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                expenses.Clear();
                dgvExpenses.Rows.Clear();
                lstCategories.Items.Clear();
                UpdateTotalsDisplay();
                lblAISuggestion.Text = "🤖 AI Suggestion: Add your expenses to get personalized recommendations!";
                lblAISuggestion.ForeColor = Color.FromArgb(52, 73, 94);

                if (MessageBox.Show("Do you also want to clear the monthly income?", "Clear Income",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    txtIncome.Clear();
                    monthlyIncome = 0;
                    UpdateTotalsDisplay();
                }

                MessageBox.Show("All expenses have been cleared.", "Cleared",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOpenChat_Click(object sender, EventArgs e)
        {
            AIExpenseAnalyzer.ChatForm chatForm = new AIExpenseAnalyzer.ChatForm(expenses, monthlyIncome); chatForm.StartPosition = FormStartPosition.Manual;
            chatForm.Location = new Point(
                this.Location.X + this.Width - chatForm.Width - 20,
                this.Location.Y + this.Height - chatForm.Height - 100
            );
            chatForm.Show();
            chatForm.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            successTimer?.Stop();
            successTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }

    public class Expense
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
    }

    public class AIAnalysisResult
    {
        public string Suggestion { get; set; }
        public bool IsWarning { get; set; }
        public Dictionary<string, decimal> CategoryBreakdown { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class AIModel
    {
        private Dictionary<string, List<string>> categoryKeywords;

        public AIModel()
        {
            InitializeCategoryKeywords();
        }

        private void InitializeCategoryKeywords()
        {
            categoryKeywords = new Dictionary<string, List<string>>
            {
                ["Food & Dining"] = new List<string> { "food", "restaurant", "cafe", "lunch", "dinner", "breakfast",
                    "pizza", "burger", "groceries", "grocery", "supermarket", "meal", "starbucks",
                    "coffee", "snack", "dining", "takeout", "delivery", "kfc", "mcdonald", "subway",
                    "chipotle", "domino", "panda express" },

                ["Transportation"] = new List<string> { "uber", "taxi", "bus", "train", "flight", "travel",
                    "gas", "fuel", "parking", "metro", "subway", "lyft", "airline", "commute",
                    "toll", "maintenance", "repair", "car wash" },

                ["Utilities & Bills"] = new List<string> { "electricity", "water", "gas bill", "internet", "phone",
                    "mobile", "rent", "mortgage", "insurance", "subscription", "netflix", "spotify",
                    "utility", "cable", "wifi", "broadband", "electric", "trash", "sewage" },

                ["Entertainment"] = new List<string> { "movie", "concert", "game", "sports", "hulu",
                    "disney+", "cinema", "theatre", "amc", "event", "show", "streaming",
                    "netflix", "hbo", "prime video", "youtube premium" },

                ["Shopping"] = new List<string> { "amazon", "walmart", "target", "clothes", "shoes",
                    "electronics", "store", "mall", "online", "best buy", "costco", "retail",
                    "apparel", "accessories", "jewelry", "gadget" },

                ["Healthcare"] = new List<string> { "doctor", "hospital", "pharmacy", "medicine", "gym",
                    "fitness", "health", "dentist", "clinic", "prescription", "cvs", "walgreens",
                    "vitamins", "supplements", "medical", "therapy" },

                ["Education"] = new List<string> { "course", "book", "tuition", "school", "university",
                    "college", "training", "workshop", "certification", "online course",
                    "textbook", "class", "seminar" },

                ["Personal Care"] = new List<string> { "haircut", "salon", "spa", "massage", "beauty",
                    "barber", "cosmetics", "skincare", "grooming", "makeup", "nails" },

                ["Housing"] = new List<string> { "furniture", "decor", "repair", "maintenance", "renovation",
                    "home", "appliance", "hardware", "tools" }
            };
        }

        public string CategorizeExpense(string description, decimal amount)
        {
            description = description.ToLower();

            foreach (var category in categoryKeywords)
            {
                foreach (string keyword in category.Value)
                {
                    if (description.Contains(keyword))
                        return category.Key;
                }
            }

            if (amount > 1000)
                return "Large Purchase";
            else if (amount > 500)
                return "Major Expense";
            else if (amount < 20 && (description.Contains("coffee") || description.Contains("snack")))
                return "Small Treats";

            return "Other";
        }

        public AIAnalysisResult AnalyzeExpenses(List<Expense> expenses, decimal monthlyIncome)
        {
            var result = new AIAnalysisResult();
            decimal totalExpenses = expenses.Sum(e => e.Amount);

            result.CategoryBreakdown = expenses
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            result.Suggestion = GenerateAISuggestion(expenses, totalExpenses, monthlyIncome);
            result.Recommendations = GenerateRecommendations(expenses, totalExpenses);
            result.IsWarning = totalExpenses > monthlyIncome * 0.9m;

            return result;
        }

        private string GenerateAISuggestion(List<Expense> expenses, decimal totalExpenses, decimal monthlyIncome)
        {
            if (monthlyIncome == 0)
                return "📝 Please set your monthly income for personalized suggestions.";

            decimal remaining = monthlyIncome - totalExpenses;
            string suggestion = "";

            if (remaining < 0)
            {
                suggestion = $"⚠️ CRITICAL: You're overspending by {Math.Abs(remaining):C}. ";
                var topCategory = expenses.GroupBy(e => e.Category)
                    .OrderByDescending(g => g.Sum(e => e.Amount))
                    .First();
                suggestion += $"Your highest expense is '{topCategory.Key}' at {topCategory.Sum(e => e.Amount):C}. ";
                suggestion += "Consider reducing these expenses immediately.";
            }
            else if (remaining < monthlyIncome * 0.1m)
            {
                suggestion = $"⚠️ Warning: Low savings rate. Only {remaining:C} left. ";
                suggestion += "Try to cut back on non-essential spending to build an emergency fund.";
            }
            else if (remaining < monthlyIncome * 0.2m)
            {
                suggestion = $"📊 Moderate savings. You have {remaining:C} remaining. ";
                suggestion += "Consider investing 20% of your income for long-term wealth building.";
            }
            else
            {
                suggestion = $"✅ Excellent! You're saving {remaining:C} ({remaining / monthlyIncome:P}). ";
                suggestion += "Consider investing your savings or building an emergency fund if you haven't already.";
            }

            suggestion += "\n\n💡 AI Insights:\n";

            var highCategories = expenses.GroupBy(e => e.Category)
                .Where(g => g.Sum(e => e.Amount) > totalExpenses * 0.3m)
                .ToList();

            foreach (var category in highCategories)
            {
                suggestion += $"• {category.Key} takes {category.Sum(e => e.Amount) / totalExpenses:P} of your budget. ";
                suggestion += GetCategoryAdvice(category.Key);
                suggestion += "\n";
            }

            var subscriptions = expenses.Where(e => e.Description.ToLower().Contains("subscription") ||
                e.Description.ToLower().Contains("netflix") || e.Description.ToLower().Contains("spotify") ||
                e.Description.ToLower().Contains("hulu") || e.Description.ToLower().Contains("prime"));

            if (subscriptions.Any())
            {
                decimal subscriptionTotal = subscriptions.Sum(e => e.Amount);
                suggestion += $"• You're spending {subscriptionTotal:C} on subscriptions. ";
                suggestion += "Review if all are necessary and cancel unused ones.\n";
            }

            return suggestion;
        }

        private string GetCategoryAdvice(string category)
        {
            switch (category)
            {
                case "Food & Dining":
                    return "Try meal prepping and cooking at home more often to reduce costs by 30-40%.";
                case "Entertainment":
                    return "Look for free alternatives like local parks, libraries, or community events.";
                case "Shopping":
                    return "Implement a 24-hour waiting period before non-essential purchases.";
                case "Transportation":
                    return "Consider carpooling or using public transport to save on travel costs.";
                case "Utilities & Bills":
                    return "Shop around for better rates on utilities and services annually.";
                case "Healthcare":
                    return "Preventive care and healthy lifestyle can reduce long-term healthcare costs.";
                default:
                    return "Review if all expenses in this category are necessary.";
            }
        }

        private List<string> GenerateRecommendations(List<Expense> expenses, decimal totalExpenses)
        {
            var recommendations = new List<string>();

            var highestExpense = expenses.OrderByDescending(e => e.Amount).FirstOrDefault();
            if (highestExpense != null && highestExpense.Amount > totalExpenses * 0.3m)
            {
                recommendations.Add($"Your single largest expense is '{highestExpense.Description}' at {highestExpense.Amount:C}. Consider if this is necessary or can be reduced.");
            }

            var frequentPurchases = expenses
                .Where(e => e.Amount < 50)
                .GroupBy(e => e.Category)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (frequentPurchases != null && frequentPurchases.Count() > 10)
            {
                recommendations.Add($"You have {frequentPurchases.Count()} small purchases in '{frequentPurchases.Key}'. These small expenses add up - track them carefully.");
            }

            return recommendations;
        }
    }
}