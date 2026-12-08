using System.ComponentModel;
using TodoList.Application.Services;
using TodoList.Domain.Entities;

namespace TodoList.Desktop;

public partial class TasksForm : Form
{
    private readonly TaskService? _taskService;
    private readonly User? _user;
    private BindingList<TodoTask>? _tasks;
    private bool _loading;

    public TasksForm()
    {
        InitializeComponent();
    }

    public TasksForm(TaskService taskService, User user) : this()
    {
        _taskService = taskService;
        _user = user;
    }

    private void TasksForm_Load(object? sender, EventArgs e)
    {
        LoadTasks();
    }

    private void LoadTasks()
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        try
        {
            _loading = true;
            _tasks = new BindingList<TodoTask>(_taskService.GetTasks(_user.Id).ToList());
            dataGridView1.DataSource = _tasks;
            ConfigureColumns();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось загрузить задачи", ex);
        }
        finally
        {
            _loading = false;
        }
    }

    private void ConfigureColumns()
    {
        HideColumn("Id");
        HideColumn("UserId");

        ConfigureColumn("Title", "Название");
        ConfigureColumn("Description", "Описание");
        ConfigureColumn("CreatedAt", "Создана");

        if (FindColumn("CreatedAt") is { } createdColumn)
        {
            createdColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }

        if (FindColumn("IsDone") is { } doneColumn)
        {
            doneColumn.HeaderText = "Выполнено";
            doneColumn.ReadOnly = false;
            doneColumn.Width = 100;
        }
    }

    private void ConfigureColumn(string name, string header)
    {
        if (FindColumn(name) is not { } column)
        {
            return;
        }

        column.HeaderText = header;
        column.ReadOnly = true;
    }

    private void HideColumn(string name)
    {
        if (FindColumn(name) is { } column)
        {
            column.Visible = false;
        }
    }

    private DataGridViewColumn? FindColumn(string name)
    {
        return dataGridView1.Columns.Contains(name) ? dataGridView1.Columns[name] : null;
    }

    private TodoTask? CurrentTask()
    {
        return dataGridView1.CurrentRow?.DataBoundItem as TodoTask;
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        using var dialog = new TaskEditForm();

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _taskService.Create(_user.Id, dialog.TaskTitle, dialog.TaskDescription);
            LoadTasks();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось добавить задачу", ex);
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        TodoTask? task = CurrentTask();

        if (task is null)
        {
            MessageBox.Show("Выберите задачу в списке.", "Удаление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show($"Удалить задачу «{task.Title}»?", "Удаление",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _taskService.Delete(task.Id, _user.Id);
            LoadTasks();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось удалить задачу", ex);
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        LoadTasks();
    }

    private void dataGridView1_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_loading || e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        if (_taskService is null || _user is null)
        {
            return;
        }

        if (dataGridView1.Columns[e.ColumnIndex].DataPropertyName != nameof(TodoTask.IsDone))
        {
            return;
        }

        if (dataGridView1.Rows[e.RowIndex].DataBoundItem is not TodoTask task)
        {
            return;
        }

        try
        {
            _taskService.SetDone(task.Id, _user.Id, task.IsDone);
        }
        catch (Exception ex)
        {
            ShowError("Не удалось сохранить отметку", ex);
            LoadTasks();
        }
    }

    private void dataGridView1_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dataGridView1.IsCurrentCellDirty)
        {
            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void ShowError(string message, Exception ex)
    {
        MessageBox.Show(message + ": " + ex.Message, "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
