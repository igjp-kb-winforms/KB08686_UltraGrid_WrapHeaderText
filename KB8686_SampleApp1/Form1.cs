using System.Data;

namespace KB8686_SampleApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ultraGrid1.DataSource = GetData();
        }

        private DataTable GetData()
        {
            DataTable dt = new DataTable();

            // Columns
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("とても長い長い長いヘッダー", typeof(String));

            // Rows
            for (int i = 0; i < 5; i++)
            {
                dt.Rows.Add(new object[] { i, "テキスト" });
            }

            // Primary key
            dt.PrimaryKey = new DataColumn[] { dt.Columns["ID"] };

            return dt;
        }

        private void ultraGrid1_InitializeLayout(object sender, Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs e)
        {
            e.Layout.Override.WrapHeaderText = Infragistics.Win.DefaultableBoolean.True;

            e.Layout.Bands[0].Columns["とても長い長い長いヘッダー"].Width = 80;
        }
    }
}