using Infragistics.Win.UltraWinGrid;
using System.Data;

namespace UltraGrid_ScrollRegions
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ultraGrid1.DataSource = getTable();

            ultraGrid1.DisplayLayout.GroupByBox.Hidden = true;

            var band = ultraGrid1.DisplayLayout.Bands[0];
            band.RowLayoutStyle = RowLayoutStyle.GroupLayout;

            var grp1 = band.Groups.Add("group1", "グループ 1");
            var grp2 = band.Groups.Add("group2", "グループ 2");

            band.Columns["col1"].RowLayoutColumnInfo.OriginX = 0;
            band.Columns["col1"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col1"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col1"].RowLayoutColumnInfo.SpanY = 4;

            band.Columns["col2"].RowLayoutColumnInfo.ParentGroup = grp1;
            band.Columns["col3"].RowLayoutColumnInfo.ParentGroup = grp1;

            grp1.RowLayoutGroupInfo.OriginX = 2;
            grp1.RowLayoutGroupInfo.SpanX = 4;
            grp1.RowLayoutGroupInfo.OriginY = 0;
            grp1.RowLayoutGroupInfo.SpanY = 4;

            band.Columns["col4"].RowLayoutColumnInfo.ParentGroup = grp2;
            band.Columns["col5"].RowLayoutColumnInfo.ParentGroup = grp2;

            grp2.RowLayoutGroupInfo.OriginX = 6;
            grp2.RowLayoutGroupInfo.SpanX = 4;
            grp2.RowLayoutGroupInfo.OriginY = 0;
            grp2.RowLayoutGroupInfo.SpanY = 4;

            band.Columns["col6"].RowLayoutColumnInfo.OriginX = 10;
            band.Columns["col6"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col6"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col6"].RowLayoutColumnInfo.SpanY = 4;

            band.Columns["col7"].RowLayoutColumnInfo.OriginX = 12;
            band.Columns["col7"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col7"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col7"].RowLayoutColumnInfo.SpanY = 4;

            band.Columns["col8"].RowLayoutColumnInfo.OriginX = 14;
            band.Columns["col8"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col8"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col8"].RowLayoutColumnInfo.SpanY = 4;

            band.Columns["col9"].RowLayoutColumnInfo.OriginX = 16;
            band.Columns["col9"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col9"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col9"].RowLayoutColumnInfo.SpanY = 4;

            band.Columns["col10"].RowLayoutColumnInfo.OriginX = 17;
            band.Columns["col10"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col10"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col10"].RowLayoutColumnInfo.SpanY = 4;

            band.Columns["col11"].RowLayoutColumnInfo.OriginX = 20;
            band.Columns["col11"].RowLayoutColumnInfo.SpanX = 2;
            band.Columns["col11"].RowLayoutColumnInfo.OriginY = 0;
            band.Columns["col11"].RowLayoutColumnInfo.SpanY = 4;



            ultraGrid1.DisplayLayout.MaxColScrollRegions = 2;
            ultraGrid1.DisplayLayout.ColScrollRegions[0].Split();
            ultraGrid1.DisplayLayout.ColScrollRegions[0].Width = 315;
            ultraGrid1.DisplayLayout.ColScrollRegions[0].Scrollbar = Scrollbar.Hide;
            ultraGrid1.DisplayLayout.ColScrollRegions[0].SizingMode = SizingMode.Fixed;
            ultraGrid1.DisplayLayout.ColScrollRegions[1].ScrollGroupIntoView(ultraGrid1.DisplayLayout.Bands[0].Groups[1], true);
        }

        private DataTable getTable()
        {
            var table = new DataTable();

            table.Columns.Add("col1", typeof(string));
            table.Columns.Add("col2", typeof(string));
            table.Columns.Add("col3", typeof(string));
            table.Columns.Add("col4", typeof(string));
            table.Columns.Add("col5", typeof(string));
            table.Columns.Add("col6", typeof(string));
            table.Columns.Add("col7", typeof(string));
            table.Columns.Add("col8", typeof(string));
            table.Columns.Add("col9", typeof(string));
            table.Columns.Add("col10", typeof(string));
            table.Columns.Add("col11", typeof(string));


            for (var i = 0; i < 5; i++)
            {
                table.Rows.Add(new object[] { i, "test" + i, "test" + i, "test" + i, "test" + i, "test" + i, "test" + i, "test" + i, "test" + i, "test" + i, "test" + i });
            }

            return table;
        }

        private void ultraGrid1_BeforeColRegionScroll(object sender, BeforeColRegionScrollEventArgs e)
        {
            var header = e.NewState.VisibleHeaders.ColScrollRegion.VisibleHeaders[0].Header.Column.Key;
            if (e.NewState.IsFirstVisibleRegion)
            {
                e.Cancel = true;
            }
            else if (header == "col1" || header == "col2" || header == "col3")
            {
                e.Cancel = true;
                ultraGrid1.DisplayLayout.ColScrollRegions[1].ScrollGroupIntoView(ultraGrid1.DisplayLayout.Bands[0].Groups[1], true);
            }
        }
    }
}
