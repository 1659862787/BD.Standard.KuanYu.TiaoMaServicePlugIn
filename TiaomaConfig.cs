using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BD.Standard.KuanYu.TiaoMaServicePlugIns
{
    [Description("条码配置（基础资料四）")]
    [Kingdee.BOS.Util.HotUpdate]

    public class TiaomaConfig : AbstractDynamicFormPlugIn
    {

        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);
            
            ComboFieldEditor headComboEidtor = this.View.GetControl<ComboFieldEditor>("FBarCodeModel");
            List<EnumItem> comboOptions = new List<EnumItem>();
            string sql = "select fnumber,fname from  V_BOS_PRINTTEMPLATE a left join  V_BOS_PRINTTEMPLATE_L b on a.fid=b.fid where FbaseObjectid='BD_BarCodePrint'";
            DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(this.Context, sql);
            if (dy != null && dy.Count > 0)
            {
                int count = 1;
                comboOptions.Add(new EnumItem() { EnumId = "", Value = "", Caption = new LocaleValue("") });
                foreach (DynamicObject item in dy)
                {
                    comboOptions.Add(new EnumItem() { EnumId = Convert.ToString(count++), Value = item["fnumber"].ToString(), Caption = new LocaleValue(item["fname"].ToString()) });
                }
                headComboEidtor.SetComboItems(comboOptions);
            }
            
        }
    }
}
