// الواجهة الرئيسية - صفحتين: الرئيسية (الأعداد فقط) والطلاب (الجدول والأزرار)
// الاستخدام: امسح كل محتوى Form1.cs والصق هذا الكود مكانه.
// لا تلمس Form1.Designer.cs.
// يحتاج كلاس Db.cs وفورم FrmAddStudent.cs.

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public partial class FormMain : Form
{
    // الألوان
    Color darkBlue = Color.FromArgb(31, 45, 61);
    Color headerBlue = Color.FromArgb(20, 50, 92);
    Color mainBlue = Color.FromArgb(47, 111, 237);
    Color pageColor = Color.FromArgb(243, 246, 251);

    // الصفحات
    Panel content = new Panel();
    Panel homePage = new Panel();       // الرئيسية: الأعداد فقط
    Panel studentsPage = new Panel();   // الطلاب: البحث والجدول والأزرار

    // عناصر نحتاجها بأكثر من دالة
    DataTable students = new DataTable();
    DataGridView dgv = new DataGridView();
    TextBox txtSearch = new TextBox();
    ComboBox cmbStatus = new ComboBox();
    Label lblStudents = new Label();
    Label lblCourses = new Label();
    Label lblInstructors = new Label();
    Label lblCount = new Label();

    public FormMain()
    {
        InitializeComponent();

        Text = "نظام إدارة قسم علوم الحاسوب";
        Size = new Size(1100, 700);
        MinimumSize = new Size(950, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = pageColor;
        RightToLeft = RightToLeft.Yes;
        Font = new Font("Segoe UI", 10);

        // الصفحتين داخل المحتوى (واحدة تظهر بس بالوقت)
        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(15);
        homePage.Dock = DockStyle.Fill;
        studentsPage.Dock = DockStyle.Fill;
        content.Controls.Add(studentsPage);
        content.Controls.Add(homePage);

        BuildHomePage();
        BuildStudentsPage();

        // الترتيب: المحتوى أول، بعده الهيدر، وآخر شي القائمة الجانبية
        Controls.Add(content);
        BuildHeader();
        BuildSidebar();

        // تحميل البيانات من القاعدة
        string? error = Db.TestConnection();
        if (error == null)
        {
            LoadStudents();
            LoadCounts();
        }
        else
        {
            Info("تعذر الاتصال بقاعدة البيانات:\n" + error);
        }

        ShowHome();
    }

    void Info(string text)
    {
        MessageBox.Show(text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
    }

    // =====================================================================
    //  التنقل بين الصفحات
    // =====================================================================
    void ShowHome()
    {
        homePage.Visible = true;
        studentsPage.Visible = false;
        LoadCounts();
    }

    void ShowStudents()
    {
        homePage.Visible = false;
        studentsPage.Visible = true;
        LoadStudents();
    }

    // =====================================================================
    //  القائمة الجانبية
    // =====================================================================
    void BuildSidebar()
    {
        var side = new Panel();
        side.Dock = DockStyle.Left;
        side.Width = 200;
        side.BackColor = darkBlue;

        string[] names = { "الرئيسية", "الطلاب", "المواد", "التدريسيين", "الدرجات" };
        string[] keys = { "home", "students", "courses", "instructors", "grades" };

        // نضيف بالعكس حتى يطلع الترتيب صحيح من فوق لتحت
        for (int i = names.Length - 1; i >= 0; i--)
        {
            string key = keys[i];

            var b = new Button();
            b.Text = names[i];
            b.Dock = DockStyle.Top;
            b.Height = 48;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 73, 94);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 11);
            b.Cursor = Cursors.Hand;
            b.BackColor = (i == 0) ? mainBlue : darkBlue;
            b.Click += (s, e) => Navigate(key);

            side.Controls.Add(b);
        }

        var brand = new Label();
        brand.Text = "نظام إدارة القسم";
        brand.Dock = DockStyle.Top;
        brand.Height = 70;
        brand.ForeColor = Color.White;
        brand.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        brand.TextAlign = ContentAlignment.MiddleCenter;
        side.Controls.Add(brand);

        Controls.Add(side);
    }

    void Navigate(string key)
    {
        switch (key)
        {
            case "home":
                ShowHome();
                break;

            case "students":
                ShowStudents();
                break;

            case "grades":
                using (var frm = new FrmGrades())
                {
                    frm.ShowDialog(this);
                }
                LoadCounts();
                break;

            case "instructors":
                using (var frm = new FrmInstructors())
                {
                    frm.ShowDialog(this);
                }
                LoadCounts();
                break;

            // هذي الشاشة لسه ما انبنت
            case "courses":
                using (var frm = new FrmCourses())
                {
                    frm.ShowDialog(this);
                }
                LoadCounts();
                break;
        }
    }

    // =====================================================================
    //  الهيدر
    // =====================================================================
    void BuildHeader()
    {
        var header = new Panel();
        header.Dock = DockStyle.Top;
        header.Height = 80;
        header.BackColor = headerBlue;
        header.Padding = new Padding(20, 0, 20, 0);

        var title = new Label();
        title.Text = "قسم علوم الحاسوب";
        title.Dock = DockStyle.Right;
        title.Width = 400;
        title.ForeColor = Color.White;
        title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        title.TextAlign = ContentAlignment.MiddleLeft;

        var date = new Label();
        date.Text = "التاريخ: " + DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        date.Dock = DockStyle.Left;
        date.Width = 250;
        date.ForeColor = Color.White;
        date.TextAlign = ContentAlignment.MiddleRight;

        header.Controls.Add(title);
        header.Controls.Add(date);
        Controls.Add(header);
    }

    // =====================================================================
    //  الصفحة الرئيسية: الأعداد فقط
    // =====================================================================
    void BuildHomePage()
    {
        // الترحيب في النص (يملأ المساحة الباقية)
        var welcome = new Label();
        welcome.Text = "اهلا بكم في نظام إدارة القسم";
        welcome.Dock = DockStyle.Fill;
        welcome.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        welcome.ForeColor = darkBlue;
        welcome.TextAlign = ContentAlignment.MiddleCenter;
      
        // اسم المطور أسفل الشاشة
        var developer = new Label();
        developer.Text = "Devloped By : ossama Alfragi";
        developer.Dock = DockStyle.Bottom;
        developer.Height = 40;
        developer.Font = new Font("Segoe UI", 11);
        developer.ForeColor = Color.FromArgb(107, 122, 144);
        developer.TextAlign = ContentAlignment.MiddleCenter;


        // الأعداد فوق
        var row = new FlowLayoutPanel();
        row.Dock = DockStyle.Top;
        row.Height = 110;
        row.Padding = new Padding(0, 10, 0, 0);

        row.Controls.Add(MakeCard(lblStudents, "عدد الطلاب", Color.FromArgb(234, 242, 255)));
        row.Controls.Add(MakeCard(lblCourses, "عدد المواد", Color.FromArgb(233, 248, 239)));
        row.Controls.Add(MakeCard(lblInstructors, "عدد التدريسيين", Color.FromArgb(253, 236, 236)));

        // ترتيب الإضافة مهم في Dock: آخر عنصر ينضاف ياخذ مكانه أول
        homePage.Controls.Add(welcome);
        homePage.Controls.Add(developer);
        homePage.Controls.Add(row);
    }

    Panel MakeCard(Label number, string caption, Color back)
    {
        var card = new Panel();
        card.Size = new Size(220, 90);
        card.BackColor = back;
        card.Margin = new Padding(6, 0, 6, 10);

        number.AutoSize = false;
        number.Dock = DockStyle.Top;
        number.Height = 50;
        number.TextAlign = ContentAlignment.MiddleCenter;
        number.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        number.Text = "0";

        var cap = new Label();
        cap.Text = caption;
        cap.Dock = DockStyle.Fill;
        cap.TextAlign = ContentAlignment.TopCenter;

        card.Controls.Add(cap);
        card.Controls.Add(number);
        return card;
    }

    // الأعداد من القاعدة
    void LoadCounts()
    {
        try
        {
            lblStudents.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM Students"));
            lblCourses.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM Courses"));
            lblInstructors.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM Instructors"));
        }
        catch (Exception ex)
        {
            Info("تعذر قراءة الأعداد من القاعدة:\n" + ex.Message);
        }
    }

    // =====================================================================
    //  صفحة الطلاب: البحث + الجدول + الأزرار
    // =====================================================================
    void BuildStudentsPage()
    {
        BuildGrid();
        BuildCountAndButtons();
        BuildSearchBar();
    }

    void BuildSearchBar()
    {
        var bar = new Panel();
        bar.Dock = DockStyle.Top;
        bar.Height = 45;
        bar.Padding = new Padding(0, 8, 0, 0);

        var lbl = new Label();
        lbl.Text = "بحث بالاسم:";
        lbl.Dock = DockStyle.Right;
        lbl.Width = 100;
        lbl.TextAlign = ContentAlignment.TopLeft;

        txtSearch.Dock = DockStyle.Fill;
        txtSearch.BorderStyle = BorderStyle.FixedSingle;

        cmbStatus.Dock = DockStyle.Left;
        cmbStatus.Width = 150;
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Items.AddRange(new object[] { "كل الحالات", "مستمر", "مؤجل", "منقطع" });
        cmbStatus.SelectedIndex = 0;

        txtSearch.TextChanged += (s, e) => ApplyFilter();
        cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();

        bar.Controls.Add(txtSearch);
        bar.Controls.Add(lbl);
        bar.Controls.Add(cmbStatus);
        studentsPage.Controls.Add(bar);
    }

    void ApplyFilter()
    {
        string q = txtSearch.Text.Trim()
            .Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");

        var parts = new List<string>();
        if (q != "")
            parts.Add("FullName LIKE '%" + q + "%'");
        if (cmbStatus.SelectedIndex > 0)
            parts.Add("Status = '" + cmbStatus.Text + "'");

        students.DefaultView.RowFilter = string.Join(" AND ", parts);
        lblCount.Text = "عدد النتائج: " + students.DefaultView.Count;
    }

    void BuildGrid()
    {
        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.RowHeadersVisible = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.RowTemplate.Height = 34;

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 38;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 237, 247);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = darkBlue;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 228, 252);
        dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

        // تلوين عمود الحالة
        dgv.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.CellStyle == null) return;
            if (dgv.Columns[e.ColumnIndex].Name != "Status") return;

            string value = Convert.ToString(e.Value) ?? "";
            if (value == "مستمر") e.CellStyle.ForeColor = Color.FromArgb(30, 142, 90);
            else if (value == "مؤجل") e.CellStyle.ForeColor = Color.FromArgb(199, 125, 0);
            else if (value == "منقطع") e.CellStyle.ForeColor = Color.FromArgb(198, 47, 47);
        };

        studentsPage.Controls.Add(dgv);
    }

    void BuildCountAndButtons()
    {
        lblCount.Dock = DockStyle.Bottom;
        lblCount.Height = 30;
        lblCount.TextAlign = ContentAlignment.MiddleRight;
        lblCount.ForeColor = Color.Gray;
        studentsPage.Controls.Add(lblCount);

        var bar = new FlowLayoutPanel();
        bar.Dock = DockStyle.Bottom;
        bar.Height = 50;
        bar.Padding = new Padding(0, 8, 0, 0);

        var btnAdd = MakeButton("إضافة", Color.FromArgb(31, 169, 113));
        var btnEdit = MakeButton("تعديل", mainBlue);
        var btnDelete = MakeButton("حذف", Color.FromArgb(214, 69, 69));

        btnAdd.Click += (s, e) => AddStudent();
        btnEdit.Click += (s, e) => EditStudent();
        btnDelete.Click += (s, e) => DeleteStudent();

        bar.Controls.Add(btnAdd);
        bar.Controls.Add(btnEdit);
        bar.Controls.Add(btnDelete);
        studentsPage.Controls.Add(bar);
    }

    Button MakeButton(string text, Color back)
    {
        var b = new Button();
        b.Text = text;
        b.Width = 110;
        b.Height = 36;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = back;
        b.ForeColor = Color.White;
        b.Cursor = Cursors.Hand;
        return b;
    }

    // الرقم الجامعي للطالب المحدد بالجدول (أو null إذا ما في اختيار)
    string? SelectedUniNumber()
    {
        if (dgv.CurrentRow == null) return null;
        return dgv.CurrentRow.Cells[0].Value?.ToString();
    }

    // ----- إضافة -----
    void AddStudent()
    {
        using var frm = new FrmAddStudent();
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            LoadStudents();
            LoadCounts();
        }
    }

    // ----- تعديل -----
    void EditStudent()
    {
        string? uni = SelectedUniNumber();
        if (uni == null)
        {
            Info("اختار طالب من الجدول أولاً.");
            return;
        }

        using var frm = new FrmAddStudent(uni);
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            LoadStudents();
            LoadCounts();
        }
    }

    // ----- حذف -----
    void DeleteStudent()
    {
        string? uni = SelectedUniNumber();
        if (uni == null)
        {
            Info("اختار طالب من الجدول أولاً.");
            return;
        }

        string name = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";
        var answer = MessageBox.Show(
            this,
            "تريد تحذف الطالب «" + name + "»؟\nراح تنحذف معه كل درجاته المسجلة.",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

        if (answer != DialogResult.Yes) return;

        try
        {
            // نحذف التسجيلات أول، لأن الطالب مرتبط بها (FOREIGN KEY)
            Db.Execute(
                @"DELETE FROM Enrollments
                  WHERE StudentID = (SELECT StudentID FROM Students WHERE UniNumber = @u);
                  DELETE FROM Students WHERE UniNumber = @u;",
                new SqlParameter("@u", uni));

            LoadStudents();
            LoadCounts();
        }
        catch (Exception ex)
        {
            Info("تعذر الحذف:\n" + ex.Message);
        }
    }

    // =====================================================================
    //  تحميل الطلاب من القاعدة
    // =====================================================================
    void LoadStudents()
    {
        try
        {
            students = Db.Query(@"
                SELECT s.UniNumber, s.FullName,
                       CASE s.[Level] WHEN 1 THEN N'الأولى' WHEN 2 THEN N'الثانية'
                                      WHEN 3 THEN N'الثالثة' ELSE N'الرابعة' END AS [Level],
                       s.Status
                FROM Students s
                ORDER BY s.StudentID");

            dgv.DataSource = students;
            dgv.Columns[0].HeaderText = "الرقم الجامعي";
            dgv.Columns[1].HeaderText = "الاسم الكامل";
            dgv.Columns[2].HeaderText = "المرحلة";
            dgv.Columns[3].HeaderText = "الحالة";

            ApplyFilter();
        }
        catch (Exception ex)
        {
            Info("تعذر قراءة الطلاب من القاعدة:\n" + ex.Message);
        }
    }
}