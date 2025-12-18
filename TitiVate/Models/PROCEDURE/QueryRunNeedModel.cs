namespace TitiVat.Models
{
    public class UpdateRequestModel
    {
        public string TableName { get; set; }
        public string SetClause { get; set; }
        public string WhereClause { get; set; }
    }
}
