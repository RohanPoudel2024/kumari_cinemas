
namespace kkcinema
{
    public partial class TheaterHallDetails
    {
        // Theater controls
        protected global::System.Web.UI.WebControls.TextBox txtTheaterId;
        protected global::System.Web.UI.WebControls.TextBox txtTheaterName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvTheaterName;
        protected global::System.Web.UI.WebControls.TextBox txtCityLocation;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCityLocation;
        protected global::System.Web.UI.WebControls.TextBox txtTheaterContact;
        protected global::System.Web.UI.WebControls.Button btnTheaterInsert;
        protected global::System.Web.UI.WebControls.Button btnTheaterUpdate;
        protected global::System.Web.UI.WebControls.Button btnTheaterClear;
        protected global::System.Web.UI.WebControls.Label lblTheaterMessage;
        protected global::System.Web.UI.WebControls.GridView gvTheaters;

        // Hall controls
        protected global::System.Web.UI.WebControls.TextBox txtHallId;
        protected global::System.Web.UI.WebControls.TextBox txtHallName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvHallName;
        protected global::System.Web.UI.WebControls.DropDownList ddlTheater;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvTheater;
        protected global::System.Web.UI.WebControls.TextBox txtHallCapacity;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCapacity;
        protected global::System.Web.UI.WebControls.TextBox txtHallType;
        protected global::System.Web.UI.WebControls.DropDownList ddlHallStatus;
        protected global::System.Web.UI.WebControls.Button btnHallInsert;
        protected global::System.Web.UI.WebControls.Button btnHallUpdate;
        protected global::System.Web.UI.WebControls.Button btnHallClear;
        protected global::System.Web.UI.WebControls.Label lblHallMessage;
        protected global::System.Web.UI.WebControls.DropDownList ddlHallTheaterFilter;
        protected global::System.Web.UI.WebControls.Button btnHallResetFilter;
        protected global::System.Web.UI.WebControls.GridView gvHalls;
    }
}
