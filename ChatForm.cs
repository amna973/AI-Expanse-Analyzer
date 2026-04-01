using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AIExpenseAnalyzer
{
    public class ChatForm : Form
    {
        private List<Expense> expenses;
        private decimal monthlyIncome;
        private RichTextBox txtChat;
        private TextBox txtInput;
        private Button btnSend;

        public ChatForm(List<Expense> expenses, decimal monthlyIncome)
        {
            this.expenses = expenses ?? new List<Expense>();
            this.monthlyIncome = monthlyIncome;
            InitializeComponent();
            LoadInitialMessage();
        }

        private void InitializeComponent()
        {
            this.Text = "💬 AI Finance Assistant";
            this.Size = new Size(450, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // Chat display area
            txtChat = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(415, 400),
                ReadOnly = true,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            // Input area
            txtInput = new TextBox
            {
                Location = new Point(10, 420),
                Size = new Size(330, 30),
                Font = new Font("Segoe UI", 10)
            };
            txtInput.KeyPress += TxtInput_KeyPress;

            // Send button
            btnSend = new Button
            {
                Text = "Send ➤",
                Location = new Point(350, 420),
                Size = new Size(75, 30),
                Font = new Font("Segoe UI", 9),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSend.Click += BtnSend_Click;

            // Status label
            var lblStatus = new Label
            {
                Text = "🤖 AI Assistant Ready",
                Location = new Point(10, 460),
                Size = new Size(415, 25),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8)
            };

            this.Controls.Add(txtChat);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnSend);
            this.Controls.Add(lblStatus);
        }

        private void LoadInitialMessage()
        {
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal remaining = monthlyIncome - totalExpenses;

            string message = "🌟 Welcome to AI Finance Assistant! 🌟\n\n";
            message += "📊 **Your Financial Summary:**\n";
            message += $"💰 Monthly Income: ${monthlyIncome:F2}\n";
            message += $"💸 Total Expenses: ${totalExpenses:F2}\n";
            message += $"💵 Remaining: ${remaining:F2}\n\n";
            message += "💡 **Ask me about:**\n";
            message += "• Total spending\n";
            message += "• Budget analysis\n";
            message += "• Category breakdown\n";
            message += "• Money saving tips\n\n";
            message += "How can I help you today? 💬";

            AppendMessage("Assistant", message, Color.FromArgb(46, 204, 113));
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async void TxtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private async System.Threading.Tasks.Task SendMessage()
        {
            string userMessage = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage))
                return;

            AppendMessage("You", userMessage, Color.FromArgb(52, 152, 219));
            txtInput.Clear();
            txtInput.Enabled = false;
            btnSend.Enabled = false;

            AppendMessage("Assistant", "Typing...", Color.Gray);
            await System.Threading.Tasks.Task.Delay(500);

            string response = GenerateAIResponse(userMessage);
            
            RemoveLastMessage();
            AppendMessage("Assistant", response, Color.FromArgb(46, 204, 113));

            txtInput.Enabled = true;
            btnSend.Enabled = true;
            txtInput.Focus();
        }

        private string GenerateAIResponse(string userQuestion)
        {
            string lowerQuestion = userQuestion.ToLower();
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal remaining = monthlyIncome - totalExpenses;

            if (lowerQuestion.Contains("total") || lowerQuestion.Contains("spent"))
            {
                return $"📊 You've spent a total of **${totalExpenses:F2}** across {expenses.Count} expenses.";
            }
            else if (lowerQuestion.Contains("remaining") || lowerQuestion.Contains("left") || lowerQuestion.Contains("budget"))
            {
                if (remaining < 0)
                    return $"⚠️ **Alert:** You're over budget by **${Math.Abs(remaining):F2}**! Consider reducing your expenses.";
                else
                    return $"✅ You have **${remaining:F2}** remaining for the month. That's {(remaining / monthlyIncome):P0} of your income!";
            }
            else if (lowerQuestion.Contains("category") || lowerQuestion.Contains("breakdown"))
            {
                if (expenses.Count == 0)
                    return "No expenses recorded yet. Add some expenses to see category breakdown!";
                
                var categories = expenses
                    .GroupBy(e => e.Category)
                    .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount), Count = g.Count() })
                    .OrderByDescending(g => g.Total);
                
                string result = "📂 **Spending by Category:**\n\n";
                foreach (var cat in categories)
                {
                    result += $"• **{cat.Category}**: ${cat.Total:F2} ({cat.Count} items)\n";
                }
                return result;
            }
            else if (lowerQuestion.Contains("highest") || lowerQuestion.Contains("largest"))
            {
                var highest = expenses.OrderByDescending(e => e.Amount).FirstOrDefault();
                if (highest != null)
                    return $"🔝 Your largest expense is **{highest.Description}** at **${highest.Amount:F2}** in category '{highest.Category}'.";
                else
                    return "No expenses recorded yet.";
            }
            else if (lowerQuestion.Contains("tip") || lowerQuestion.Contains("advice") || lowerQuestion.Contains("save"))
            {
                if (totalExpenses > monthlyIncome * 0.8m)
                {
                    return "💡 **Saving Tip:** You're spending over 80% of your income. Try to:\n" +
                           "• Reduce dining out by 50%\n" +
                           "• Cancel unused subscriptions\n" +
                           "• Look for cheaper alternatives\n" +
                           "• Set a monthly spending limit";
                }
                else if (remaining > monthlyIncome * 0.2m)
                {
                    return "🎯 **Great Job!** You're saving over 20% of your income. Consider:\n" +
                           "• Investing in mutual funds\n" +
                           "• Building an emergency fund\n" +
                           "• Starting a retirement account";
                }
                else
                {
                    return "💰 **Money Saving Tips:**\n" +
                           "• Use the 50/30/20 rule (Needs/Wants/Savings)\n" +
                           "• Track all small expenses\n" +
                           "• Use cashback apps\n" +
                           "• Meal prep to save on food costs";
                }
            }
            else
            {
                return "🤔 I can help you with:\n\n" +
                       "• **Total spent** - See your total expenses\n" +
                       "• **Budget remaining** - Check leftover money\n" +
                       "• **Category breakdown** - View spending by category\n" +
                       "• **Largest expense** - Find biggest purchase\n" +
                       "• **Saving tips** - Get money saving advice\n\n" +
                       "What would you like to know? 💬";
            }
        }

        private void AppendMessage(string sender, string message, Color color)
        {
            txtChat.SelectionStart = txtChat.TextLength;
            txtChat.SelectionLength = 0;
            
            txtChat.SelectionColor = color;
            txtChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            txtChat.AppendText($"{sender}: ");
            
            txtChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
            txtChat.SelectionColor = Color.Black;
            txtChat.AppendText($"{message}\n\n");
            
            txtChat.ScrollToCaret();
        }

        private void RemoveLastMessage()
        {
            string text = txtChat.Text;
            int lastIndex = text.LastIndexOf("\n\n");
            if (lastIndex > 0)
            {
                txtChat.Text = text.Substring(0, lastIndex);
            }
        }
    }
}