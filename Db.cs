// كلاس الاتصال بالقاعدة

using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace System_Management_CS;

public static class Db
{
    // غيّر اسم السيرفر (Server) حسب اللي يطلع عندك بنافذة الاتصال بـ SSMS
    // أمثلة: .\SQLEXPRESS    localhost    DESKTOP-ABC\SQLEXPRESS    (localdb)\MSSQLLocalDB
    static string connStr =
      @"Server=localhost\SQLEXPRESS01;Database=CSDepartmentDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // لأوامر SELECT: ترجع جدول
    public static DataTable Query(string sql, params SqlParameter[] p)
    {
        using var conn = new SqlConnection(connStr);
        using var da = new SqlDataAdapter(sql, conn);
        da.SelectCommand.Parameters.AddRange(p);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    // لأوامر INSERT / UPDATE / DELETE: ترجع عدد الصفوف المتأثرة
    public static int Execute(string sql, params SqlParameter[] p)
    {
        using var conn = new SqlConnection(connStr);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(p);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    // لقيمة وحدة، مثل SELECT COUNT(*)
    public static object? Scalar(string sql, params SqlParameter[] p)
    {
        using var conn = new SqlConnection(connStr);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(p);
        conn.Open();
        return cmd.ExecuteScalar();
    }

    // يفحص الاتصال: ترجع null إذا تمام، أو نص الخطأ
    public static string? TestConnection()
    {
        try
        {
            using var conn = new SqlConnection(connStr);
            conn.Open();
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}