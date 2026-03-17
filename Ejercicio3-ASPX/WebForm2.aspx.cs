using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ejercicio3_ASPX
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //RETRIVE QUERY STRING´S PARAMETERS FROM ENCODED URL

            ddlCategory.SelectedValue = Session["ddlCategory"].ToString();
            ddlSupplier.SelectedValue = Session["ddlSupplier"].ToString();
            txtProduct.Text = Session["strProduct"].ToString();
            txtDescription.Text = Session["strDescription"].ToString();
            txtImage.Text = Session["strImage"].ToString();

            Decimal decPrice = Convert.ToDecimal(Session["strPrice"].ToString());
            txtPrice.Text = decPrice.ToString("c");

            txtNumberInStock.Text = Session["bytNumberInStock"].ToString();
            txtNumberOnOrder.Text = Session["bytNumberOnOrder"].ToString();
            txtReorderLevel.Text = Session["bytReorderLevel"].ToString();

            //COMPUTE AND DISPLAY THE VALUE IN STOCK AND THE VALUE ON ORDER.

            Byte bytNumberInStock = Convert.ToByte(Session["bytNumberInStock"].ToString());
            byte bytNumberOnOrder = Convert.ToByte(Session["bytNumberOnOrder"].ToString());

            Decimal decValueInStock = decPrice * bytNumberInStock;
            Decimal decValueOnOrder = decPrice * bytNumberOnOrder;

            txtNumberInStock.Text = decValueInStock.ToString("c");
            txtNumberOnOrder.Text = decValueOnOrder.ToString("c");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }
    }
}