public class Register
{
    //Propeerties
    private string Username { get; set; }
    private string Password { get; set; }
    private string Email { get; set; }

    //Default Constructor
    // public Register() { }

    //Paramtertized Construcotr
    public Register(string username, string password, string email)
    {
        //"this" keyword is for pointoing to global variable while plain variable "usrname" is for local
    
        this.Username = username;
        this.Password = password;
        this.Email = email;
    }
}