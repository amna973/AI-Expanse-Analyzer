using System;
using System.Windows.Forms;

namespace AIExpenseAnalyzer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                MessageBox.Show("Program started! About to show form...", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                MessageBox.Show("Creating Form1...", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Form1 form = new Form1();
                
                MessageBox.Show("Form1 created! Running application...", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Application.Run(form);
                
                MessageBox.Show("Application closed.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}\n\n{ex.StackTrace}", "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}