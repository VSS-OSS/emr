using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev
{
    class EmrTreatmentGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrTreatmentFilterQuery filterQuery;

        internal EmrTreatmentGetBehaviorFilterQuery(EmrTreatmentFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrTreatmentGetBehaviorFilterQuery(CommonParam param, EmrTreatmentFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_TREATMENT> result = null;
            try
            {
                //Query() co side-effect (add vao listExpression cua filterQuery) nen CHI duoc goi 1 lan.
                EmrTreatmentSO search = this.filterQuery.Query();

                //Chan truy van khong dieu kien (cung cach da lam o EmrDocumentGetViewBehaviorFilterQuery):
                //filter rong - vd param = {"ApiData":{}} - khong sinh ra Where nao, EmrTreatmentGet.Get
                //se chay full scan + full sort theo MODIFY_TIME + COUNT(*) tren toan bang EMR_TREATMENT,
                //lai mac dinh limit = Int32.MaxValue nen keo het bang ve. Request giu thread IIS va
                //connection den khi Oracle tra ve, vai request song song la treo service.
                //Tra null (khong phai list rong) de ApiResult bao Success = false kem BugCode + Message,
                //client biet la thieu dieu kien loc thay vi hieu nham la "khong co du lieu".
                if (!IsNotNullOrEmpty(search.listEmrTreatmentExpression))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__YeuCauBoSungNoiDungTimKiem);
                    //Ghi ro login name de truy ra client nao dang goi thieu dieu kien ma di sua goc.
                    Inventec.Common.Logging.LogSystem.Warn("EmrTreatmentGetBehaviorFilterQuery: chan truy van khong co dieu kien loc. User: "
                        + Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
                    if (param.Start.HasValue) param.Count = 0;
                    return result;
                }

                result = DAOWorker.EmrTreatmentDAO.Get(search, param);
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
