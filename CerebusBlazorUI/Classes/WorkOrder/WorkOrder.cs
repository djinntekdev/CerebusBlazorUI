using CerebusBlazorUI.Classes.Customers;
using CerebusBlazorUI.Classes.RowModel;
using CerebusBlazorUI.Classes.User;
using System.Security.Cryptography.X509Certificates;

namespace CerebusBlazorUI.Classes.WorkOrder
{
    public class WorkOrder : RowBase
    {
        #region Fields

        public string WorkOrderNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        //public WorkOrderType Type { get; set; }
        public WorkOrderStatus Status { get; set; }
        public Customer Client { get; set; }
        public DateTime? ScheuledStart { get; set; }
        public DateTime? ScheuledFinish { get; set; }
        public TimeSpan? ProjectedTimeToComplete { get; set; }
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualFinishTime { get; set; }
        public TimeSpan? TimeWorkedOnTask { get; set; }

        public User.User? AssignedTo { get; set; }
        public decimal TotalPrice { get; set; }

        #endregion

        #region Constructors

        public WorkOrder()
        {

        }



        #endregion

        #region Methods

        public decimal CalculateTotalPrice()
        {
            decimal dec = 0;

            return dec;
        }

        #endregion
    }
}
