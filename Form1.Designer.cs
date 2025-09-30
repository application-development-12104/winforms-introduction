namespace diolin;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private TextBox txtUsername, txtPassword, txtEmail;
    private Button btnRegister;
    private Label lblUsername, lblPassword, lblEmail;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Text = "User Registration";
        this.StartPosition = FormStartPosition.CenterScreen;

        //
        lblUsername = new Label { Text = "Username: ", Location = new System.Drawing.Point(20, 20) };
        lblPassword = new Label { Text = "Password: ", Location = new System.Drawing.Point(20, 60) };
        lblEmail = new Label { Text = "Email", Location = new System.Drawing.Point(20, 100) };

        //Textboxes

        txtUsername = new TextBox { Location = new System.Drawing.Point(150, 20), Width = 200 };
        txtPassword = new TextBox { Location = new System.Drawing.Point(150, 60), Width = 200 };
        txtEmail = new TextBox { Location = new System.Drawing.Point(150, 100), Width = 200 };

        //Butttons
        btnRegister = new Button { Text = "Register", Location = new System.Drawing.Point(150, 220), Size = new System.Drawing.Size(120, 40) };


        //Event handlers
        btnRegister.Click += new EventHandler(this.btnRegister_Click);

        this.Controls.Add(lblUsername);
        this.Controls.Add(lblPassword);
        this.Controls.Add(lblEmail);
        this.Controls.Add(txtUsername);
        this.Controls.Add(txtPassword);
        this.Controls.Add(txtEmail);
        this.Controls.Add(btnRegister);
    }

    #endregion
}
