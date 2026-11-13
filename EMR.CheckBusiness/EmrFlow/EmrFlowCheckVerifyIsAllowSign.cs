using EMR.CheckBusiness.EmrSigner;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.V;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrFlow
{
    public class EmrFlowCheckVerifyIsAllowSign
    {
        public static bool Verify(CommonParam param, bool? isSignParallel, List<EMR_FLOW> emrFlows, string loginname, string roomCode, string roomTypeCode, ref V_EMR_SIGNER_FLOW signerFlow)
        {
            bool result = true;
            try
            {
                if (String.IsNullOrWhiteSpace(loginname))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new ArgumentNullException("loginname or data");
                }

                EmrSignerFlowViewFilterQuery sFFilter = new EmrSignerFlowViewFilterQuery();
                if (isSignParallel.HasValue && isSignParallel.Value)
                {
                    sFFilter.FLOW_IDs = emrFlows.Select(s => s.ID).ToList();
                }
                else
                {
                    sFFilter.FLOW_ID = emrFlows.OrderBy(o => o.NUM_ORDER).FirstOrDefault().ID;
                }
                sFFilter.LOGINNAME__EXACT = loginname;
                List<V_EMR_SIGNER_FLOW> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().GetView<List<V_EMR_SIGNER_FLOW>>(sFFilter);
                if (exists == null || exists.Count == 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiDungKhongCoQuyenKy);
                    LogSystem.Warn("Khong co EMR_SIGNER_FLOW hoac EMR_SIGNER_FLOW nhieu hon 1 cho tk: " + loginname);
                    return false;
                }
                if (isSignParallel.HasValue && isSignParallel.Value)
                {
                    List<EMR_FLOW> flows = emrFlows.Where(o => exists.Any(a => a.FLOW_ID == o.ID)).OrderBy(o => o.NUM_ORDER).ToList();
                    signerFlow = exists.Where(o => o.FLOW_ID == flows[0].ID).ToList()[0];
                }
                else
                {
                    signerFlow = exists[0];
                }

                if (String.IsNullOrWhiteSpace(signerFlow.ROOM_CODE)) return true;

                if (signerFlow.ROOM_CODE != roomCode || signerFlow.ROOM_TYPE_CODE != roomTypeCode)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiDungKhongCoQuyenKy);
                    LogSystem.Warn("Khong co RoomCode va RoomTypeCode invalid: " + roomCode + " - " + roomTypeCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, long flowId, string loginname, string roomCode, string roomTypeCode, ref V_EMR_SIGNER_FLOW signerFlow)
        {
            bool result = true;
            try
            {
                if (String.IsNullOrWhiteSpace(loginname))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new ArgumentNullException("loginname or data");
                }

                EmrSignerFlowViewFilterQuery sFFilter = new EmrSignerFlowViewFilterQuery();
                sFFilter.FLOW_ID = flowId;
                sFFilter.LOGINNAME__EXACT = loginname;
                List<V_EMR_SIGNER_FLOW> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().GetView<List<V_EMR_SIGNER_FLOW>>(sFFilter);
                if (exists == null || exists.Count != 1)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiDungKhongCoQuyenKy);
                    LogSystem.Warn("Khong co EMR_SIGNER_FLOW hoac EMR_SIGNER_FLOW nhieu hon 1 cho tk: " + loginname);
                    return false;
                }
                signerFlow = exists[0];

                if (String.IsNullOrWhiteSpace(signerFlow.ROOM_CODE)) return true;

                if (signerFlow.ROOM_CODE != roomCode || signerFlow.ROOM_TYPE_CODE != roomTypeCode)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiDungKhongCoQuyenKy);
                    LogSystem.Warn("Khong co RoomCode va RoomTypeCode invalid: " + roomCode + " - " + roomTypeCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, EMR_SIGN sign, string loginname, string roomCode, string roomTypeCode, ref EMR_SIGNER signer)
        {
            bool result = true;
            try
            {
                if (String.IsNullOrWhiteSpace(loginname) || sign == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new ArgumentNullException("loginname or data");
                }

                result = result && EmrSignerCheckVerifyLoginname.Verify(param, loginname, ref signer);

                if (String.IsNullOrWhiteSpace(sign.UN_SIGNERS) && String.IsNullOrWhiteSpace(sign.LOGINNAME))
                {
                    V_EMR_SIGNER_FLOW signerFlow = null;
                    result = result && EmrFlowCheckVerifyIsAllowSign.Verify(param, sign.FLOW_ID.Value, loginname, roomCode, roomTypeCode, ref signerFlow);
                }
                else
                {
                    //tài khoản là chưa ký hoặc đã ký 
                    if (!String.IsNullOrWhiteSpace(sign.UN_SIGNERS) && !("," + sign.UN_SIGNERS + ",").Contains("," + loginname + ","))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiDungKhongCoQuyenKy);
                        LogSystem.Error(string.Format("Tai khoan {0} khong co trong danh sach nguoi ky: {1}", loginname, sign.UN_SIGNERS));
                        return false;
                    }

                    if (String.IsNullOrWhiteSpace(sign.ROOM_CODE)) return true;

                    if (sign.ROOM_CODE != roomCode || sign.ROOM_TYPE_CODE != roomTypeCode)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiDungKhongCoQuyenKy);
                        LogSystem.Error("Khong co RoomCode va RoomTypeCode invalid: " + roomCode + " - " + roomTypeCode);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
