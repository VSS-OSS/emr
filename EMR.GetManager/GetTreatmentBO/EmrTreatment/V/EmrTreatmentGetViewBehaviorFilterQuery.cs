using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetTreatmentBO.EmrTreatment.V
{
    class EmrTreatmentGetViewBehaviorFilterQuery: BusinessBase, IGet
    {
        private EmrTreatmentViewFilterQuery filterQuery;

        internal EmrTreatmentGetViewBehaviorFilterQuery(EmrTreatmentViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrTreatmentGetViewBehaviorFilterQuery(CommonParam param, EmrTreatmentViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_TREATMENT> result = null;
            try
            {
                //Query() co side-effect (add vao listEmrTreatmentVExpression) nen CHI duoc goi 1 lan.
                EmrTreatmentSO search = this.filterQuery.Query();

                //Chan truy van khong dieu kien (xem giai thich o EmrTreatmentGetBehaviorFilterQuery).
                //V_EMR_TREATMENT la view nen quet toan bo con dat hon ca quet bang goc.
                if (!IsNotNullOrEmpty(search.listEmrTreatmentVExpression))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__YeuCauBoSungNoiDungTimKiem);
                    Inventec.Common.Logging.LogSystem.Warn("EmrTreatmentGetViewBehaviorFilterQuery: chan truy van khong co dieu kien loc. User: "
                        + Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
                    if (param.Start.HasValue) param.Count = 0;
                    return result;
                }

                result = DAOWorker.EmrTreatmentDAO.GetView(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
