using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrExamCategory
{
    partial class EmrExamCategoryGet : EntityBase
    {
        public Dictionary<string, EMR_EXAM_CATEGORY> GetDicByCode(EmrExamCategorySO search, CommonParam param)
        {
            Dictionary<string, EMR_EXAM_CATEGORY> dic = new Dictionary<string, EMR_EXAM_CATEGORY>();
            try
            {
                List<EMR_EXAM_CATEGORY> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item._EXAM_CATEGORY_CODE))
                        {
                            dic.Add(item._EXAM_CATEGORY_CODE, item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param), LogType.Error);
                LogSystem.Error(ex);
                dic.Clear();
            }
            return dic;
        }
    }
}
