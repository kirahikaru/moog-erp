using Dapper.Contrib.Extensions;
using DataLayer.AuxComponents.DataAnnotations;

namespace DataLayer.Models.SysCore;

[Table("KhVillage"), DisplayName("Cambodia - Village")]
public class KhVillage : AuditObject
{
	[Computed, ReadOnly(true), Write(false)]
	public new static string MsSqlTableName => $"KhVillage";

	[Computed, ReadOnly(true), Write(false)]
	public new static string PgTableName => $"kh_village";

	[Computed, Write(false), ReadOnly(true)]
	public static string MsSqlTable => DatabaseObj.GetTable(SchemaName, MsSqlTableName, DatabaseTypes.MSSQL);

	[Computed, Write(false), ReadOnly(true)]
	public static string PgTable => DatabaseObj.GetTable(SchemaName, PgTableName, DatabaseTypes.POSTGRESQL);

	[Computed, Write(false), ReadOnly(true)]
	public static DatabaseObj DatabaseObject => new(SchemaName, MsSqlTableName, PgTableName);

	#region *** DATABASE FIELDS ***
	[MaxLength(150), StringUnicode(true)]
    public string? NameKh { get; set; }

    [MaxLength(150)]
    public string? NameEn { get; set; }

    [MaxLength(255), StringUnicode(true)]
    public string? ReferenceText { get; set; }

    public string? PostalCode { get; set; }

    [MaxLength(255), StringUnicode(true)]
    public string? Note { get; set; }

    [MaxLength(255), StringUnicode(true)]
    public string? Remark { get; set; }

    public int? KhCommuneId { get; set; }
	public string? KhCommuneCode { get; set; }
	public string? KhCommuneNameEn { get; set; }
	public string? KhCommuneNameKh { get; set; }
	public int? KhDistrictId { get; set; }
	public string? KhDistrictCode { get; set; }
	public string? KhDistrictNameEn { get; set; }
	public string? KhDistrictNameKh { get; set; }

	public int? KhProvicneId { get; set; }
	public string? KhProvincetCode { get; set; }
	public string? KhProvincetNameEn { get; set; }
	public string? KhProvincetNameKh { get; set; }
	#endregion

	#region *** LINKED OBJECTS ***
	[Computed, Write(false), ReadOnly(true)]
    public KhCommune? Commune { get; set; }
	#endregion

	#region *** DYNAMIC PROPERTIES ***
	[Computed, Write(false), ReadOnly(true)]
	public string CommuneNameEnText => Commune != null ? Commune.NameEn.NonNullValue("-") : "-";

	[Computed, Write(false), ReadOnly(true)]
	public string CommuneNameKhText => Commune != null ? Commune.NameKh.NonNullValue("-") : "-";

	[Computed, Write(false), ReadOnly(true)]
	public string DistrictNameEnText => Commune != null && Commune.District != null ? Commune.District.NameEn.NonNullValue("-") : "-";

	[Computed, Write(false), ReadOnly(true)]
	public string DistrictNameKhText => Commune != null && Commune.District != null ? Commune.District.NameKh.NonNullValue("-") : "-";

	[Computed, Write(false), ReadOnly(true)]
	public string ProvinceNameEnText => Commune != null && Commune.District != null && Commune.District.Province != null ? Commune.District.Province.NameEn.NonNullValue("-") : "-";

	[Computed, Write(false), ReadOnly(true)]
	public string ProvinceNameKhText => Commune != null && Commune.District != null && Commune.District.Province != null ? Commune.District.Province.NameKh.NonNullValue("-") : "-";
	#endregion
}