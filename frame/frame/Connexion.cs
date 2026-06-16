using Oracle.ManagedDataAccess.Client;

namespace frame
{
    public class Connexion
    {
        public static OracleConnection GetConnection()
        {
            OracleConnection con = new OracleConnection(
                "DATA SOURCE=localhost:1521/XEPDB1;USER ID=sys;PASSWORD=oracle;DBA Privilege=SYSDBA");

            return con;
        }
    }
}