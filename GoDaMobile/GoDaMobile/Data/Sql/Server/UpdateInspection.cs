using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class UpdateInspection
    {
        public static bool UpdateInspectionSave(this ISqlServerConnection connection, EditPageViewModel model, EditPageItemViewModel item)
        {
            var sql = new SqlBuilder();
            sql.Append("UPDATE T検品データ ");
            sql.Append("SET 検品数=" + item.InspectionQty.ToString() + " ");
            sql.Append("WHERE 連番=" + item.InspectionId + ";");

            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
    }
}
