namespace TodoList.Desktop;

public partial class TaskEditForm : Form
{
    public TaskEditForm()
    {
        InitializeComponent();
    }

    public string TaskTitle => txtTitle.Text.Trim();

    public string TaskDescription => txtDescription.Text.Trim();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (TaskTitle.Length == 0)
        {
            MessageBox.Show("Название задачи не может быть пустым.", "Проверка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
