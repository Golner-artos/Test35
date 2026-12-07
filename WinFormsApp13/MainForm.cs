namespace WinFormsApp13
{
    public partial class MainForm : Form, IMultiplicationView
    {
        public event EventHandler NewExampleRequested;

        public MainForm()
        {
            InitializeComponent();
        }
        public void ShowExample(int first, int second, int result)
        {
            lblNumber1.Text = "Число 1:   " + first.ToString();
            lblNumber2.Text = "Число 2:   " + second.ToString();
            lblResult.Text = "Результат:   " + result.ToString();

            // Откладываем перерисовку до конца заполнения
            tlpGroups.SuspendLayout();

            FillGroup(flowLayoutPanel1, first);
            FillGroup(flowLayoutPanel2, second);
            FillGroup(flowLayoutPanel3, result);

            tlpGroups.ResumeLayout(true);
        }
        private void FillGroup(FlowLayoutPanel group, int count)
        {
            ClearGroup(group);

            int i;
            for (i = 0; i < count; i++)
            {
                PictureBox box = new PictureBox();
                box.Size = new System.Drawing.Size(50, 50);
                box.Margin = new Padding(2);
                box.SizeMode = PictureBoxSizeMode.Zoom;
                box.Image = imageList.Images[0];
                group.Controls.Add(box);
            }
        }
        private void ClearGroup(FlowLayoutPanel group)
        {
            while (group.Controls.Count > 0)
            {
                Control old = group.Controls[0];
                group.Controls.RemoveAt(0);
                old.Dispose();
            }
        }
        private void btnNewExample_Click(object sender, EventArgs e)
        {
            if (NewExampleRequested != null)
            {
                NewExampleRequested(this, EventArgs.Empty);
            }
        }
    }
}
