namespace diolin;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text;
        string password = txtPassword.Text;
        string email = txtEmail.Text;

        Register newUser = new Register(username, password, email);

        Console.WriteLine(newUser);

        MessageBox.Show($"Registration Success!");

    }
}
