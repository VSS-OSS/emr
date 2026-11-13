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

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Ev
{
    class EmrDocumentGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentFilterQuery filterQuery;

        internal EmrDocumentGetBehaviorFilterQuery(EmrDocumentFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentGetBehaviorFilterQuery(CommonParam param, EmrDocumentFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT> result = null;
            try
            {
                //Query() co side-effect (add vao listExpression cua filterQuery) nen CHI duoc goi 1 lan.
                EmrDocumentSO search = this.filterQuery.Query();

                //Chan truy van khong dieu kien. Nhanh GetView da chan tu truoc
                //(EmrDocumentGetViewBehaviorFilterQuery) nhung nhanh Get nay thi chua, nen
                //api/EmrDocument/Get?param={"ApiData":{}} van quet toan bo EMR_DOCUMENT.
                if (!IsNotNullOrEmpty(search.listEmrDocumentExpression))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__YeuCauBoSungNoiDungTimKiem);
                    Inventec.Common.Logging.LogSystem.Warn("EmrDocumentGetBehaviorFilterQuery: chan truy van khong co dieu kien loc. User: "
                        + Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
                    if (param.Start.HasValue) param.Count = 0;
                    return result;
                }

                result = DAOWorker.EmrDocumentDAO.Get(search, param);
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
