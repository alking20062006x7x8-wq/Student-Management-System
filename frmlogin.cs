// فورم تسجيل الدخول - بدون سحب وإفلات، كل شي ينبني بالكود
// الاستخدام: Add > Class باسم FrmLogin.cs، امسح محتواه والصق هذا الكود مكانه.

using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public class FrmLogin : Form
{
    TextBox txtUser = new TextBox();
    TextBox txtPass = new TextBox();
    Button btnLogin = new Button();
    Button btnCancel = new Button();
    Label lblMsg = new Label();

    int failedAttempts = 0;
    const int MaxAttempts = 3;

    public FrmLogin()
    {
        Text = "تسجيل الدخول";
        ClientSize = new Size(400, 280);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        RightToLeft = RightToLeft.Yes;
        Font = new Font("Segoe UI", 10);

        // ----- العنوان -----
        var title = new Label();
        title.Text = "نظام إدارة قسم علوم الحاسوب";
        title.Location = new Point(0, 20);
        title.Size = new Size(400, 40);
        title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(31, 45, 61);
        title.TextAlign = ContentAlignment.MiddleCenter;
        Controls.Add(title);

        // ----- اسم المستخدم -----
        txtUser.Location = new Point(20, 90);
        txtUser.Size = new Size(260, 26);
        AddLabel("اسم المستخدم:", 290, 94);

        // ----- كلمة المرور -----
        txtPass.Location = new Point(20, 130);
        txtPass.Size = new Size(260, 26);
        txtPass.UseSystemPasswordChar = true;
        AddLabel("كلمة المرور:", 290, 134);

        // ----- رسالة الخطأ -----
        lblMsg.Location = new Point(20, 170);
        lblMsg.Size = new Size(360, 24);
        lblMsg.ForeColor = Color.FromArgb(198, 47, 47);
        lblMsg.TextAlign = ContentAlignment.MiddleCenter;
        Controls.Add(lblMsg);

        // ----- الأزرار -----
        btnLogin.Text = "دخول";
        btnLogin.Location = new Point(200, 210);
        btnLogin.Size = new Size(80, 34);
        btnLogin.Click += (s, e) => TryLogin();

        btnCancel.Text = "خروج";
        btnCancel.Location = new Point(290, 210);
        btnCancel.Size = new Size(80, 34);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(txtUser);
        Controls.Add(txtPass);
        Controls.Add(btnLogin);
        Controls.Add(btnCancel);

        AcceptButton = btnLogin;   // Enter يدخل
        CancelButton = btnCancel;  // Esc يخرج

        txtUser.Focus();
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

    void TryLogin()
    {
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text;

        if (user == "" || pass == "")
        {
            lblMsg.Text = "اكتب اسم المستخدم وكلمة المرور.";
            return;
        }

        try
        {
            // المقارنة تصير داخل SQL Server: نقارن البصمة (HASHBYTES) مو كلمة المرور نفسها
            object? result = Db.Scalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @u AND PasswordHash = HASHBYTES('SHA2_256', @p)",
                new SqlParameter("@u", user),
                new SqlParameter("@p", pass));

            if (Convert.ToInt32(result) > 0)
            {
                DialogResult = DialogResult.OK;   // ينفتح البرنامج الرئيسي
                Close();
                return;
            }

            failedAttempts++;
            txtPass.Clear();
            txtPass.Focus();

            if (failedAttempts >= MaxAttempts)
            {
                MessageBox.Show(this, "تجاوزت عدد المحاولات المسموحة.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            lblMsg.Text = "اسم المستخدم أو كلمة المرور غلط. (محاولة " + failedAttempts + " من " + MaxAttempts + ")";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "تعذر الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}