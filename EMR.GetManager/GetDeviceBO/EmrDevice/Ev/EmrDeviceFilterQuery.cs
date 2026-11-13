using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetDeviceBO.EmrDevice.Ev
{
    public class EmrDeviceFilterQuery : EmrDeviceFilter
    {
        public EmrDeviceFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_DEVICE, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DEVICE, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrDeviceSO Query()
        {
            EmrDeviceSO search = new EmrDeviceSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_FROM__GREATER.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value > this.CREATE_TIME_FROM__GREATER.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.CREATE_TIME_TO__LESS.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value < this.CREATE_TIME_TO__LESS.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_FROM__GREATER.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value > this.MODIFY_TIME_FROM__GREATER.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_TO__LESS.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value < this.MODIFY_TIME_TO__LESS.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                if (this.IDs != null)
                {
                    listExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion


                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.DEVICE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TOKEN_DEVICE.ToLower().Contains(this.KEY_WORD)
                        || o.LOGINNAME.ToLower().Contains(this.KEY_WORD)
                        || o.USERNAME.ToLower().Contains(this.KEY_WORD)
                        );
                }
                if (this.VIR_LAST_REGISTER_DATE_TO.HasValue)
                {
                    listExpression.Add(o => o.VIR_LAST_REGISTER_DATE <= this.VIR_LAST_REGISTER_DATE_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.DEVICE_CODE))
                {
                    listExpression.Add(o => o.DEVICE_CODE == this.DEVICE_CODE);
                }
                if (!String.IsNullOrEmpty(this.TOKEN_DEVICE))
                {
                    listExpression.Add(o => o.TOKEN_DEVICE == this.TOKEN_DEVICE);
                }
                search.listEmrDeviceExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_DEVICE>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrDeviceExpression.Clear();
                search.listEmrDeviceExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
