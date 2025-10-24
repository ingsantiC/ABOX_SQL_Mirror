namespace CommonSetup.Helpers
{
    using System;
    using System.Data.SqlClient;

    public static class DataBaseHelper
    {
        /// <summary>
        /// Ejecuta un script sql en la cadena de conexión indicada
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqlConnection"></param>
        /// <returns>Cadena vacía si no se ha producido ningún error. Mensaje de error en caso contrario</returns>
        public static string ExecuteScript(string sql, SqlConnection sqlConnection)
        {
            // “GO” statement is not a native T-SQL statement but rather used by SQL Server Management Studio to terminate the batches it is sending to the server
            // http://smehrozalam.wordpress.com/2009/05/12/c-executing-batch-t-sql-scripts-with-go-statements/

            var commandTexts = sql.Split(new[] { "\r\nGO\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string commandText in commandTexts)
            {
                using (var sqlCommnad = new SqlCommand(commandText, sqlConnection))
                {
                    try
                    {
                        sqlCommnad.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Logger.Write(string.Format("Error al ejecutar {0}:\n\n{1}", commandText, ex.Message));

                        return ex.Message;
                    }
                }
            }

            return string.Empty;
        }
    }
}
