using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace SQLSuger应用.Models
{
    [SugarTable("Student")] //指定表名
    public class Student
    {
        //IsPrimaryKey 主键   IsIdentity 自增
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
    }
}
