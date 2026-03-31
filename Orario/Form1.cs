namespace Orario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private Button btnEsci;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnEsci = new Button();
            lblOrologio = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            components = new TextBox();
            SuspendLayout();
            // 
            // btnEsci
            // 
            btnEsci.Location = new Point(197, 226);
            btnEsci.Name = "btnEsci";
            btnEsci.Size = new Size(75, 23);
            btnEsci.TabIndex = 0;
            btnEsci.Text = "ESCI";
            btnEsci.UseVisualStyleBackColor = true;
            // 
            // lblOrologio
            // 
            lblOrologio.AutoSize = true;
            lblOrologio.Location = new Point(107, 9);
            lblOrologio.Name = "lblOrologio";
            lblOrologio.Size = new Size(67, 15);
            lblOrologio.TabIndex = 1;
            lblOrologio.Text = "OROLOGIO";
            lblOrologio.Click += label1_Click;
            // 
            // components
            // 
            components.Location = new Point(93, 49);
            components.Name = "components";
            components.Size = new Size(100, 23);
            components.TabIndex = 2;
            components.Text = "Text";
            components.TextAlign = HorizontalAlignment.Center;
            // 
            // Form1
            // 
            ClientSize = new Size(284, 261);
            Controls.Add(components);
            Controls.Add(lblOrologio);
            Controls.Add(btnEsci);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();

        }
        private Label lblOrologio;

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private System.Windows.Forms.Timer timer1;
        private System.ComponentModel.IContainer components;
        private TextBox components;
    }
}
