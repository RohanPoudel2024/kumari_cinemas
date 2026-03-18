using System;
using System.Web.UI;

namespace kkcinema
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/Index.aspx", true);
        }
    }
}