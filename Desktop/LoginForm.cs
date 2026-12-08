using TodoList.Application.Services;
using TodoList.Domain.Entities;

namespace TodoList.Desktop;

public partial class LoginForm : Form
{
    private readonly AuthService? _authService;

    public LoginForm()
    {
        InitializeComponent();
    }

    public LoginForm(AuthService authService) : this()
    {
        _authService = authService;
    }

    public User? LoggedInUser { get; private set; }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            return;
        }

        try
        {
            LoggedInUser = _authService.Login(txtLogin.Text, txtPassword.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            return;
        }

        using var registerForm = new RegisterForm(_authService);

        if (registerForm.ShowDialog(this) == DialogResult.OK)
        {
            txtLogin.Text = registerForm.RegisteredLogin;
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
