using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Core.List.PlugIn;
using Kingdee.BOS.Core.Metadata.EntityElement;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace BD.Standard.KuanYu.TiaoMaServicePlugIns
{
    [Description("条码")]
    [Kingdee.BOS.Util.HotUpdate]

    public class Tiaoma : AbstractDynamicFormPlugIn
    {

        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);
            DynamicObject billid = (DynamicObject)this.View.Model.GetValue("FBillId");
            if (billid != null)
            {
                string Objecttype = billid[0].ToString();
                EntryEntity entry = this.View.BillBusinessInfo.GetEntryEntity("FEntityToBill");
                DynamicObjectCollection dy = this.View.Model.GetEntityDataObject(entry) as DynamicObjectCollection;
                if (dy != null && dy.Count>0)
                {
                    DynamicObject BillTypeid = (DynamicObject)(dy[0]["BillType"]);
                    if (BillTypeid != null)
                    {
                        string billtype = BillTypeid[0].ToString();

                        string sql = string.Format("select distinct a.FSrcFormid,a.FBillTypeId,FBarCodeModel,d.fname FBarCodeModelName from  T_BAS_PREBDFOUR a  left join  T_BAS_PREBDFOURENTRY b on a.fid=b.fid  left join V_BOS_PRINTTEMPLATE c on c.fnumber=FBarCodeModel left join V_BOS_PRINTTEMPLATE_L d on c.fid=d.fid where a.FSrcFormid='{0}' and a.FBillTypeId='{1}'", Objecttype, billtype);
                        DynamicObjectCollection FBarCodeModel = DBUtils.ExecuteDynamicObject(this.Context, sql);
                        if (FBarCodeModel != null && FBarCodeModel.Count > 0 && FBarCodeModel[0]["FBarCodeModel"] != null && !string.IsNullOrWhiteSpace(FBarCodeModel[0]["FBarCodeModel"].ToString()))
                        {
                            ComboFieldEditor headComboEidtor = this.View.GetControl<ComboFieldEditor>("FBarCodeModel");
                            ComboFieldEditor FBarCodeModelToBar = this.View.GetControl<ComboFieldEditor>("FBarCodeModelToBar");
                            List<EnumItem> comboOptions = new List<EnumItem>();
                            int count = 1;
                            comboOptions.Add(new EnumItem() { EnumId = "", Value = "", Caption = new LocaleValue("") });
                            foreach (DynamicObject item in FBarCodeModel)
                            {
                                comboOptions.Add(new EnumItem() { EnumId = Convert.ToString(count++), Value = item["FBarCodeModel"].ToString(), Caption = new LocaleValue(item["FBarCodeModelName"].ToString()) });
                            }
                            headComboEidtor.SetComboItems(comboOptions);
                            FBarCodeModelToBar.SetComboItems(comboOptions);
                        }
                        else
                        {
                            this.View.ShowMessage("单据类型未配置默认显示模板");
                        }
                    }
                }
            }
            
           
        }
    }
}
