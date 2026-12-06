using CerebusBlazorUI.Classes.Places;
using CerebusBlazorUI.Classes.RowModel;

namespace CerebusBlazorUI.Classes.Customers
{
    public class Customer : RowBase
    {
        #region Fields

        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public string Suffix { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public USState State { get; set; }
        public string Zip { get; set; }
        public string Notes { get; set; }
        public bool IsBanned { get; set; }


        #endregion

        #region Constructors



        #endregion

        #region Methods



        #endregion

    }
}
