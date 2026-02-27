using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SQLSuger应用.Models;

namespace SQLSuger应用
{
    public partial class Form1 : Form
    {
        SqlSugarClient db = null;
        int page = 1;  // 当前页码
        int pageSize = 2; // 每页显示的条数
        int totalPage = 0; // 总页数
        int total = 0; //总条数
        public Form1()
        {
            InitializeComponent();
        }

      

        private void Form1_Load(object sender, EventArgs e)
        {
        
            //创建数据库对象 (用法和EF Dappper一样通过new保证线程安全)
            db = new SqlSugarClient(new ConnectionConfig()
            {
                 //数据库的连接字符串
                 ConnectionString = "server=localhost;database=SQLSugarDemo;uid=sa;pwd=SQLSERVER;",
                //数据库类型
                DbType = SqlSugar.DbType.SqlServer,
                 //释放和关闭数据库的连接 设置为true之后 会自动关闭  就不需要手动Close
                 IsAutoCloseConnection = true,
                 //提示错误可以设置语言
                 LanguageType = LanguageType.Default,
             }
             //,
            //db => {

            //    db.Aop.OnLogExecuting = (sql, pars) =>
            //    {

            //        //打印sql
            //        //获取原生SQL推荐 5.1.4.63  性能OK
            //        Console.WriteLine(UtilMethods.GetNativeSql(sql, pars));

            //        //获取无参数化SQL 对性能有影响，特别大的SQL参数多的，调试使用
            //        //Console.WriteLine(UtilMethods.GetSqlString(DbType.SqlServer,sql,pars))


            //    };

            //    //注意多租户 有几个设置几个
            //    //db.GetConnection(i).Aop
              
            //}
            );
            db.DbMaintenance.CreateDatabase();
            db.CodeFirst.InitTables(typeof(Student));
            comboBox1.SelectedIndex = 1;
            BindDataGridView();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (db.DbMaintenance.CreateDatabase())
            {
                MessageBox.Show("数据库创建成功");
            }
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            db.CodeFirst.InitTables<Student>();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            List<Student> students = new List<Student>
            {
                new Student(){Name="吴亦凡",Age=20},
                new Student(){Name="罗志祥",Age=20},
                new Student(){Name="蔡徐坤",Age=20},
                new Student(){Name="李云迪",Age=20},
            };

            //返回影响的行数
            int row = db.Insertable(students).ExecuteCommand();
            if (row>0)
            {
                //MessageBox.Show("插入成功");
                //显示
                BindDataGridView();
            }
        }

        private void BindDataGridView()
        {
            //查询数据显示
            // dataGridView1.DataSource= db.Queryable<Student>().ToList();

            //创建一个表达式  用于条件查询
            var exp = Expressionable.Create<Student>();

            //.OrIf  参数1条件成立 拼接参数2 
            exp.OrIF(!string.IsNullOrWhiteSpace(textBox1.Text.Trim()), s=>s.Name.Contains(textBox1.Text.Trim()));//.OrIf 是条件成立才会拼接OR
            exp.OrIF(int.TryParse(textBox1.Text,out int age),s=>s.Age==age);

            //一定会拼接
            //exp.Or(it => it.Name.Contains("jack"));//拼接OR
            dataGridView1.DataSource = db.Queryable<Student>().Where(exp.ToExpression()).OrderBy(t => t.Id).ToPageList(page, pageSize, ref total).ToList();


            //total 总条数

            totalPage = total % pageSize == 0 ? total / pageSize : total / pageSize + 1;
            label2.Text = $"{page}/{totalPage}";

        }

        private void button6_Click(object sender, EventArgs e)
        {
            //条件查询
            //   List<Student> list=   db.Queryable<Student>().Where(it => it.Name == "吴亦凡"&&it.Id==1).ToList();
            //  dataGridView1.DataSource = list;


            BindDataGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count!=1)
            {
                MessageBox.Show("请选中一条数据进行修改");
                return;
            }

            int id = int.Parse(dataGridView1.SelectedRows[0].Cells["Id"].Value.ToString());


            //Student stu = db.Queryable<Student>().Where(s => s.Id == id).ToList()[0];
            //Single 查询单个
            Student stu = db.Queryable<Student>().Single(s => s.Id == id);
            stu.Name = "123";
            stu.Age = 2222;
           int row = db.Updateable(stu).ExecuteCommand();
            if (row > 0)
            {
                BindDataGridView();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中一条数据进行删除");
                return;
            }

            int id = int.Parse(dataGridView1.SelectedRows[0].Cells["Id"].Value.ToString());
            Student stu = db.Queryable<Student>().Single(s => s.Id == id);
           int row = db.Deleteable(stu).ExecuteCommand();
            if (row > 0)
            {
                BindDataGridView();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Student  stu=new Student();
            stu.Name="123";
            stu.Age = 100;

            int row = db.Insertable(stu).ExecuteCommand();
            if (row > 0)
            {
                //MessageBox.Show("插入成功");
                //显示
                BindDataGridView();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (page>1)
            {
                page--;
            }
            BindDataGridView();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            page = 1;
            BindDataGridView();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (page<totalPage)
            {
                page++;
            }
            BindDataGridView();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            page = totalPage;
            BindDataGridView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
          int p=  int.Parse(comboBox1.SelectedItem.ToString());
            pageSize = p;
            page = 1;
            BindDataGridView();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox2.Text))
            {
                
            }
            page = int.Parse(textBox2.Text);
            BindDataGridView();
        }
    }
}
