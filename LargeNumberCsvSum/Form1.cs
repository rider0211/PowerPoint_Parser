using System;
using System.Windows.Forms;
using LargeNumberCsvSum.Services;

namespace LargeNumberCsvSum
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var source = new CsvNumberSource(dialog.FileName);
                        var numbers = source.ReadNumbers();

                        string result = LargeNumberSummer.SumLastTenDigits(numbers);

                        txtResult.Text = $"Final 10 digits of the sum:\r\n{result}";
                    }
                    catch (Exception ex)
                    {
                        txtResult.Text = "Error: " + ex.Message;
                    }
                }
            }
        }
    }
}
