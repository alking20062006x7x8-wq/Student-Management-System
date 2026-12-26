// فورم التدريسيين - بدون سحب وإفلات، كل شي ينبني بالكود
// الاستخدام: Add > Class باسم FrmInstructors.cs، امسح محتواه والصق هذا الكود مكانه.

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public class FrmInstructors : Form
{
    TextBox txtName = new TextBox();
    TextBox txtDegree = new TextBox();
    Button btnAdd = new Button();
    Button btnEdit = new Button();
    Button btnDelete = new Button();
    Button btnClear = new Button();
    Button btnClose = new Button();
    DataGridView dgv = new DataGridView();

    public FrmInstructors()
    {
        Text = "إدارة التدريسيين";
        ClientSize = new Size(620, 520);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        RightToLeft = RightToLeft.Yes;
        Font = new Font("Segoe UI", 10);

        // ----- الحقول -----
        txtName.Location = new Point(20, 20);
        txtName.Size = new Size(380, 26);
        AddLabel("الاسم الكامل:", 410, 24);

        txtDegree.Location = new Point(20, 60);
        txtDegree.Size = new Size(380, 26);
        AddLabel("الشهادة:", 410, 64);

        // ----- الأزرار -----
        btnAdd.Text = "إضافة";
        btnAdd.Location = new Point(20, 100);
        btnAdd.Size = new Size(90, 34);
        btnAdd.Click += (s, e) => AddInstructor();

        btnEdit.Text = "تعديل";
        btnEdit.Location = new Point(120, 100);
        btnEdit.Size = new Size(90, 34);
        btnEdit.Click += (s, e) => EditInstructor();

        btnDelete.Text = "حذف";
        btnDelete.Location = new Point(220, 100);
        btnDelete.Size = new Size(90, 34);
        btnDelete.Click += (s, e) => DeleteInstructor();

        btnClear.Text = "مسح الحقول";
        btnClear.Location = new Point(320, 100);
        btnClear.Size = new Size(100, 34);
        btnClear.Click += (s, e) => ClearFields();

        // ----- الجدول -----
        dgv.Location = new Point(20, 150);
        dgv.Size = new Size(580, 310);
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.RowHeadersVisible = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.SelectionChanged += (s, e) => FillFieldsFromSelection();

        // ----- الإغلاق -----
        btnClose.Text = "إغلاق";
        btnClose.Location = new Point(530, 472);
        btnClose.Size = new Size(70, 34);
        btnClose.Click += (s, e) => Close();

        Controls.Add(txtName);
        Controls.Add(txtDegree);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(btnClear);
        Controls.Add(dgv);
        Controls.Add(btnClose);

        CancelButton = btnClose;

        LoadGrid();
    }

    void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
        });
    }

    void Info(string text)
    {
        MessageBox.Show(this, text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
    }

    // رقم التدريسي المحدد أو -1
    int SelectedId()
    {
        if (dgv.CurrentRow == null) return -1;
        return Convert.ToInt32(dgv.CurrentRow.Cells["InstructorID"].Value);
    }

    // ----- تحميل الجدول -----
    void LoadGrid()
    {
        try
        {
            DataTable dt = Db.Query(
                @"SELECT InstructorID, FullName AS [الاسم الكامل], Degree AS [الشهادة]
                  FROM Instructors
                  ORDER BY FullName");
            dgv.DataSource = dt;
            dgv.Columns["InstructorID"].Visible = false;
        }
        catch (Exception ex)
        {
            Info("تعذر قراءة التدريسيين:\n" + ex.Message);
        }
    }

    // لما تختار صف، تنعبي الحقول ببياناته
    void FillFieldsFromSelection()
    {
        if (dgv.CurrentRow == null) return;
        txtName.Text = dgv.CurrentRow.Cells["الاسم الكامل"].Value?.ToString() ?? "";
        txtDegree.Text = dgv.CurrentRow.Cells["الشهادة"].Value?.ToString() ?? "";
    }

    void ClearFields()
    {
        txtName.Clear();
        txtDegree.Clear();
        dgv.ClearSelection();
        txtName.Focus();
    }

    // ----- إضافة -----
    void AddInstructor()
    {
        if (txtName.Text.Trim() == "")
        {
            Info("الاسم لازم يكون مكتوب.");
            return;
        }

        try
        {
            Db.Execute(
                "INSERT INTO Instructors (FullName, Degree) VALUES (@n, @d)",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@d", DegreeOrNull()));

            Info("تمت إضافة التدريسي.");
            ClearFields();
            LoadGrid();
        }
        catch (Exception ex)
        {
            Info("تعذر الإضافة:\n" + ex.Message);
        }
    }

    // ----- تعديل -----
    void EditInstructor()
    {
        int id = SelectedId();
        if (id < 0)
        {
            Info("اختار تدريسي من الجدول أولاً.");
            return;
        }
        if (txtName.Text.Trim() == "")
        {
            Info("الاسم لازم يكون مكتوب.");
            return;
        }

        try
        {
            Db.Execute(
                "UPDATE Instructors SET FullName = @n, Degree = @d WHERE InstructorID = @id",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@d", DegreeOrNull()),
                new SqlParameter("@id", id));

            Info("تم حفظ التعديل.");
            LoadGrid();
        }
        catch (Exception ex)
        {
            Info("تعذر التعديل:\n" + ex.Message);
        }
    }

    // ----- حذف -----
    void DeleteInstructor()
    {
        int id = SelectedId();
        if (id < 0)
        {
            Info("اختار تدريسي من الجدول أولاً.");
            return;
        }

        string name = dgv.CurrentRow!.Cells["الاسم الكامل"].Value?.ToString() ?? "";
        var answer = MessageBox.Show(this,
            "تريد تحذف التدريسي «" + name + "»؟",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

        if (answer != DialogResult.Yes) return;

        try
        {
            Db.Execute(
                "DELETE FROM Instructors WHERE InstructorID = @id",
                new SqlParameter("@id", id));

            Info("تم الحذف.");
            ClearFields();
            LoadGrid();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            // FOREIGN KEY: التدريسي مرتبط بمواد في جدول Courses
            Info("لا يمكن حذف هذا التدريسي لأنه يدرّس مواد.\nغيّر تدريسي هذي المواد أولاً، وبعدين احذفه.");
        }
        catch (Exception ex)
        {
            Info("تعذر الحذف:\n" + ex.Message);
        }
    }

    // الشهادة اختيارية: إذا فارغة نخزن NULL
    object DegreeOrNull() =>
        string.IsNullOrWhiteSpace(txtDegree.Text) ? DBNull.Value : txtDegree.Text.Trim();
}