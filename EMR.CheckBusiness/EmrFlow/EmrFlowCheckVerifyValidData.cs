using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.TDO;
using System.Linq;
using EMR.CheckBusiness.EmrSigner;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.V;

namespace EMR.CheckBusiness.EmrFlow
{
    public class EmrFlowCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_FLOW data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.FLOW_CODE)) throw new ArgumentNullException("data.FLOW_CODE");
                if (String.IsNullOrWhiteSpace(data.FLOW_NAME)) throw new ArgumentNullException("data.FLOW_NAME");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<EMR_FLOW> datas)
        {
            bool result = true;
            try
            {
                if (datas == null) throw new ArgumentNullException("datas");
                foreach (var data in datas)
                {
                    result = result && Verify(param, data);
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<SignTDO> list, ref List<EMR_FLOW> emrFlows, ref List<EMR_SIGNER> emrSigners)
        {
            bool result = true;
            try
            {
                if (list != null && list.Count > 0)
                {
                    List<SignTDO> flows = list.Where(o => o.FlowId.HasValue).ToList();
                    if (flows != null && flows.Count > 0)
                    {
                        result = result && EmrFlowCheckVerifyId.Verify(param, flows.Select(s => s.FlowId.Value).ToList(), ref emrFlows);
                        result = result && EmrFlowCheckVerifyIsUnlock.Verify(param, emrFlows);

                        List<SignTDO> flowsWithUnSigners = flows.Where(o => !String.IsNullOrWhiteSpace(o.UnSigners)).ToList();
                        if (flowsWithUnSigners != null && flowsWithUnSigners.Count > 0)
                        {
                            // Lấy danh sách UnSigners (loginnames) trực tiếp từ SignTDO
                            List<string> unSignerLoginnames = flowsWithUnSigners
                                .SelectMany(s => s.UnSigners.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                                .Select(l => l.Trim())
                                .Distinct()
                                .ToList();

                            if (unSignerLoginnames != null && unSignerLoginnames.Count > 0)
                            {
                                // Verify trực tiếp UnSigners tồn tại trong EMR_SIGNER
                                result = result && EmrSignerCheckVerifyLoginname.Verify(param, unSignerLoginnames, ref emrSigners);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
