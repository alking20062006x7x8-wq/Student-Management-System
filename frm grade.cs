// فورم التسجيل والدرجات - بدون سحب وإفلات، كل شي ينبني بالكود
// الاستخدام: Add > Class باسم FrmGrades.cs، امسح محتواه والصق هذا الكود مكانه.

using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public class FrmGrades : Form
{
    ComboBox cmbStudent = new ComboBox();
    ComboBox cmbCourse = new ComboBox();
    TextBox txtGrade = new TextBox();
    Button btnRegister = new Button();
    Button btnSaveGrade = new Button();
    Button btnClose = new Button();
    Label lblAverage = new Label();
    DataGridView dgv = new DataGridView();

    public FrmGrades()
    {
        Text = "التسجيل والدرجات";
        ClientSize = new Size(560, 500);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        RightToLeft = RightToLeft.Yes;
        Font = new Font("Segoe UI", 10);

        // ----- اختيار الطالب والمادة -----
        cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStudent.Location = new Point(20, 20);
        cmbStudent.Size = new Size(380, 26);
        AddLabel("الطالب:", 410, 24);
        cmbStudent.SelectedIndexChanged += (s, e) => LoadGrid();

        cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCourse.Location = new Point(20, 60);
        cmbCourse.Size = new Size(380, 26);
        AddLabel("المادة:", 410, 64);

        // ----- تسجيل الطالب بالمادة -----
        btnRegister.Text = "تسجيل بالمادة";
        btnRegister.Location = new Point(20, 100);
        btnRegister.Size = new Size(140, 34);
        btnRegister.Click += btnRegister_Click;

        // ----- رصد الدرجة -----
        txtGrade.Location = new Point(20, 150);
        txtGrade.Size = new Size(120, 26);
        AddLabel("الدرجة (0 - 100):", 410, 154);

        btnSaveGrade.Text = "حفظ الدرجة";
        btnSaveGrade.Location = new Point(160, 146);
        btnSaveGrade.Size = new Size(140, 34);
        btnSaveGrade.Click += btnSaveGrade_Click;

        // ----- المعدل -----
        lblAverage.Location = new Point(20, 195);
        lblAverage.Size = new Size(520, 26);
        lblAverage.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblAverage.ForeColor = Color.FromArgb(31, 45, 61);
        lblAverage.TextAlign = ContentAlignment.MiddleRight;

        // ----- جدول التسجيلات -----
        dgv.Location = new Point(20, 230);
        dgv.Size = new Size(520, 210);
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.RowHeadersVisible = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;

        // ----- زر الإغلاق -----
        btnClose.Text = "إغلاق";
        btnClose.Location = new Point(470, 455);
        btnClose.Size = new Size(70, 34);
        btnClose.Click += (s, e) => Close();

        Controls.Add(cmbStudent);
        Controls.Add(cmbCourse);
        Controls.Add(btnRegister);
        Controls.Add(txtGrade);
        Controls.Add(btnSaveGrade);
        Controls.Add(lblAverage);
        Controls.Add(dgv);
        Controls.Add(btnClose);

        AcceptButton = btnRegister;
        CancelButton = btnClose;

        LoadStudents();
        LoadCourses();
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

    // الطالب المحدد (رقم StudentID) أو -1 إذا ما في اختيار
    int SelectedStudentId()
    {
        if (cmbStudent.SelectedValue == null) return -1;
        return Convert.ToInt32(cmbStudent.SelectedValue, CultureInfo.InvariantCulture);
    }

    int SelectedCourseId()
    {
        if (cmbCourse.SelectedValue == null) return -1;
        return Convert.ToInt32(cmbCourse.SelectedValue, CultureInfo.InvariantCulture);
    }

    // ----- تعبئة القوائم من القاعدة -----
    void LoadStudents()
    {
        DataTable dt = Db.Query(
            "SELECT StudentID, UniNumber + N' - ' + FullName AS Name FROM Students ORDER BY FullName");
        cmbStudent.DataSource = dt;
        cmbStudent.DisplayMember = "Name";
        cmbStudent.ValueMember = "StudentID";
    }

    void LoadCourses()
    {
        DataTable dt = Db.Query(
            "SELECT CourseID, CourseName FROM Courses ORDER BY CourseName");
        cmbCourse.DataSource = dt;
        cmbCourse.DisplayMember = "CourseName";
        cmbCourse.ValueMember = "CourseID";
    }

    // ----- عرض درجات الطالب المحدد (من الـ View) -----
    void LoadGrid()
    {
        int sid = SelectedStudentId();
        if (sid < 0)
        {
            dgv.DataSource = null;
            lblAverage.Text = "";
            return;
        }

        try
        {
            DataTable grades = Db.Query(
                @"SELECT CourseName AS [المادة], Credits AS [الساعات],
                         InstructorName AS [التدريسي], Grade AS [الدرجة]
                  FROM vw_StudentGrades
                  WHERE StudentID = @s",
                new SqlParameter("@s", sid));
            dgv.DataSource = grades;

            // المعدل من الـ View الثاني
            DataTable avg = Db.Query(
                "SELECT Average FROM vw_StudentAverage WHERE StudentID = @s",
                new SqlParameter("@s", sid));

            lblAverage.Text = avg.Rows.Count == 0
                ? "المعدل: لا توجد درجات بعد"
                : "المعدل: " + Convert.ToString(avg.Rows[0]["Average"]);
        }
        catch (Exception ex)
        {
            Info("تعذر قراءة الدرجات:\n" + ex.Message);
        }
    }

    // ----- تسجيل الطالب بالمادة -----
    void btnRegister_Click(object? sender, EventArgs e)
    {
        int sid = SelectedStudentId();
        int cid = SelectedCourseId();
        if (sid < 0 || cid < 0)
        {
            Info("اختار طالب ومادة أولاً.");
            return;
        }

        try
        {
            Db.Execute(
                "INSERT INTO Enrollments (StudentID, CourseID) VALUES (@s, @c)",
                new SqlParameter("@s", sid),
                new SqlParameter("@c", cid));

            Info("تم تسجيل الطالب بالمادة.");
            LoadGrid();
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            // تكرار المفتاح المركب (StudentID, CourseID)
            Info("الطالب مسجل بهذي المادة مسبقاً.");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            Info("تعذر التسجيل: تأكد إن الطالب والمادة موجودين.\n" + ex.Message);
        }
        catch (SqlException ex)
        {
            // رسالة الـ Trigger تجي هنا (مثلاً: طالب منقطع)
            Info(ex.Message);
        }
        catch (Exception ex)
        {
            Info("تعذر التسجيل:\n" + ex.Message);
        }
    }

    // ----- رصد الدرجة -----
    void btnSaveGrade_Click(object? sender, EventArgs e)
    {
        int sid = SelectedStudentId();
        int cid = SelectedCourseId();
        if (sid < 0 || cid < 0)
        {
            Info("اختار طالب ومادة أولاً.");
            return;
        }

        if (!decimal.TryParse(txtGrade.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal grade)
            || grade < 0 || grade > 100)
        {
            Info("الدرجة لازم تكون رقم بين 0 و 100.");
            return;
        }

        try
        {
            int rows = Db.Execute(
                "UPDATE Enrollments SET Grade = @g WHERE StudentID = @s AND CourseID = @c",
                new SqlParameter("@g", grade),
                new SqlParameter("@s", sid),
                new SqlParameter("@c", cid));

            if (rows == 0)
            {
                Info("الطالب غير مسجل بهذي المادة. سجله أولاً.");
                return;
            }

            Info("تم حفظ الدرجة.");
            txtGrade.Clear();
            LoadGrid();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            Info("الدرجة خارج المسموح (0 - 100).");
        }
        catch (Exception ex)
        {
            Info("تعذر حفظ الدرجة:\n" + ex.Message);
        }
    }
}