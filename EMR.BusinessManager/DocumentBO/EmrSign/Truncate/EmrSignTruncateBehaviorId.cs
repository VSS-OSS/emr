using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using AutoMapper;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Truncate
{
    class EmrSignTruncateBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private bool isRun = false;
        private EMR_DOCUMENT recentDocument = null;

        internal EmrSignTruncateBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignTruncateBehaviorId(CommonParam param, long data)
            : base(param)
        {
            this.entity = data;
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    resultData = this.entity;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                if (this.isRun)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__NghiepVuDaDuocXuLy);
                    LogSystem.Error("Nghiep vu da duoc xu ly, khong cho phep xu ly lai");
                    return false;
                }
                this.isRun = true;
                bool valid = true;
                EMR_SIGN raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    List<EMR_SIGN> listEmr = EmrSignUtil.GetSignByDocumentId(raw.DOCUMENT_ID);
                    List<EMR_SIGN> newSigns = listEmr.Where(o => o.ID != raw.ID).ToList();
                    EMR_SIGN nextOld = listEmr.FirstOrDefault(o => !o.VERSION_ID.HasValue || (o.IS_SIGNING.HasValue && o.IS_SIGNING.Value == Constant.IS_TRUE));
                    EMR_SIGN nextNew = listEmr.FirstOrDefault(o => o.ID != raw.ID && (!o.VERSION_ID.HasValue || (o.IS_SIGNING.HasValue && o.IS_SIGNING.Value == Constant.IS_TRUE)));

                    this.UpdateDocument(raw, newSigns);

                    if (!DAOWorker.EmrSignDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_SIGN that bai");
                    }

                    result = true;
                    EmrSignUtil.SendMail(nextOld, nextNew);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                this.Rollback();
            }
            return result;
        }

        private void UpdateDocument(EMR_SIGN raw, List<EMR_SIGN> newSigns)
        {
            EMR_DOCUMENT document = DAOWorker.SqlDAO.GetSqlSingle<EMR_DOCUMENT>("SELECT * FROM EMR_DOCUMENT WHERE ID = :param1", raw.DOCUMENT_ID);
            Mapper.CreateMap<EMR_DOCUMENT, EMR_DOCUMENT>();
            EMR_DOCUMENT before = Mapper.Map<EMR_DOCUMENT>(document);
            EmrDocumentUtil.UpdateTDL(document, newSigns);
            this.recentDocument = before;
        }

        void IExecute.Rollback()
        {
            this.Rollback();
        }

        private void Rollback()
        {
            try
            {
                if (this.recentDocument != null)
                {
                    if (!DAOWorker.SqlDAO.Execute("UPDATE EMR_DOCUMENT SET REJECTER = :param1, NEXT_SIGNER = :param2, NEXT_FLOW_ID = :param3, NEXT_ROOM = :param4, SIGNERS = :param5, UN_SIGNERS = :param6 WHERE ID = :param7", this.recentDocument.REJECTER, this.recentDocument.NEXT_SIGNER, this.recentDocument.NEXT_FLOW_ID, this.recentDocument.NEXT_ROOM, this.recentDocument.SIGNERS, this.recentDocument.UN_SIGNERS, this.recentDocument.ID))
                    {
                        LogSystem.Error("Rollback TDL EMR_DOCUMENT du lieu that bai");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
