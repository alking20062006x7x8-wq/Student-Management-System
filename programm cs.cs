// نقطة البداية للبرنامج: أول شي يفتح تسجيل الدخول، وإذا نجح ينفتح الرئيسية
// الاستخدام: افتح Program.cs في المشروع، امسح محتواه، والصق هذا الكود مكانه.

using System;
using System.Windows.Forms;

namespace System_Management_CS;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // 1) تسجيل الدخول
        using (var login = new FrmLogin())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;   // المستخدم خرج أو فشل الدخول
        }

        // 2) الرئيسية
        Application.Run(new FormMain());
    }
}