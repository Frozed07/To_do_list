#nullable enable

namespace TodoList.Desktop;

partial class TasksForm
{
    private System.ComponentModel.IContainer? components = null;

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
        dataGridView1 = new DataGridView();
        btnAdd = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        SuspendLayout();
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.AllowUserToResizeRows = false;
        dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        dataGridView1.BackgroundColor = SystemColors.Window;
        dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dataGridView1.Location = new Point(12, 12);
        dataGridView1.MultiSelect = false;
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersVisible = false;
        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new Size(770, 496);
        dataGridView1.TabIndex = 0;
        dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
        dataGridView1.CurrentCellDirtyStateChanged += dataGridView1_CurrentCellDirtyStateChanged;
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.Location = new Point(794, 12);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(96, 32);
        btnAdd.TabIndex = 1;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.Location = new Point(794, 52);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(96, 32);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Удалить";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(794, 92);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(96, 32);
        btnRefresh.TabIndex = 3;
        btnRefresh.Text = "Обновить";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // TasksForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 520);
        Controls.Add(btnRefresh);
        Controls.Add(btnDelete);
        Controls.Add(btnAdd);
        Controls.Add(dataGridView1);
        MinimumSize = new Size(700, 400);
        Name = "TasksForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Мои задачи";
        Load += TasksForm_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ResumeLayout(false);
    }

    private DataGridView dataGridView1 = null!;
    private Button btnAdd = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
}
