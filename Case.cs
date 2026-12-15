using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace court200.Models
{
    [Table("cases")]
    public class Case
    {
        [Key]
        public int case_id { get; set; }

        [Display(Name = "Номер дела")]
        public string? case_number { get; set; }

        [Display(Name = "Дата поступления")]
        [DataType(DataType.Date)]
        public DateTime filing_date { get; set; }

        [Display(Name = "Код подсудности")]
        public int jur_id { get; set; }

        [Display(Name = "Код участка")]
        public int district_id { get; set; }

        [Display(Name = "Код статуса")]
        public int status_id { get; set; }

        [ForeignKey("jur_id")]
        public virtual Jurisdiction? Jurisdiction { get; set; }

        [ForeignKey("district_id")]
        public virtual JudicialDistrict? JudicialDistrict { get; set; }

        [ForeignKey("status_id")]
        public virtual CaseStatus? CaseStatus { get; set; }
    }

    [Table("jurisdiction")]
    public class Jurisdiction
    {
        [Key]
        public int jur_id { get; set; }
        public string? name { get; set; }
    }

    [Table("judicial_district")]
    public class JudicialDistrict
    {
        [Key]
        public int district_id { get; set; }
        public int district_number { get; set; }
    }

    [Table("case_status")]
    public class CaseStatus
    {
        [Key]
        public int status_id { get; set; }
        public string? status_name { get; set; }
    }
}