namespace FormsName
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnTom;
        private Button btnBob;
        private Button btnAlice;
        private Button btnCustomGreeting;
        private TextBox txtName;
        private Label lblName;
        private Label lblInstruction;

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
            this.btnTom = new Button();
            this.btnBob = new Button();
            this.btnAlice = new Button();
            this.btnCustomGreeting = new Button();
            this.txtName = new TextBox();
            this.lblName = new Label();
            this.lblInstruction = new Label();

            this.Text = "Приветствие";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.lblInstruction.Text = "Выберите имя или введите свое:";
            this.lblInstruction.Location = new System.Drawing.Point(20, 20);
            this.lblInstruction.Size = new System.Drawing.Size(350, 25);
            this.lblInstruction.Font = new System.Drawing.Font("Arial", 10F);

            this.btnTom.Text = "Tom";
            this.btnTom.Location = new System.Drawing.Point(20, 60);
            this.btnTom.Size = new System.Drawing.Size(100, 40);
            this.btnTom.Font = new System.Drawing.Font("Arial", 10F);
            this.btnTom.Click += new EventHandler(this.Tom);

            this.btnBob.Text = "Bob";
            this.btnBob.Location = new System.Drawing.Point(140, 60);
            this.btnBob.Size = new System.Drawing.Size(100, 40);
            this.btnBob.Font = new System.Drawing.Font("Arial", 10F);
            this.btnBob.Click += new EventHandler(this.Bob);

            this.btnAlice.Text = "Alice";
            this.btnAlice.Location = new System.Drawing.Point(260, 60);
            this.btnAlice.Size = new System.Drawing.Size(100, 40);
            this.btnAlice.Font = new System.Drawing.Font("Arial", 10F);
            this.btnAlice.Click += new EventHandler(this.Alice);

            this.lblName.Text = "Ваше имя:";
            this.lblName.Location = new System.Drawing.Point(20, 120);
            this.lblName.Size = new System.Drawing.Size(70, 25);
            this.lblName.Font = new System.Drawing.Font("Arial", 10F);

            this.txtName.Location = new System.Drawing.Point(100, 120);
            this.txtName.Size = new System.Drawing.Size(150, 25);
            this.txtName.Font = new System.Drawing.Font("Arial", 10F);

            this.btnCustomGreeting.Text = "Поздороваться";
            this.btnCustomGreeting.Location = new System.Drawing.Point(260, 115);
            this.btnCustomGreeting.Size = new System.Drawing.Size(100, 35);
            this.btnCustomGreeting.Font = new System.Drawing.Font("Arial", 10F);
            this.btnCustomGreeting.Click += new EventHandler(this.Name);

            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.btnTom);
            this.Controls.Add(this.btnBob);
            this.Controls.Add(this.btnAlice);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnCustomGreeting);
        }
    }
}