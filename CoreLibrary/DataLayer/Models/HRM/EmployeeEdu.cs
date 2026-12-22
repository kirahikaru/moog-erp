using Dapper.Contrib.Extensions;
namespace DataLayer.Models.HRM;


[Table("EmployeeEdu"), DisplayName("Employee Education")]
public class EmployeeEdu : AuditObject
{
	[Computed, ReadOnly(true), Write(false)]
	public new static string MsSqlTableName => typeof(EmployeeEdu).Name;

	[Computed, ReadOnly(true), Write(false)]
	public new static string PgTableName => $"employee_edu";

	[Computed, Write(false), ReadOnly(true)]
	public static string MsSqlTable => DatabaseObj.GetTable(SchemaName, MsSqlTableName, DatabaseTypes.MSSQL);

	[Computed, Write(false), ReadOnly(true)]
	public static string PgTable => DatabaseObj.GetTable(SchemaName, PgTableName, DatabaseTypes.POSTGRESQL);

	[Computed, Write(false), ReadOnly(true)]
	public static DatabaseObj DatabaseObject => new(SchemaName, MsSqlTableName, PgTableName);

	#region *** DATABASE FIELDS ***
	public int? EmployeeId { get; set; }
    public string? EduQualCode { get; set; }
    public int? EduFoSId { get; set; }
	public string? EduFoSCode { get; set; }
	public DateTime? MonthFrom { get; set; }
    public DateTime? MonthTo { get; set; }
    public bool IsVerfied { get; set; }
    #endregion

    #region *** LINKED OBJECTS ***
    #endregion

    #region *** DYNAMIC PROPERTIES ***
    #endregion
}