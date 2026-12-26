// فورم إضافة / تعديل طالب - بدون حقل الإيميل
// الاستخدام: امسح كل محتوى FrmAddStudent.cs والصق هذا الكود مكانه.

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public class FrmAddStudent : Form
{
    // إذا فارغ = إضافة طالب جديد، إذا فيه رقم = تعديل ذلك الطالب
    readonly string? editUni;

    TextBox txtUniNumber = new TextBox();
    TextBox txtFullName = new TextBox();
    ComboBox cmbLevel = new ComboBox();
    ComboBox cmbStatus = new ComboBox();
    Button btnSave = new Button();
    Button btnCancel = new Button();

    public FrmAddStudent(string? uniNumber = null)
    {
        editUni = uniNumber;

        // إعدادات الفورم
        Text = editUni == null ? "إضافة طالب جديد" : "تعديل بيانات الطالب";
        ClientSize = new Size(400, 240);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        RightToLeft = RightToLeft.Yes;
        Font = new Font("Segoe UI", 10);

        // الحقول
        AddRow("الرقم الجامعي:", txtUniNumber, 20);
        AddRow("الاسم الكامل:", txtFullName, 60);

        cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLevel.Items.AddRange(new object[] { "الأولى", "الثانية", "الثالثة", "الرابعة" });
        cmbLevel.SelectedIndex = 0;
        AddRow("المرحلة:", cmbLevel, 100);

        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Items.AddRange(new object[] { "مستمر", "مؤجل", "منقطع" });
        cmbStatus.SelectedIndex = 0;
        AddRow("الحالة:", cmbStatus, 140);

        // الأزرار
        btnSave.Text = editUni == null ? "إضافة" : "حفظ";
        btnSave.Location = new Point(230, 190);
        btnSave.Size = new Size(70, 34);
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "إلغاء";
        btnCancel.Location = new Point(310, 190);
        btnCancel.Size = new Size(70, 34);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        AcceptButton = btnSave;     // Enter يحفظ
        CancelButton = btnCancel;   // Esc يلغي

        // في وضع التعديل نعبي البيانات الحالية
        if (editUni != null)
            LoadStudent(editUni);
    }

    // يضيف عنوان + حقل في سطر واحد
    void AddRow(string label, Control input, int y)
    {
        var lbl = new Label
        {
            Text = label,
            Location = new Point(280, y + 4),
            AutoSize = true,
        };
        input.Location = new Point(20, y);
        input.Size = new Size(250, 26);

        Controls.Add(lbl);
        Controls.Add(input);
    }

    // جلب بيانات الطالب من القاعدة وعرضها بالحقول
    void LoadStudent(string uni)
    {
        var dt = Db.Query(
            "SELECT UniNumber, FullName, [Level], Status FROM Students WHERE UniNumber = @u",
            new SqlParameter("@u", uni));

        if (dt.Rows.Count == 0) return;
        DataRow r = dt.Rows[0];

        txtUniNumber.Text = r["UniNumber"].ToString();
        txtUniNumber.ReadOnly = true;     // الرقم الجامعي ما ينعدل (هو المفتاح)
        txtFullName.Text = r["FullName"].ToString();
        cmbLevel.SelectedIndex = Convert.ToInt32(r["Level"]) - 1;
        cmbStatus.Text = r["Status"].ToString();
    }

    void btnSave_Click(object? sender, EventArgs e)
    {
        // 1) التحقق من الحقول
        if (txtUniNumber.Text.Trim() == "" || txtFullName.Text.Trim() == "")
        {
            MessageBox.Show("الرقم الجامعي والاسم لازم يكونون مكتوبين.", "تنبيه");
            return;
        }

        // 2) المرحلة: القاعدة تخزنها رقم من 1 إلى 4
        int level = cmbLevel.SelectedIndex + 1;

        // 3) الحفظ بالقاعدة
        try
        {
            if (editUni == null)
            {
                // إضافة
                Db.Execute(
                    @"INSERT INTO Students (UniNumber, FullName, [Level], Status)
                      VALUES (@uni, @name, @level, @status)",
                    new SqlParameter("@uni", txtUniNumber.Text.Trim()),
                    new SqlParameter("@name", txtFullName.Text.Trim()),
                    new SqlParameter("@level", level),
                    new SqlParameter("@status", cmbStatus.Text));

                MessageBox.Show("تمت إضافة الطالب بنجاح.", "تم");
            }
            else
            {
                // تعديل
                Db.Execute(
                    @"UPDATE Students
                      SET FullName = @name, [Level] = @level, Status = @status
                      WHERE UniNumber = @uni",
                    new SqlParameter("@uni", editUni),
                    new SqlParameter("@name", txtFullName.Text.Trim()),
                    new SqlParameter("@level", level),
                    new SqlParameter("@status", cmbStatus.Text));

                MessageBox.Show("تم حفظ التعديل.", "تم");
            }

            DialogResult = DialogResult.OK;   // الرئيسية تحدّث الجدول
            Close();
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            MessageBox.Show("الرقم الجامعي مسجل مسبقاً.", "خطأ");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            MessageBox.Show("قيمة غير مسموحة:\n" + ex.Message, "خطأ");
        }
        catch (Exception ex)
        {
            MessageBox.Show("تعذر الحفظ:\n" + ex.Message, "خطأ");
        }
    }
}