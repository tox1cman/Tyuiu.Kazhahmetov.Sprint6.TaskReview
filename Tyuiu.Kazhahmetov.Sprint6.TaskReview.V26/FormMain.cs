using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.Kazhahmetov.Sprint6.TaskReview.V26.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.Kazhahmetov.Sprint6.TaskReview.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        static DataService ds = new DataService();
               
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelMatrix_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxRows_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = Convert.ToInt32(textBoxRows.Text);
                int cols = Convert.ToInt32(textBoxCols.Text);
                int[,] array = new int[rows, cols];

                int n1 = Convert.ToInt32(textBoxn1.Text);
                int n2 = Convert.ToInt32(textBoxn2.Text);

                int R = Convert.ToInt32(textBoxR.Text) - 1;
                int k = Convert.ToInt32(textBoxk.Text);
                int l = Convert.ToInt32(textBoxl.Text);

                int res = ds.result_GetMatrix(array, n1, n2, R, k, l);
                int[,] res_matrix = ds.res_array;

                textBoxGetRes.Text = Convert.ToString(res);

                dataGridViewMatrix.ColumnCount = cols;
                dataGridViewMatrix.RowCount = rows;


                for (int i = 0; i < cols; i++)
                {
                    dataGridViewMatrix.Columns[i].Width = 25;
                }

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(res_matrix[i, j]);
                    }

                }
                dataGridViewMatrix.ReadOnly = true;
                dataGridViewMatrix.AllowUserToOrderColumns = false;
                dataGridViewMatrix.AllowUserToResizeColumns = false;
                dataGridViewMatrix.AllowUserToResizeRows = false;
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void buttonGetRes_Click(object sender, EventArgs e)
        {
            
        }
    }
}
