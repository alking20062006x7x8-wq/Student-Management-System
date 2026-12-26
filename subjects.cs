// فورم المواد - بدون سحب وإفلات، كل شي ينبني بالكود
// الاستخدام: Add > Class باسم FrmCourses.cs، امسح محتواه والصق هذا الكود مكانه.

using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public class FrmCourses : Form
{
    TextBox txtName = new TextBox();
    ComboBox cmbCredits = new ComboBox();
    ComboBox cmbInstructor = new ComboBox();
    Button btnAdd = new Button();
    Button btnEdit = new Button();
    Button btnDelete = new Button();
    Button btnClear = new Button();
    Button btnClose = new Button();
    DataGridView dgv = new DataGridView();

    public FrmCourses()
    {
        Text = "إدارة المواد";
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
        AddLabel("اسم المادة:", 410, 24);

        cmbCredits.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCredits.Items.AddRange(new object[] { 1, 2, 3, 4, 5, 6 });
        cmbCredits.SelectedIndex = 2;
        cmbCredits.Location = new Point(20, 60);
        cmbCredits.Size = new Size(120, 26);
        AddLabel("الساعات (1 - 6):", 160, 64);

        cmbInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbInstructor.Location = new Point(20, 100);
        cmbInstructor.Size = new Size(380, 26);
        AddLabel("التدريسي:", 410, 104);

        // ----- الأزرار -----
        btnAdd.Text = "إضافة";
        btnAdd.Location = new Point(20, 140);
        btnAdd.Size = new Size(90, 34);
        btnAdd.Click += (s, e) => AddCourse();

        btnEdit.Text = "تعديل";
        btnEdit.Location = new Point(120, 140);
        btnEdit.Size = new Size(90, 34);
        btnEdit.Click += (s, e) => EditCourse();

        btnDelete.Text = "حذف";
        btnDelete.Location = new Point(220, 140);
        btnDelete.Size = new Size(90, 34);
        btnDelete.Click += (s, e) => DeleteCourse();

        btnClear.Text = "مسح الحقول";
        btnClear.Location = new Point(320, 140);
        btnClear.Size = new Size(100, 34);
        btnClear.Click += (s, e) => ClearFields();

        // ----- الجدول -----
        dgv.Location = new Point(20, 190);
        dgv.Size = new Size(580, 270);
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
        Controls.Add(cmbCredits);
        Controls.Add(cmbInstructor);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(btnClear);
        Controls.Add(dgv);
        Controls.Add(btnClose);

        CancelButton = btnClose;

        LoadInstructors();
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

    // رقم المادة المحددة أو -1
    int SelectedId()
    {
        if (dgv.CurrentRow == null) return -1;
        return Convert.ToInt32(dgv.CurrentRow.Cells["CourseID"].Value, CultureInfo.InvariantCulture);
    }

    // رقم التدريسي المختار في القائمة أو -1
    int SelectedInstructorId()
    {
        if (cmbInstructor.SelectedValue == null) return -1;
        return Convert.ToInt32(cmbInstructor.SelectedValue, CultureInfo.InvariantCulture);
    }

    // ----- تعبئة قائمة التدريسيين -----
    void LoadInstructors()
    {
        DataTable dt = Db.Query("SELECT InstructorID, FullName FROM Instructors ORDER BY FullName");
        cmbInstructor.DataSource = dt;
        cmbInstructor.DisplayMember = "FullName";
        cmbInstructor.ValueMember = "InstructorID";
    }

    // ----- تحميل الجدول -----
    void LoadGrid()
    {
        try
        {
            DataTable dt = Db.Query(
                @"SELECT c.CourseID, c.CourseName AS [اسم المادة], c.Credits AS [الساعات],
                         i.FullName AS [التدريسي], c.InstructorID
                  FROM Courses c
                  JOIN Instructors i ON i.InstructorID = c.InstructorID
                  ORDER BY c.CourseName");
            dgv.DataSource = dt;
            dgv.Columns["CourseID"].Visible = false;
            dgv.Columns["InstructorID"].Visible = false;
        }
        catch (Exception ex)
        {
            Info("تعذر قراءة المواد:\n" + ex.Message);
        }
    }

    // لما تختار صف، تنعبي الحقول ببياناته
    void FillFieldsFromSelection()
    {
        if (dgv.CurrentRow == null) return;

        txtName.Text = dgv.CurrentRow.Cells["اسم المادة"].Value?.ToString() ?? "";
        cmbCredits.SelectedItem = Convert.ToInt32(dgv.CurrentRow.Cells["الساعات"].Value, CultureInfo.InvariantCulture);
        cmbInstructor.SelectedValue = Convert.ToInt32(dgv.CurrentRow.Cells["InstructorID"].Value, CultureInfo.InvariantCulture);
    }

    void ClearFields()
    {
        txtName.Clear();
        cmbCredits.SelectedIndex = 2;
        if (cmbInstructor.Items.Count > 0) cmbInstructor.SelectedIndex = 0;
        dgv.ClearSelection();
        txtName.Focus();
    }

    // يتحقق من الحقول قبل الحفظ
    bool ValidInput()
    {
        if (txtName.Text.Trim() == "")
        {
            Info("اسم المادة لازم يكون مكتوب.");
            return false;
        }
        if (SelectedInstructorId() < 0)
        {
            Info("اختار التدريسي أولاً.");
            return false;
        }
        return true;
    }

    // ----- إضافة -----
    void AddCourse()
    {
        if (!ValidInput()) return;

        try
        {
            Db.Execute(
                "INSERT INTO Courses (CourseName, Credits, InstructorID) VALUES (@n, @c, @i)",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@c", Convert.ToInt32(cmbCredits.SelectedItem, CultureInfo.InvariantCulture)),
                new SqlParameter("@i", SelectedInstructorId()));

            Info("تمت إضافة المادة.");
            ClearFields();
            LoadGrid();
        }
        catch (Exception ex)
        {
            Info("تعذر الإضافة:\n" + ex.Message);
        }
    }

    // ----- تعديل -----
    void EditCourse()
    {
        int id = SelectedId();
        if (id < 0)
        {
            Info("اختار مادة من الجدول أولاً.");
            return;
        }
        if (!ValidInput()) return;

        try
        {
            Db.Execute(
                "UPDATE Courses SET CourseName = @n, Credits = @c, InstructorID = @i WHERE CourseID = @id",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@c", Convert.ToInt32(cmbCredits.SelectedItem, CultureInfo.InvariantCulture)),
                new SqlParameter("@i", SelectedInstructorId()),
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
    void DeleteCourse()
    {
        int id = SelectedId();
        if (id < 0)
        {
            Info("اختار مادة من الجدول أولاً.");
            return;
        }

        string name = dgv.CurrentRow!.Cells["اسم المادة"].Value?.ToString() ?? "";
        var answer = MessageBox.Show(this,
            "تريد تحذف المادة «" + name + "»؟",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

        if (answer != DialogResult.Yes) return;

        try
        {
            Db.Execute(
                "DELETE FROM Courses WHERE CourseID = @id",
                new SqlParameter("@id", id));

            Info("تم الحذف.");
            ClearFields();
            LoadGrid();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            // FOREIGN KEY: المادة مسجل فيها طلاب في جدول Enrollments
            Info("لا يمكن حذف هذي المادة لأن فيها طلاب مسجلين.\nاحذف تسجيلاتها من شاشة الدرجات أولاً.");
        }
        catch (Exception ex)
        {
            Info("تعذر الحذف:\n" + ex.Message);
        }
    }
}