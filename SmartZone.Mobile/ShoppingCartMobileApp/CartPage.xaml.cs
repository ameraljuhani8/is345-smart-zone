using Microsoft.Data.SqlClient;

namespace ShoppingCartMobileApp;

public partial class CartPage : ContentPage
{
    static List<Item> BuyItems = new List<Item>();
    public CartPage(Item itm)
	{
		InitializeComponent();

        bool flage = false;
        foreach (var item in BuyItems.ToList())
        {
            if (item.Title == itm.Title)
            {
                item.quant += 1;
                flage = true;
            }
        }
        if (flage == false) 
        {
            if (itm.quant <= 0)
                itm.quant = 1;
            BuyItems.Add(itm);
        }

        myListView.ItemsSource = null;
        myListView.ItemsSource = BuyItems;
    }

   
    private void Home_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ItemsPage());
    }
    private void Buy_Clicked(object sender, EventArgs e)
    {
        if (BuyItems.Count == 0)
        {
            DisplayAlert("Alert", "Your cart is empty", "OK");
            return;
        }

        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IS345_StoreDB;Integrated Security=True;Connect Timeout=30;Encrypt=True");
        string sql = "";
        string custname = Preferences.Get("Name", ""); // login Local Storage  - Preferences
        sql = "insert into orders (custname,orderdate,total) values ( '" + custname + "' , '" + DateTime.Today.ToString("yyyy-MM-dd") + "', '0' )";
        con.Open();
        SqlCommand comm = new SqlCommand(sql, con);
        comm.ExecuteNonQuery();
        con.Close();

        sql = "select * from orders  where custname= '" + custname + "'  order by id desc ";
        int ordid = 0;
        comm = new SqlCommand(sql, con);
        con.Open();
        SqlDataReader reader = comm.ExecuteReader();
        if (reader.Read())
        {
            ordid = (int)reader["Id"];
        }
        
        reader.Close();
        con.Close();

        double tot = 0;
        foreach (var item in BuyItems.ToList())
        {
            if (item.quant > 0)
            {
                sql = "insert into  orderline (orderid,itemname,itemquant,itemprice) values ( '" + ordid + "'  ,'" + item.Title + "' ,'" + item.quant + "','" + item.Price + "') ";
                comm = new SqlCommand(sql, con);
                con.Open();
                comm.ExecuteNonQuery();
                con.Close();

                sql = "UPDATE items  SET quantity  = quantity - '" + item.quant + "'  where  name ='" + item.Title + "' ";
                comm = new SqlCommand(sql, con);
                con.Open();
                comm.ExecuteNonQuery();
                con.Close();

                tot = tot + (item.quant * item.Price);
            }
        }
        int orderTotal = Convert.ToInt32(Math.Round(tot));
        sql = "UPDATE orders  SET total  = '" + orderTotal + "'   where  Id ='" + ordid + "' ";
        comm = new SqlCommand(sql, con);
        con.Open();
        comm.ExecuteNonQuery();
        con.Close();

        DisplayAlert("Alert", "Thank you for your purchase. You need to pay " + tot, "OK");

        BuyItems.Clear();
        myListView.ItemsSource = null;
    }

    private void Logout_Clicked(object sender, EventArgs e) // logout button
    {
        if (Preferences.ContainsKey("Name"))
        {
            Preferences.Remove("Name");
        }
        Navigation.PushAsync(new MainPage()); //login page
    }

}