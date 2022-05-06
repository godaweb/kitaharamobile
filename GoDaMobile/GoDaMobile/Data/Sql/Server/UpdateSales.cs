using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class UpdateSales
    {
        public static bool UpdateSalesSave(this ISqlServerConnection connection, EditSalesPageViewModel model, EditSalesPageItemViewModel item)
        {
            var sql = new SqlBuilder();
            sql.Append("UPDATE T売上検品データ ");
            sql.Append("SET 検品数=" + item.InspectionQty.ToString() + " ");
            sql.Append("WHERE 連番=" + item.InspectionId + ";");

            return connection.ExecuteNonQuery(sql.ToString()) == 1;
        }
    }
}
